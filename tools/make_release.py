#!/usr/bin/env python3
"""配布用パッチを作ります。

  python make_release.py [--version 1.0.0]

出力: 配布用/EVERSPACE_JPFont_Patch_v<版>/ と 同名の .zip
  EVERSPACE_JPFont_Patch.exe  インストーラ（installer/Installer.cs を .NET Framework 4 の csc でビルド）
  EVERSPACE_JPFont.ini        フォントの切り替え設定
  アンインストール.bat
  fonts/BIZUDPGothic-Regular.ttf, BIZUDPGothic-Bold.ttf, OFL.txt（OFL 版）
  README.txt / LICENSE.txt

ゲーム本体のファイルは含みません（インストーラが利用者の PC で追加 pak を作る）。
"""
import argparse, os, shutil, struct, subprocess, sys, zipfile

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
CSC = r'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
FONTS = ['BIZUDPGothic-Regular.ttf', 'BIZUDPGothic-Bold.ttf']


def is_ofl(path):
    b = open(path, 'rb').read()
    return 'SIL Open Font License'.encode('utf-16-be') in b


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--version', default='1.0.0')
    a = ap.parse_args()
    name = f'EVERSPACE_JPFont_Patch_v{a.version}'
    out_root = os.path.join(ROOT, '配布用')
    out = os.path.join(out_root, name)
    if os.path.exists(out):
        shutil.rmtree(out)
    os.makedirs(os.path.join(out, 'fonts'))

    for fn in FONTS:
        src = os.path.join(ROOT, 'fonts', fn)
        if not is_ofl(src):
            sys.exit('OFL 版フォントではありません: ' + src)
        shutil.copy(src, os.path.join(out, 'fonts', fn))
    shutil.copy(os.path.join(ROOT, 'fonts', 'OFL.txt'), os.path.join(out, 'fonts', 'OFL.txt'))

    exe = os.path.join(out, 'EVERSPACE_JPFont_Patch.exe')
    r = subprocess.run([CSC, '/nologo', '/codepage:65001', '/optimize+', '/target:exe', '/out:' + exe,
                        os.path.join(ROOT, 'installer', 'Installer.cs')], capture_output=True)
    if r.returncode != 0:
        sys.exit(r.stdout.decode('cp932', 'replace') + r.stderr.decode('cp932', 'replace'))

    with open(os.path.join(out, 'アンインストール.bat'), 'w', encoding='cp932', newline='\r\n') as f:
        f.write('@echo off\r\n"%~dp0EVERSPACE_JPFont_Patch.exe" /u\r\n')
    with open(os.path.join(ROOT, 'EVERSPACE_JPFont.ini'), encoding='utf-8') as f:
        ini = f.read()
    with open(os.path.join(out, 'EVERSPACE_JPFont.ini'), 'w', encoding='utf-8-sig', newline='\r\n') as f:
        f.write(ini)
    with open(os.path.join(ROOT, 'docs', 'README_dist.txt'), encoding='utf-8') as f:
        readme = f.read()
    with open(os.path.join(out, 'README.txt'), 'w', encoding='utf-8-sig', newline='\r\n') as f:
        f.write(readme)
    shutil.copy(os.path.join(ROOT, 'LICENSE'), os.path.join(out, 'LICENSE.txt'))

    zpath = os.path.join(out_root, name + '.zip')
    if os.path.exists(zpath):
        os.remove(zpath)
    with zipfile.ZipFile(zpath, 'w', zipfile.ZIP_DEFLATED) as z:
        for base, _, files in os.walk(out):
            for fn in files:
                p = os.path.join(base, fn)
                z.write(p, os.path.join(name, os.path.relpath(p, out)))
    print('作成:', zpath, os.path.getsize(zpath), 'bytes')


if __name__ == '__main__':
    main()
