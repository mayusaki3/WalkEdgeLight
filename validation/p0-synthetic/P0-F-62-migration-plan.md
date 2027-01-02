[WalkEdgeLight](../../README.md) > [Validation](../README.md) > [P0 Synthetic Validation](README.md) > P0-F-62 移行計画

# P0-F-62 移行計画

## 1. 確定方針

エンジン非依存を恒久的な設計原則とし、検証環境をUnityからGodot C#へ段階的に移行する（C→B）。既存Unity資産・検証結果は保存する。Unity固有の新規開発は原則保留する。Unityを使用する比較検証は適用ライセンスの確認を前提とする。実機アプリの実装基盤は別途選定する。

## 2. P0-F-62の扱い

既存の[投影条件固定設計](P0-F-62-design.md)、[テスト環境設計](P0-F-62-test-environment-design.md)、[テスト仕様](P0-F-62-test-spec.md)を保存する。Unity固有の投影固定クラス、Test Framework、Probe差分展開およびPester展開テストの実装は保留する。投影モデル、センサー座標系、数値誤差許容値、異常系検証原則および共通検証項目を引き継ぐ。既存99件のテストは移行先への適用可否を整理し、共通仕様とエンジン固有仕様を分離する。

## 3. 工程

| 工程 | 内容 | 状態 |
| --- | --- | --- |
| 1 | エンジン非依存方針の確定 | 確定 |
| 2 | Coreとシミュレーションの責務分界・依存関係の確認 | 初期調査・移行方式確定 |
| 3 | 共通検証仕様・データの整理 | 次工程（P0-Aから順次） |
| 4 | Godot C#最小検証環境の設計・テスト・実装 | 未着手 |
| 5 | 共通真値による比較検証 | 未着手 |
| 6 | Godotで既存検証項目を実施 | 未着手 |
| 7 | 移行完了判定後、Unityを通常検証環境から除外 | 未着手 |

### 3.1 段階的共通化（承認済み）

全Runnerの一括共通化やGodotへの直接移植ではなく、P0-Aから順次共通化・移行する。既存Coreの独立.NETライブラリ化、P0-A、P0-B、P0-C、P0-D～F、P0-F-62の順で検証する。各段階で要件、設計、テストを先行させる。検出アルゴリズムは変更しない。

### 3.2 初期依存関係調査

- src/ の6 C#ファイルはUnity API非依存。asmdefはnoEngineReferences=true。ただし独立csprojはなく、独立ビルドは未検証。
- Unity側のシーン構築、Raycast、SensorFrame変換はエンジン固有処理。
- P0-C/P0-D Runnerには検出処理が残る。P0DRunnerは取得時5266行。検出処理と検証専用処理を区別し、段階的に抽出する。
- 現行Coreの+X右、+Y上、+Z前方の座標規約を維持する。Godotの座標・回転・深度方向の差異は境界で吸収し、テストで確認する。

参照: [Core](src/)、[Unity Simulation](unity/Assets/WalkEdgeLight.Validation/Simulation/)。調査時のP0DRunner blob: 74cabe136ba34fde68dff9515ce8aa072d13d39d。

### 3.3 Core共通化方式（承認済み）

既存src/を共通C#ソースの単一正本として維持し、独立.NETビルド定義を追加する。ソースは複製しない。

UnityとGodotの両対応は移行期間中の一時的な状態であり、恒久的な両対応を要件としない。Coreにエンジン固有の条件分岐や両対応のためだけの互換コードを追加しない。将来の他エンジン対応のみを目的とした不要な抽象化も行わない。Unity専用ビルド定義は移行期間中のみ現行構成に維持し、移行完了後は不要なコード・設定を現行開発対象から除外する。既存Unity検証資産・結果の保存方針は維持する。

### 3.4 .NET選定方針（承認済み）

採用するGodotの推奨.NETバージョンを基準とする。Unity互換性のみを理由としたバージョン制限、マルチターゲット化、互換コード追加は行わない。Godotバージョン、対応.NET SDK、Coreターゲットフレームワーク、テスト基盤の順に決定する。具体的なバージョンは未確定。

### 3.5 Godot採用バージョン（承認済み）

