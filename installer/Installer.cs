// EVERSPACE 日本語フォント変更パッチ（BIZ UDPGothic）インストーラ
// .NET Framework 4 の csc.exe でビルド（外部ライブラリ不要）。
//
// 仕組み:
//   EVERSPACE（Unreal Engine 4.20）の UI フォントは、日本語の文字を
//   /Game/UI/Fonts/DroidSansFallback（中身は生の TTF = DroidSansFallback.ufont）
//   で表示している。このファイルだけを入れた追加 pak（*_P.pak）を Paks フォルダに置くと、
//   元の pak より優先して読まれるので、日本語の文字が指定フォントに変わる。
//   エンジン側の予備フォント（Engine/Content/Slate/Fonts/DroidSansFallback.ttf）も同じ pak で差し替える。
//
//   元のゲームファイルは一切変更しない。アンインストールは追加した pak を削除するだけ。
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

static class Program
{
    const string TITLE = "EVERSPACE 日本語フォント変更パッチ（BIZ UDPGothic）";
    const string INI_NAME = "EVERSPACE_JPFont.ini";
    const string PAK_NAME = "zzz_EVERSPACE_JPFont_P.pak";
    const string STEAM_APPID = "396750";
    static readonly string[] TARGETS = {
        "RSG/Content/UI/Fonts/DroidSansFallback.ufont",
        "Engine/Content/Slate/Fonts/DroidSansFallback.ttf",
    };
    static readonly string[] GAME_PROCS = { "RSG-Win64-Shipping", "RSG-Win32-Shipping", "Everspace", "Everspace_32bit" };

