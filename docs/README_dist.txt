EVERSPACE 日本語フォント変更パッチ（BIZ UDPゴシック）（非公式）
==============================================================

PC 版「EVERSPACE」（Steam 版）で、日本語の文字を BIZ UDPゴシック（BIZ UDPGothic）で表示する
非公式パッチです。ゲームはもともと日本語に対応しており、このパッチはフォントだけを変えます。
Steam 版 v1.3.5（Encounters 導入済み）で動作を確認しています。

■ 使い方
  1. この zip を好きな場所に全て展開します。
  2. ゲームを終了した状態で EVERSPACE_JPFont_Patch.exe を実行し、「1」を入力して Enter。
     ゲームフォルダは Steam の設定から自動で探します。見つからないときはパスを入力してください。
     （ゲームフォルダのパスを引数で渡すこともできます）
  3. ゲームを起動します。言語設定（オプション → 言語）は「日本語」にしてください。

  ※ 書き込みが拒否されたときは、EVERSPACE_JPFont_Patch.exe を右クリック →
     「管理者として実行」してください。

■ フォントの切り替え（EVERSPACE_JPFont.ini）
  EVERSPACE_JPFont.ini の Font= を書き換えてから、もう一度 EVERSPACE_JPFont_Patch.exe で「1」を選ぶと
  切り替わります。

    Font=BIZUDPGothic-Regular   BIZ UDPゴシック（既定）
    Font=BIZUDPGothic-Bold      BIZ UDPゴシック 太字
    Font=Original               ゲーム本来のフォント（DroidSansFallback）に戻す
    Font=好きなフォント.ttf      fonts フォルダに置いた .ttf / .otf、またはフルパス

■ 元に戻す
  「アンインストール.bat」を実行するか、EVERSPACE_JPFont_Patch.exe で「2」を選びます。
  Steam の「ゲームファイルの整合性を確認」では消えません（追加した pak は Steam が管理しないため）。
  手動で消す場合は、ゲームフォルダの
    RSG\Content\Paks\zzz_EVERSPACE_JPFont_P.pak
  を削除してください。

■ しくみ
  ・EVERSPACE（Unreal Engine 4.20）の UI フォントは、日本語の文字を
    /Game/UI/Fonts/DroidSansFallback（中身は TrueType フォント）で表示しています。
  ・インストーラは、選んだフォントを DroidSansFallback として入れた追加 pak
    （zzz_EVERSPACE_JPFont_P.pak）を RSG\Content\Paks に作ります。名前が _P.pak で終わる pak は
    元の pak より優先されるので、日本語の文字だけが指定のフォントに変わります。
    英数字はゲーム本来のフォントのままです。
  ・元のゲームファイルは一切変更しません。このパッチにゲームのファイルは含まれていません。
  ・中国語・韓国語の表示も同じフォントを使うため、このパッチを入れた状態では
    中国語・韓国語の一部の文字が正しく表示されません。それらの言語で遊ぶときは元に戻してください。
  ・VR モード用の一部の HUD フォント（画像として作られたもの）は変わりません。

■ 注意
  ・非公式パッチです。権利者とは関係ありません。利用は自己責任でお願いします。

■ ライセンス
  ・パッチのプログラム: MIT License（LICENSE.txt）
  ・フォント: BIZ UDPGothic（SIL Open Font License 1.1、fonts/OFL.txt）
    https://github.com/googlefonts/morisawa-biz-ud-gothic
