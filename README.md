# EVERSPACE 日本語フォント変更パッチ（BIZ UDPGothic）

PC 版「EVERSPACE」（Steam 版）の日本語の文字を、OFL 版 BIZ UDPGothic で表示する非公式パッチです。ゲームはもともと日本語に対応しており（UE 4.20）、このパッチはフォントだけを変えます。

![元のフォント（左）と BIZ UDPGothic（右）](docs/compare.png)

## 使い方
1. [Releases](https://github.com/I-love-rings/EVERSPACE-JP-Font-Patch/releases) から zip をダウンロードして展開する。
2. ゲームを終了した状態で `EVERSPACE_JPFont_Patch.exe` を実行し「1」を選ぶ。
3. ゲームを起動する（言語設定は「日本語」）。

元に戻すには `アンインストール.bat` を実行する。詳しくは [docs/README_dist.txt](docs/README_dist.txt)。

非公式パッチです。権利者とは関係ありません。中国語・韓国語の一部の文字は、パッチ適用中は表示されなくなります。

## 調査結果
- pak: `RSG/Content/Paks/pakchunk0〜6-WindowsNoEditor.pak`（pak v5、インデックス非暗号化、マウントポイント `../../../`、.sig なし）
- 言語: `ja` ロケール同梱（`RSG/Content/Localization/*/ja/*.locres`）。ユーザー設定 `%LOCALAPPDATA%\RSG\Saved\Config\WindowsNoEditor\Engine.ini` の `Culture=ja`
- フォント: `/Game/UI/Fonts/` の EverspaceFont / HudFontAlternative / RobotoWithFallback（いずれも複合フォント）が
  フォールバックに FontFace `/Game/UI/Fonts/DroidSansFallback` を使い、日本語の文字はこれで描かれる。
  中身は生 TTF の `RSG/Content/UI/Fonts/DroidSansFallback.ufont`。HUDFont / *VR はビットマップ・ラテン専用。
- エンジン側予備フォント: `Engine/Content/Slate/Fonts/DroidSansFallback.ttf`

## 方式
インストーラが選んだフォントを上の 2 ファイル名で入れた追加 pak `zzz_EVERSPACE_JPFont_P.pak`（`_P` で優先度上げ）を
Paks に作る。元ファイルは変更しない。アンインストールはこの pak の削除のみ。
`EVERSPACE_JPFont.ini` の `Font=` で BIZUDPGothic-Regular / BIZUDPGothic-Bold / Original / 任意の TTF を切り替え。

## 構成
- `installer/Installer.cs` … インストーラ（pak v5 ライタ込み、.NET Framework 4 の csc でビルド）
- `tools/pak.py` … pak の一覧・抽出（調査・検証用）
- `tools/make_release.py` … `配布用/EVERSPACE_JPFont_Patch_v<版>/` と zip を作る（`v*` タグの push で GitHub Actions が実行しリリースに添付）
- `fonts/` … OFL 版 BIZ UDPGothic（googlefonts/morisawa-biz-ud-gothic）と OFL.txt
- `docs/README_dist.txt` … 配布用 README、`docs/compare.png` … 元（左）と適用後（右）の比較

## 検証（2026-12-08、Steam 版 v1.3.5.36556）
- 適用後のタイトルメニューの文字幅が BIZ UDPGothic の参照描画と一致（元 318px → 294px、参照比 320:295）
- アンインストール後に再起動し DroidSansFallback の表示に戻ることを確認。元の pak のサイズ・更新日時は不変

## ライセンス
- プログラム: MIT License（[LICENSE](LICENSE)）
- フォント: BIZ UDPGothic（SIL Open Font License 1.1、[fonts/OFL.txt](fonts/OFL.txt)）