    static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine(TITLE);
        Console.WriteLine(new string('-', 60));
        bool uninstall = args.Any(a => a == "/u" || a == "-u" || a == "--uninstall");
        bool quiet = args.Any(a => a == "/q" || a == "-q");
        string gameArg = args.FirstOrDefault(a => !a.StartsWith("/") && !a.StartsWith("-"));
        try
        {
            string game = FindGame(gameArg, quiet);
            if (game == null) { Pause(quiet); return 1; }
            Console.WriteLine("ゲームフォルダ: " + game);
            string iniPath = Path.Combine(HereDir(), INI_NAME);
            string fontSetting = ReadIni(iniPath, "Font", "Font") ?? "BIZUDPGothic-Regular";
            Console.WriteLine("設定ファイル  : {0}（Font={1}）", File.Exists(iniPath) ? INI_NAME : "なし", fontSetting);

            if (!uninstall && !quiet)
            {
                Console.WriteLine();
                Console.WriteLine("  1) 設定ファイルのフォントを適用する（インストール／切り替え）");
                Console.WriteLine("  2) 元に戻す（アンインストール）");
                Console.Write("番号を入力して Enter: ");
                string s = (Console.ReadLine() ?? "").Trim();
                if (s == "2") uninstall = true;
                else if (s != "1") { Console.WriteLine("中止しました。"); Pause(quiet); return 1; }
            }
            foreach (var p in GAME_PROCS)
                if (System.Diagnostics.Process.GetProcessesByName(p).Length > 0)
                    throw new Exception("ゲームが起動中です。終了してから実行してください。");

            string paks = Path.Combine(game, @"RSG\Content\Paks");
            string pakPath = Path.Combine(paks, PAK_NAME);
            if (uninstall || fontSetting.Equals("Original", StringComparison.OrdinalIgnoreCase))
            {
                bool had = File.Exists(pakPath);
                if (had) File.Delete(pakPath);
                Console.WriteLine();
                Console.WriteLine(had ? "元のフォントに戻しました（追加した pak を削除しました）。" : "パッチは適用されていません（元のフォントのままです）。");
            }
            else
            {
                string fontFile = ResolveFont(fontSetting);
                byte[] font = File.ReadAllBytes(fontFile);
                CheckFont(font, fontFile);
                var files = new List<KeyValuePair<string, byte[]>>();
                foreach (var t in TARGETS) files.Add(new KeyValuePair<string, byte[]>(t, font));
                string tmp = pakPath + ".tmp";
                Pak.Write(tmp, "../../../", files);
                if (File.Exists(pakPath)) File.Delete(pakPath);
                File.Move(tmp, pakPath);
                Console.WriteLine();
                Console.WriteLine("フォント: " + Path.GetFileName(fontFile));
                Console.WriteLine("追加した pak: " + pakPath);
                Console.WriteLine("適用しました。ゲームを起動してください（言語設定は「日本語」）。");
            }
            Pause(quiet);
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine("エラー: " + ex.Message);
            Pause(quiet);
            return 2;
        }
    }

    static void Pause(bool quiet)
    {
        if (quiet) return;
        Console.WriteLine("Enter キーで終了します。");
        Console.ReadLine();
    }

    static string HereDir() { return AppDomain.CurrentDomain.BaseDirectory; }

    // ------------------------------------------------------------------ settings
    static string ReadIni(string path, string section, string key)
    {
        if (!File.Exists(path)) return null;
        string cur = "";
        foreach (var raw in File.ReadAllLines(path, Encoding.UTF8))
        {
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith(";") || line.StartsWith("#")) continue;
            if (line.StartsWith("[") && line.EndsWith("]")) { cur = line.Substring(1, line.Length - 2).Trim(); continue; }
            int eq = line.IndexOf('=');
            if (eq < 0 || !cur.Equals(section, StringComparison.OrdinalIgnoreCase)) continue;
            if (line.Substring(0, eq).Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
            {
                string v = line.Substring(eq + 1).Trim().Trim('"');
                return v.Length == 0 ? null : v;
            }
        }
        return null;
    }

    static string ResolveFont(string setting)
    {
        var cands = new List<string>();
        if (Path.IsPathRooted(setting)) cands.Add(setting);
        else
        {
            cands.Add(Path.Combine(HereDir(), setting));
            cands.Add(Path.Combine(HereDir(), "fonts", setting));
            foreach (var ext in new[] { ".ttf", ".otf" })
            {
                cands.Add(Path.Combine(HereDir(), "fonts", setting + ext));
                cands.Add(Path.Combine(HereDir(), setting + ext));
            }
        }
        foreach (var c in cands) if (File.Exists(c)) return Path.GetFullPath(c);
        throw new Exception("フォントファイルが見つかりません: " + setting + "（" + INI_NAME + " の Font= を確認してください）");
    }

    static void CheckFont(byte[] b, string path)
    {
        if (b.Length < 12) throw new Exception("フォントファイルが壊れています: " + path);
        uint tag = (uint)(b[0] << 24 | b[1] << 16 | b[2] << 8 | b[3]);
        if (tag != 0x00010000 && tag != 0x4F54544F /*OTTO*/ && tag != 0x74727565 /*true*/)
            throw new Exception("TrueType / OpenType フォント（.ttf / .otf）ではありません: " + path);
    }

    // ------------------------------------------------------------------ game folder
    static bool IsGame(string dir)
    {
        return !string.IsNullOrEmpty(dir) && Directory.Exists(Path.Combine(dir, @"RSG\Content\Paks"))
            && File.Exists(Path.Combine(dir, @"RSG\Content\Paks\pakchunk0-WindowsNoEditor.pak"));
    }

    static string FindGame(string arg, bool quiet)
    {
        var cands = new List<string>();
        if (!string.IsNullOrEmpty(arg)) cands.Add(arg);
        cands.Add(HereDir());
        cands.Add(Path.GetDirectoryName(HereDir().TrimEnd('\\')) ?? "");
        foreach (var lib in SteamLibraries())
        {
            cands.Add(Path.Combine(lib, @"steamapps\common\EVERSPACE"));
            try
            {
                string acf = Path.Combine(lib, @"steamapps\appmanifest_" + STEAM_APPID + ".acf");
                if (File.Exists(acf))
                {
                    var m = Regex.Match(File.ReadAllText(acf), "\"installdir\"\\s+\"([^\"]+)\"");
                    if (m.Success) cands.Add(Path.Combine(lib, @"steamapps\common", m.Groups[1].Value));
                }
            }
            catch { }
        }
        foreach (var c in cands)
            if (IsGame(c)) return Path.GetFullPath(c).TrimEnd('\\');
        if (quiet) { Console.WriteLine("ゲームフォルダが見つかりません。"); return null; }
        Console.WriteLine("ゲームフォルダ（Everspace.exe があるフォルダ）が見つかりませんでした。");
        Console.Write("フォルダのパスを入力して Enter: ");
        string p = (Console.ReadLine() ?? "").Trim().Trim('"');
        if (IsGame(p)) return Path.GetFullPath(p).TrimEnd('\\');
        Console.WriteLine("RSG\\Content\\Paks\\pakchunk0-WindowsNoEditor.pak が見つかりません: " + p);
        return null;
    }

    static IEnumerable<string> SteamLibraries()
    {
        var steam = new List<string>();
        foreach (var view in new[] { RegistryView.Registry32, RegistryView.Registry64 })
        {
            try
            {
                using (var hk = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
                using (var k = hk.OpenSubKey(@"SOFTWARE\Valve\Steam"))
                    if (k != null && k.GetValue("InstallPath") is string) steam.Add((string)k.GetValue("InstallPath"));
            }
            catch { }
        }
        try
        {
            using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam"))
                if (k != null && k.GetValue("SteamPath") is string) steam.Add(((string)k.GetValue("SteamPath")).Replace('/', '\\'));
        }
        catch { }
        var libs = new List<string>();
        foreach (var s in steam.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            libs.Add(s);
            try
            {
                string vdf = Path.Combine(s, @"steamapps\libraryfolders.vdf");
                if (File.Exists(vdf))
                    foreach (Match m in Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s+\"([^\"]+)\""))
                        libs.Add(m.Groups[1].Value.Replace(@"\\", @"\"));
            }
            catch { }
        }
        return libs.Distinct(StringComparer.OrdinalIgnoreCase);
    }
}

// UE4 pak（バージョン 5 / 無圧縮 / 暗号化なし）の書き出し
static class Pak
{
    const uint MAGIC = 0x5A6F12E1;
    const int VERSION = 5;

    static void WriteFString(BinaryWriter w, string s)
    {
        byte[] b = Encoding.ASCII.GetBytes(s);
        w.Write(b.Length + 1);
        w.Write(b);
        w.Write((byte)0);
    }

    static void WriteEntry(BinaryWriter w, long offset, long size, byte[] sha1)
    {
        w.Write(offset);       // Offset
        w.Write(size);         // Size
        w.Write(size);         // UncompressedSize
        w.Write(0);            // CompressionMethod = None
        w.Write(sha1);         // Hash
        w.Write((byte)0);      // bEncrypted
        w.Write(0);            // CompressionBlockSize
    }

    public static void Write(string path, string mount, List<KeyValuePair<string, byte[]>> files)
    {
        using (var sha = SHA1.Create())
        using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
        using (var w = new BinaryWriter(fs))
        {
            var offsets = new List<long>();
            var hashes = new List<byte[]>();
            foreach (var f in files)
            {
                byte[] h = sha.ComputeHash(f.Value);
                offsets.Add(fs.Position);
                hashes.Add(h);
                WriteEntry(w, 0, f.Value.Length, h);  // データ前のヘッダ（UnrealPak と同じく Offset=0）
                w.Write(f.Value);
            }
            var idx = new MemoryStream();
            using (var iw = new BinaryWriter(idx))
            {
                WriteFString(iw, mount);
                iw.Write(files.Count);
                for (int i = 0; i < files.Count; i++)
                {
                    WriteFString(iw, files[i].Key);
                    WriteEntry(iw, offsets[i], files[i].Value.Length, hashes[i]);
                }
                iw.Flush();
                byte[] ib = idx.ToArray();
                long indexOffset = fs.Position;
                w.Write(ib);
                w.Write((byte)0);           // bEncryptedIndex
                w.Write(MAGIC);
                w.Write(VERSION);
                w.Write(indexOffset);
                w.Write((long)ib.Length);
                w.Write(sha.ComputeHash(ib));
            }
        }
    }
}