Godot 4.8 stable .NET（Windows x86_64）を採用対象とする。公式リリース日は2026-12-10。公式要件は.NET SDK 10.0以上。Coreの具体的なターゲットフレームワークとSDKの固定バージョンは次の判断で確定する。ローカル動作は未検証。

参照: [Godot 4.8](https://godotengine.org/download/archive/4.8-stable/)、[C# prerequisites](https://docs.godotengine.org/en/4.8/tutorials/scripting/c_sharp/c_sharp_basics.html)、[4.8 migration guide](https://docs.godotengine.org/en/stable/tutorials/migrating/upgrading_to_godot_4.8.html)。

### 3.6 Coreターゲットフレームワーク（承認済み）

Coreはnet10.0の単一ターゲットとし、C# 14、.NET SDK 10.0系 x64を採用する。マルチターゲットおよびUnity互換コードは追加しない。具体的なSDKバージョンはローカル環境確認後に確定する。独立ビルドおよびGodot動作は未検証。

### 3.7 ローカル.NET環境確認

2026-12-17、利用者提示のdotnet --info、--list-sdks、--list-runtimesの結果から、SDK 10.0.401、Runtime 10.0.12、MSBuild 18.9.11、win-x64、Windows 10.0.26300を確認した。.NET環境要件を満たす。D:\\でglobal.jsonは未検出だが、リポジトリ内のSDK選択は未確認。追加ワークロードの警告は今回のWindows向け通常の.NETライブラリ開発では対処不要と判断する。SDK固定方式およびGodot動作は未確定・未検証。

### 3.8 SDKバージョン管理（承認済み）

最低SDKバージョンを10.0.401とし、global.jsonのrollForwardをlatestFeature、allowPrereleaseをfalseとする。同一major・minor内のfeature bandおよびパッチ更新を許容する。検証時には実際に使用したSDKバージョンを記録する。global.jsonの配置は3.9に従う。

参照: [Microsoft global.json](https://learn.microsoft.com/ja-jp/dotnet/core/tools/global-json#rollforward)。

### 3.9 SDK設定配置（承認済み）

global.jsonはvalidation/p0-synthetic/直下に配置し、Core、Godot、テストの共通設定とする。.NET CLIは同ディレクトリまたはその配下から実行する。リポジトリ全体には制約を設けない。

### 3.10 Godot環境検証（途中経過）

| 検証番号 | 結果 | 根拠 |
| --- | --- | --- |
| ENV-01 | PASS | 4.8.stable.mono.official.6b1d9928d、Windows win64配布ファイル |
| ENV-02 | PASS | Project Manager起動・終了、OpenGL 3.3.0 NVIDIA 610.47、RTX 4050 Laptop GPU、Compatibility、利用者確認 |
| ENV-03 | PASS | 2026-12-21、Godot.NET.Sdk/4.8.0、net10.0、SDK 10.0.401、復元・ビルド成功、23.8秒、提示ログ上警告・エラーなし |
| ENV-04 | 部分PASS | C#ロード、Readyメッセージ1回、シーン起動確認。Editor停止操作のみ未確認 |
| ENV-05 | PASS | --headless --path . --quit-after 60 res://main.tscn、Readyメッセージ1回、終了コード0 |

環境確認用プロジェクトはWalkEdgeLightGodotProbe。リポジトリ外で作成し、Godot自動生成csprojを変更せずにビルドした。Core独立ビルドおよびglobal.json適用は未検証。

### 3.11 テスト基盤（承認済み）

Coreの単体テストはNUnit、カバレッジ計測はCoverletを採用する。行・分岐カバレッジ100%を要求し、全テストにテスト番号を付与する。Core単体テストはGodotおよびUnityに依存させない。Godot固有処理はヘッドレス実行で検証し、P0合成検証は共通検証データに基づき判定する。自動実行にはPowerShellおよびGitHub Actionsを使用する。Godot専用外部テストフレームワークは現段階では追加しない。具体的なパッケージバージョン、実行基盤の詳細および.NET 10上での動作は未確定・未検証。

### 3.12 Core独立ライブラリ化要件（承認済み）

| 要件番号 | 要件 |
| --- | --- |
| CORE-REQ-01 | 既存src/をC#ソースの単一正本とする |
| CORE-REQ-02 | net10.0を単一ターゲットとする |
| CORE-REQ-03 | エンジン非依存でビルド可能とする |
| CORE-REQ-04 | 既存の公開APIおよび処理内容を維持する |
| CORE-REQ-05 | Godotからプロジェクト参照できる構成とする |
| CORE-REQ-06 | Unity互換性維持専用コードを追加しない |
| CORE-REQ-07 | NUnitによる単体テストを実行可能とする |
| CORE-REQ-08 | 行・分岐カバレッジ100%を検証可能とする |
| CORE-REQ-09 | ビルド生成物をGit管理対象から除外する |
| CORE-REQ-10 | 承認済みSDKバージョン管理方針を適用する |
| CORE-REQ-11 | CLIによるビルド・テストを可能とする |

対象外：検出アルゴリズム変更、P0-A～F Runner共通化、Godot固有センサー処理、投影条件固定処理、Unity資産削除。

### 3.13 Coreプロジェクト配置（承認済み）

validation/p0-synthetic/直下にglobal.jsonおよび.gitignoreを配置する。既存src/にWalkEdgeLight.Validation.Core.csprojを追加し、既存C#ソースの移動・複製は行わない。tests/Core.Tests/にWalkEdgeLight.Validation.Core.Tests.csprojを配置し、Reconstruction/、Sensors/の構造をテスト対象に対応させる。SDK標準のC#ファイル自動収集を利用する。既存asmdef、package.jsonは移行完了まで維持し、両対応専用コードは追加しない。

### 3.14 Coreビルド設定（承認済み）

Microsoft.NET.Sdk、TargetFramework=net10.0、OutputType=Library、AssemblyName=WalkEdgeLight.Validation.Core、RootNamespace=WalkEdgeLight.Validation、LangVersion=14.0、ImplicitUsings=disable、Nullable=enable、TreatWarningsAsErrors=falseとする。外部パッケージは追加しない。警告は個別評価し、一律抑制しない。既存コードの修正が必要な場合は変更内容を確認してから実施する。

### 3.15 単体テスト実行基盤（承認済み）

Microsoft.Testing.Platform（MTP）を採用し、NUnit、Coverlet.MTP、.NET 10、dotnet testを組み合わせる。VSTestとの両対応は要件としない。行・分岐カバレッジ100%を維持する。具体的なパッケージバージョン、相互依存関係、カバレッジ閾値の自動判定方法は確認後に確定する。

### 3.16 NuGetパッケージ管理（承認済み）

validation/p0-synthetic/直下のDirectory.Packages.propsによる中央パッケージ管理とpackages.lock.jsonによる依存関係のロックを採用する。ロックファイルはGit管理対象とし、通常の自動検証はロックモードで復元する。パッケージ更新時は明示的にロックファイルを更新する。独自管理機構は作成しない。具体的なパッケージバージョンおよびGodot SDKとの併用は未検証。

### 3.17 パッケージ選定方針（承認済み）

選定時点の最新安定版を候補とし、プレビュー版は採用しない。復元、テスト検出・実行、終了コード、行・分岐カバレッジ、閾値未達時の異常終了、ロックモード復元を検証してから採用バージョンを確定する。互換性に問題がある場合は安定版の組み合わせを再選定する。

### 3.18 テスト基盤事前検証場所（承認済み）

P0-F-62-ENV-06はリポジトリ外のD:/WORKPLACE/M1SH/DEV/DotNet/WalkEdgeLightTestProbeで実施する。最小検証用ライブラリでテスト基盤を検証し、検証専用コードは本体に持ち込まない。検証ケースENV-06-01～14の詳細設計とパッケージバージョン確認を先行する。

### 3.19 ENV-06異常系切替方式（承認済み）

ソース変更を原則不要とし、テストフィルター等で正常系、意図的失敗、行カバレッジ不足、分岐カバレッジ不足、テスト未検出を切り替える。正常系には意図的失敗テストを含めない。依存関係不整合は検証環境のコピーで設定を変更して確認する。検証用ライブラリは別行のif分岐と同一行の条件演算子を用い、行不足と分岐単独不足を区別する。実際の計測結果と閾値判定方法は未検証。

### 3.20 ENV-06パッケージ候補確認

2026-12-25、利用者のローカル環境からNuGet公式Package Base Address APIを参照し、ENV-06-PRE-01の取得成功を確認した。最新安定版候補はNUnit 5.0.0、NUnit3TestAdapter 6.4.0、Microsoft.Testing.Platform 2.5.3、coverlet.MTP 10.1.1。依存条件および実行互換性は未検証であり、採用バージョンは未確定。

### 3.21 ENV-06パッケージ依存関係確認

2026-12-26、利用者提示のNuGet公式nuspec取得結果によりENV-06-PRE-02の直接依存関係の静的確認をPASSとした。NUnit 5.0.0はnet10.0、NUnit3TestAdapter 6.4.0はnet8.0、MTP 2.5.3はnet9.0、coverlet.MTP 10.1.1はnet10.0の互換グループを候補とする。AdapterはVSTestBridgeおよびMTP.MSBuild 2.5.3以上、AdapterUtilities 18.12.0以上、DependencyModel 8.0.2以上を要求する。coverlet.MTPはMTP 2.5.2以上およびMicrosoft.Extensions.Configuration、Configuration.Json、DependencyInjection 10.0.14以上を要求する。直接依存条件に明示的な矛盾は確認されなかった。推移的依存の解決、実際の資産選択、NUnit実行互換性およびカバレッジ動作は未検証。採用バージョンはENV-06合格後に確定する。

### 3.22 ENV-06カバレッジ閾値判定（承認済み）

Coverlet.MTPの標準閾値判定機能を優先する。行・分岐とも100%を要求し、いずれかの未達時は終了コード非0とする。標準機能で実現できない場合のみPowerShellによるレポート判定を再検討する。実際のオプションと動作は未確認であり、復元後のヘルプおよび実行検証で確認する。

### 3.23 ENV-06テスト仕様

[ENV-06テスト仕様](P0-F-62-ENV-06-test-spec.md)を作成した。単体テスト5件、基盤検証14件、証跡保存および採用判定を定義する。仕様登録コミット: 65bb31db7b02fcdd236c9445e3def121655852be。テストコード、検証用ライブラリおよび実行検証は未着手。

### 3.24 ENV-06検証環境作成結果

2026-12-28、利用者提示のSETUP-01結果により設定4ファイルおよびテストコード1ファイルの存在、BranchProbe.csの未作成を確認した。SETUP-01-01～06はPASS。内容の妥当性、SDK選択、復元、ビルドおよびテスト実行は未検証。次はENV-06-01～04を実施する。

### 3.25 ENV-06-01～04実行結果

2026-12-29、利用者提示ログによりENV-06-01～04をPASSとした。SDK 10.0.401、Runtime 10.0.12、MSBuild 18.9.11、win-x64、検証用global.json認識。復元終了0、全体9.8秒、提示ログ上依存競合警告なし。直接依存4件は3.20の候補と一致し、推移的依存18件、ProjectReference 1件を確認した。ロックファイル2件を生成・保存した。

- src/Probe.Core/packages.lock.json SHA256: `2241481B7E74DCDCD600303146B730ECC12CBD8E49AA55755EF95EE499FE229A`
- tests/Probe.Core.Tests/packages.lock.json SHA256: `9A5E7F05A0B54E6B3EA1AFE93B02CC6F2DBAAF4EF9FCE4020D24218305EF64E4`
- 証跡: `D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/P0-F-62-ENV-06/ENV-06-01-04-20261229-005250`

次はENV-06-05のlocked-mode復元。ビルド、テスト実行、カバレッジ判定は未検証であり、採用バージョンは未確定。

### 3.26 ENV-06-05実行結果

2026-12-29、利用者提示ログによりENV-06-05-A～DをPASSとした。復元前のロック2件のSHA256は3.25の基準値と一致し、locked-mode復元は終了0、全体3.2秒。復元後のSHA256およびファイル数2件は不変。証跡: `D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/P0-F-62-ENV-06/ENV-06-05-20261229-030111`。依存不整合時の拒否はENV-06-14で検証する。次は検証用ライブラリ作成、ビルドおよび実行オプション確認。

### 3.27 ENV-06-SETUP-02実行結果

2026-12-30、利用者提示ログによりSETUP-02-A～DをPASSとした。BranchProbe.cs SHA256: `9E5B656DF4D2278AADC04BF4D5BD57AFE02A56733EC0DFFA1FF090F896A62B82`。Debugビルド終了0、5.1秒、テストDLL生成、MTP 2.5.3 win-x64/net10.0のヘルプ取得終了0。--list-tests、--filter、--minimum-expected-tests、--zero-tests-policy、--results-directory、--coverlet、--coverlet-include、--coverlet-output-format、--coverlet-threshold、--coverlet-threshold-type、--coverlet-threshold-statの存在を確認した。標準閾値機能を優先する方針を維持する。複数閾値種別の指定方法、実際の判定・出力先は未検証。証跡: `D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/P0-F-62-ENV-06/SETUP-02-20261230-214750`。次はENV-06-06の正常系テスト検出をdotnet test経由で確認する。

### 3.28 ENV-06-06実行結果

2026-12-31、利用者提示ログによりENV-06-06-A～DをPASSとした。dotnet test経由で --list-tests --filter TestCategory=Normal を実行し、終了0、PROBE_TC_001～004の4件のみ検出、005は除外された。証跡: `D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/P0-F-62-ENV-06/ENV-06-06-20261231-002443162`。次はENV-06-07正常系実行。カバレッジおよび異常終了動作は未検証。

### 3.29 ENV-06-07実行結果

2026-12-31、利用者提示ログおよび実行サマリーによりENV-06-07-A～GをPASSとした。dotnet test経由、TestCategory=Normal、最低期待件数4、zero-tests-policy strictで終了0。PROBE_TC_001～004全件成功、合計4、失敗0、スキップ0、005除外。全体3.598秒。証跡: `D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/P0-F-62-ENV-06/ENV-06-07-20261231-004656578`。次はENV-06-08意図的アサーション失敗と非0終了の確認。カバレッジは未検証。

### 3.30 ENV-06-08実行結果

2026-12-31、利用者提示ログによりENV-06-08-A～DをPASSとした。TestCategory=IntentionalFailureでPROBE_TC_005のみ実行、合計1、失敗1、成功0、スキップ0、終了2。Assert.That(BranchProbe.EvaluateBranch(1), Is.EqualTo(0)) の期待値0、実際値1を確認。全体5.818秒。証跡: `D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/P0-F-62-ENV-06/ENV-06-08-20261231-075332017`。次はENV-06-09～10の正常系カバレッジ計測。標準閾値の動作は未検証。

### 3.31 ENV-06-09～10初回実行結果

2027-01-01、利用者提示ログを確認。Normal 4件成功、失敗0、スキップ0、終了0、全体6.656秒。Coverletのinclude、cobertura、threshold 100、threshold-type line,branch、threshold-stat totalを指定したが、証跡ディレクトリ内の *.cobertura.xml 検出数0。ENV-06-09および10はNOT_VERIFIEDとし、計測・閾値動作をPASSとしない。証跡: `D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/P0-F-62-ENV-06/ENV-06-09-10-20270101-154447703`。次は設定変更や再実行に先立ち、検証プロジェクトと今回の証跡内の生成ファイルを調査する。原因未確定。

### 3.32 ENV-06-09-10-DIAG-01調査結果

2027-01-01、利用者提示ログにより、初回証跡のTestResults内に `coverage.cobertura.010127064454294.xml`（2654 bytes、15:44:54更新）が存在することを確認した。旧検索条件 `*.cobertura.xml` が識別文字列付きファイル名に一致しないことが未検出原因。Coverlet関連DLL、依存関係、設定も確認した。検索条件を `coverage.cobertura*.xml` に修正し、既存レポートの内容を検証する。再実行・再ビルド・設定変更は不要。ENV-06-09/10は内容確認まで保留。証跡: `D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/P0-F-62-ENV-06/ENV-06-09-10-DIAG-01-20270101-163015142`。

### 3.33 ENV-06-09～10 R1検証結果

2027-01-01、既存Coberturaレポートの原本・複製SHA256一致（`2DC4D80F9C0FAA3101D75B14F718900DC16332840EF4D69FFDAC5D9772F6A3E8`）、Probe.Coreのみ、行7/7、分岐4/4、両メソッド100%を確認した。初回の正常系4件成功・終了0と合わせENV-06-09/10をPASSとする。EvaluateBranchは6行・2分岐、EvaluateConditionalは1行・2分岐。証跡: `D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/P0-F-62-ENV-06/ENV-06-09-10-R1-20270101-224519021`。次はENV-06-11で002を除外し、行・分岐不足による標準閾値の非0終了を確認する。閾値未達動作は未検証。

### 3.34 ENV-06-11初回実行結果

利用者提示ログにより正常系001/003/004の3件成功、失敗0、スキップ0、終了14、Probe.Coreのみ、行6/7、分岐3/4、30行目未通過、25行目1/2、45行目2/2を確認。予測一致。閾値診断メッセージ候補0件のため異常終了原因の最終確認まで保留。証跡: `D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/P0-F-62-ENV-06/ENV-06-11-20270101-224727170`。次は同じフィルターで閾値のみ無効にした対照実行を行い、終了コードと計測値を比較する。

### 3.35 ENV-06-11-R1対照検証結果

2027-01-02、閾値指定を除いた対照実行で001/003/004の3件成功、失敗0、スキップ0、終了0、Probe.Coreのみ、行6/7、分岐3/4、行別hitsおよび分岐通過状況が初回と一致した。閾値指定ありの終了14と対照の終了0を比較し、ENV-06-11をPASSと確定する。詳細閾値メッセージは未取得、終了14の公式定義は未照合。証跡: `D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/P0-F-62-ENV-06/ENV-06-11-R1-20270102-012621159`。レポートSHA256 `3C40FF991DEA0A3F0BB6FE1110790333BB2E61C3C4BE1C0C2AC21D62CFD83D8D`。次はENV-06-12、004除外による行100%・分岐不足時の標準閾値検証。

### 3.36 ENV-06-12分岐単独不足検証結果

2027-01-02、001/002/003の3件成功、失敗0、スキップ0、終了14、Probe.Coreのみ、行7/7、分岐3/4、25行目2/2、45行目1/2、詳細予測一致を確認。ENV-06-11-R1の対照結果と合わせPASSと評価する。今回単独の閾値なし対照実行は未実施、詳細閾値メッセージ未取得、終了14の公式定義未照合。証跡: `D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/P0-F-62-ENV-06/ENV-06-12-20270102-013747756`。レポートSHA256 `62BA709BEB3367183E18D017F8BF6EFEC2F25F28A58F94006B2F3405D47FF51C`。次はENV-06-13のテスト未検出時の非0終了検証。

### 3.37 ENV-06-13テスト未検出検証結果

2027-01-02、存在しないカテゴリ指定で検出0件・終了8、実行0件・終了8、最小期待数1件のポリシー違反メッセージを確認。ENV-06-13はPASS。証跡: `D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/P0-F-62-ENV-06/ENV-06-13-20270102-015938744`。discovery.log 808 bytes、execution.log 1020 bytes。トランスクリプト停止後のverification.logサイズは未確認。次はENV-06-14、隔離コピーで依存バージョン不整合時のlocked restore拒否を検証する。

### 3.38 ENV-06-14依存不整合検証結果

2027-01-02、原本8ファイルのSHA256一致による隔離コピー、SDK10.0.401、変更前locked restore終了0・ロック2件不変を確認。隔離側NUnit指定を5.0.0から4.0.0に変更し、locked restore終了1、NU1004（要求範囲変更によるロック不整合）を確認。隔離側ロック2件および原本8ファイルはSHA256不変、原本NUnit5.0.0維持。ENV-06-14はPASS。証跡: `D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/P0-F-62-ENV-06/ENV-06-14-20270102-021808035`。

### 3.39 ENV-06総合評価

ENV-06-01～14は全14項目PASS。NUnit5.0.0、NUnit3TestAdapter6.4.0、Microsoft.Testing.Platform2.5.3、coverlet.MTP10.1.1の検証構成は採用条件を満たした。正式採用は利用者承認待ち。Coverlet終了14の公式定義・詳細閾値メッセージは未確認、ENV-06-12は既存対照結果に基づく評価。行単独不足の独立検証は未実施。Godotプロジェクトとの統合および本体Coreのカバレッジは未検証。本体実装・設定は変更しない。

### 3.40 P0-F-62-MIG-21 .NETテスト基盤正式採用

2027-01-02、利用者A案承認。3.39の検証済み4パッケージを正式採用する。SDK10.0.401以上の10.0系安定版、latestFeature、allowPrerelease=false、net10.0、C#14、MTP、テスト番号必須、行・分岐各100%、Coverlet標準閾値（total、line,branch）、strict、実行対象に応じた最小期待件数、中央パッケージ管理、ロックのGit管理、自動検証時locked-mode、明示的更新と再検証を採用する。独自実行基盤・閾値判定・VSTest両対応コードは作成しない。追加環境検証は現段階では行わず、Core独立ライブラリ詳細設計へ進む。3.39の未確認事項は維持する。本体設定・実装はまだ変更しない。

### 3.41 P0-F-62-MIG-22 入力値検証方針

利用者C案承認。既存公開API・処理・例外動作を維持し、現行動作を単体テストの基準とする。入力値検証の課題を記録し、Godot移行または正式仕様策定時に対応要否を評価する。今回の独立化では変更しない。

| 課題ID | 対象 | 現行実装の確認事項 |
| --- | --- | --- |
| CORE-ISSUE-01 | CameraIntrinsics | 焦点距離・画像寸法等の妥当性検証なし |
| CORE-ISSUE-02 | DepthFrame | null配列の明示検証なし |
| CORE-ISSUE-03 | Pose3 | Quaternionの正規化・妥当性検証なし |
| CORE-ISSUE-04 | SensorFrame | 引数の妥当性検証なし |
| CORE-ISSUE-05 | PointReconstructor | null frameおよび内部パラメーターの妥当性の明示検証なし |
| CORE-ISSUE-06 | GroundPlaneEstimator | 非有限点の明示検証なし |

上記は現行ソースの特性であり、不具合確定または将来の修正承認ではない。

### 3.42 P0-F-62-MIG-23 単体テスト分類方針

利用者C案承認。NUnit標準CategoryでSpecification（正常系、境界値、規定済み異常系、数値精度）とCharacterization（未規定入力、現行例外動作、移行時の動作維持）を区別する。両分類を通常実行および総合カバレッジ計測に含め、行・分岐各100%を要求する。特性確認の期待値は将来の正式API仕様として保証しない。承認済み仕様変更時に対応テストを見直す。独自管理機構は作成しない。次はテスト番号、Category、ファイル配置の詳細設計。

### 3.43 P0-F-62-MIG-24 テスト番号・配置

利用者B案承認。対象型単位で `CORE-{対象識別子}-TC-{連番3桁}` を採番し、メソッド名は `CORE_{対象識別子}_TC_{連番}_{検証内容}` とする。識別子はCameraIntrinsics=CI、DepthFrame=DF、Pose3=P3、SensorFrame=SF、PointReconstructor=PR、Plane3=PL、GroundPlaneEstimator=GPE。tests/Core.Tests/SensorsおよびReconstruction配下に対象型ごとの<Type>Tests.csを配置し、分類は同一ファイル内のNUnit Categoryで管理する。番号はCore全体で一意、追加は対象型末尾、削除は欠番、再利用禁止、分類変更で改番しない。仕様書とコードで同一番号を使用し、パラメーター化テストも個々のケースを識別可能とする。次は数値演算テストの精度・許容誤差設計。

### 3.44 P0-F-62-MIG-25 数値演算テスト許容誤差

利用者C案承認。Core単体テストは物理量別に判定する。整数・bool・格納値は完全一致、参照は同一参照、例外型は完全一致、nullは明示判定。3D座標はユークリッド距離1e-5 m以下、符号付き距離・平面オフセットは絶対誤差1e-5 m以下、単位法線はベクトル差の大きさ1e-5以下。現行PoCの数m程度の範囲を対象とする初期値であり実測未確認。統合検証の1mmは変更しない。同一物理量の許容値を共通化し単位を明記する。期待値は可能な限り解析的真値とし、対象と同一計算式による期待値生成は原則禁止。NaN・Infinityは明示判定。無承認の許容誤差緩和は禁止する。

### 3.45 P0-F-62-MIG-26 テスト共通処理

利用者B案承認。tests/Core.Tests/Common/TestTolerances.cs に許容誤差定数のみ共通化する。PositionToleranceMetres、DistanceToleranceMetres、PlaneOffsetToleranceMetresは各1e-5 m、UnitNormalToleranceは1e-5（無次元）。判定はNUnitおよび.NET標準機能を使用し、テストデータは個別記述する。独自アサーション・汎用データ生成機構は作成しない。カバレッジ対象はCore本体のみとし、テストおよび支援コードを除外する。

### 3.46 P0-F-62-MIG-27 ビルド生成物配置

利用者B案承認。validation/p0-synthetic/Directory.Build.props に UseArtifactsOutput=true を設定し、SDK標準Artifacts Output Layoutを採用する。生成物は同階層のartifacts/に配置し、artifacts/、bin/、obj/、TestResults/をGit管理対象外とする。設定、ソース、packages.lock.jsonはGit管理する。継続検証証跡は既存バックアップ方針に従う。独自出力管理機構およびUnity互換性専用コードは追加しない。MTP・Coverletとの組み合わせはCore独立化検証、Godotとの組み合わせはGodot連携工程で確認する。現時点では未検証。

### 3.47 P0-F-62-MIG-28 Core独立ライブラリ詳細設計

利用者承認により、[Core独立ライブラリ詳細設計](P0-F-62-core-design.md)を登録した。CORE-REQ-01～11、プロジェクト配置、SDK・パッケージ管理、公開7型の現行API・動作、単体テスト設計、許容誤差、行・分岐100%ゲート、CLI、生成物・証跡、既知課題・完了判定を整理した。現行6 C#ファイルをdevelopから再取得して照合した。本体の設定・ソース・テストコードには変更なし。設計登録コミット: 720396835de068119d23907e2e12ea16e62dd1a3。次はCore単体テスト仕様の作成・承認であり、本体の実装・実行検証は未着手。Godot連携およびその他の未検証事項は設計書13章に維持する。

### 3.48 P0-F-62-MIG-29 Core単体テスト仕様作成

利用者の作成承認に基づき、[Core単体テスト仕様](P0-F-62-core-test-spec.md)を登録した。現行6 C#ファイルのblob SHAと詳細設計7.8の一致を再確認。公開7型、Specification 46件、Characterization 19件、合計65件のケースを設計し、入力・期待値・テスト番号・対象処理（短絡分岐を含む）の対応と合格ゲートを定義した。登録コミット: b816c98510cbe526c64c6fa546bbbcd9760a77c6。個別ケースの承認待ち。テストコード・設定・本体ソース未変更。カバレッジ100%および数値精度は実測未確認であり、仕様承認後にテストコードを先行作成する。

### 3.49 P0-F-62-MIG-30 Core単体テストコード先行作成

利用者が3.48の全65件の仕様を承認。tests/Core.Tests/配下に対象7型のテストファイル7件とCommon/TestTolerances.csを追加した。65件の一意なテスト番号、公開テストメソッド名、Category（Specification 46、Characterization 19）を承認仕様と照合し一致。登録した8ファイルを再取得し内容一致、既存Coreソース6ファイルのblob SHA不変、コード登録範囲のGit差分は8追加のみを確認した。共通化は承認済み4許容誤差定数のみ、入力データは各テストで独立記述した。コード登録コミット範囲: fa2497e19aaf3bc35a25a911130e06b836b914bf ～ 91bcafb642b00254eb0365051d4f107c7c30cb80。テスト仕様の承認・登録状態を反映（fe7d566907977b31d58f91e91f52a27df73990f6）。ビルド設定・既存本体・Unity資産は変更していない。静的照合に限るPASSであり、コンパイル、テスト検出・実行、数値精度、行・分岐カバレッジは未検証。次は設計書に基づく独立.NETビルド・テスト設定の作成。

## 4. 判定原則

エンジン間では共通の幾何学的真値と許容誤差を基準とし、Fingerprint完全一致は要求しない。同一エンジン・同一条件での再現性は完全一致を要求する。既存の境界検出合格基準を緩和しない。深度・3D点群座標の数値計算許容誤差は1mmを維持する。

Godotでの実現性・移行工数は未検証。境界検出アルゴリズムは変更しない。

---

[WalkEdgeLight](../../README.md) > [Validation](../README.md) > [P0 Synthetic Validation](README.md) > P0-F-62 移行計画
