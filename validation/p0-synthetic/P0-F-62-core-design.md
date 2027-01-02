[WalkEdgeLight](../../README.md) > [Validation](../README.md) > [P0 Synthetic Validation](README.md) > [P0-F-62 移行計画](P0-F-62-migration-plan.md) > Core独立ライブラリ詳細設計

# P0-F-62 Core独立ライブラリ詳細設計

## 1. 目的・適用範囲

既存のエンジン非依存C#ソースを独立.NETライブラリとしてビルドし、単体テストを実行可能にする。現行PoCの動作を維持し、Godot移行に先立つ基盤を整える。本書は[移行計画](P0-F-62-migration-plan.md)の3.12～3.46に基づく。ENV-06の[テスト仕様](P0-F-62-ENV-06-test-spec.md)および移行計画3.25～3.40に記録した実測結果を基礎とする。

対象はsrc/の既存6 C#ファイル（公開7型）、独立ビルド定義、テストプロジェクト、依存管理、生成物管理、CLI検証とする。検出アルゴリズム変更、Runnerの抽出、Godot固有センサー処理、投影条件固定、Unity資産削除は対象外。Probe専用ライブラリ／テストは本体に導入しない。本書は設計であり、実装・動作検証済みであることを意味しない。

## 2. 要件対応

| 要件 | 設計上の対応 | 対応章 |
| --- | --- | --- |
| CORE-REQ-01 | src/を単一正本としてSDK標準収集 | 3, 6 |
| CORE-REQ-02 | net10.0の単一ターゲット | 4 |
| CORE-REQ-03 | エンジン非依存ライブラリ | 4～7 |
| CORE-REQ-04 | 公開API・処理・例外動作の維持 | 7, 8, 13 |
| CORE-REQ-05 | GodotからProjectReference可能なcsproj構成 | 3, 6 |
| CORE-REQ-06 | Unity互換専用コードを追加しない | 3, 6 |
| CORE-REQ-07 | NUnit/MTPによる単体テスト | 5, 8, 11 |
| CORE-REQ-08 | 行・分岐各100% | 9, 10 |
| CORE-REQ-09 | 生成物をGit管理対象外とする | 12 |
| CORE-REQ-10 | SDK管理方針を適用 | 4 |
| CORE-REQ-11 | CLIビルド・テスト | 11, 14 |

CORE-REQ-05の実際のGodotプロジェクトからの参照・ビルド・実行は後続Godot連携工程の検証対象であり、独立化時点で実証済みとはしない。

## 3. ディレクトリ構成

以下は独立化後の関連ファイルの構成であり、既存ファイルの削除・移動を指示するものではない。

```text
validation/p0-synthetic/
  global.json
  Directory.Packages.props
  Directory.Build.props
  .gitignore
  src/
    WalkEdgeLight.Validation.Core.csproj
    packages.lock.json
    Sensors/
      CameraIntrinsics.cs
      DepthFrame.cs
      Pose3.cs
      SensorFrame.cs
    Reconstruction/
      PointReconstructor.cs
      GroundPlaneEstimator.cs
    （既存asmdef、package.json等を維持）
  tests/
    Core.Tests/
      WalkEdgeLight.Validation.Core.Tests.csproj
      packages.lock.json
      Common/
        TestTolerances.cs
      Sensors/
        CameraIntrinsicsTests.cs
        DepthFrameTests.cs
        Pose3Tests.cs
        SensorFrameTests.cs
      Reconstruction/
        PointReconstructorTests.cs
        Plane3Tests.cs
        GroundPlaneEstimatorTests.cs
  artifacts/                       （生成物・Git管理外）
  P0-F-62-migration-plan.md
  P0-F-62-core-design.md
  P0-F-62-core-test-spec.md          （後続工程で作成）
```

既存src/のC#ファイルは移動・複製しない。テストはsrc/の外側に置く。既存Unity関連資産およびビルド定義を維持する。既存の設定ファイルに追記が必要な場合は最新内容を取得し、他の既存設定を維持する。

## 4. SDK・ビルド設定

global.jsonはvalidation/p0-synthetic/直下に配置し、同階層以下から.NET CLIを実行する。SDKの最低値10.0.401、rollForward=latestFeature、allowPrerelease=false。test.runnerはMicrosoft.Testing.Platformとする。使用SDKは実行時に記録する。

| MSBuildプロパティ | Core | Core.Tests |
| --- | --- | --- |
| SDK | Microsoft.NET.Sdk | Microsoft.NET.Sdk |
| TargetFramework | net10.0 | net10.0 |
| OutputType | Library | Exe |
| LangVersion | 14.0 | 14.0 |
| ImplicitUsings | disable | disable |
| Nullable | enable | enable |
| RestorePackagesWithLockFile | true | true |
| IsTestProject | 設定対象外 | true |
| EnableNUnitRunner | 設定対象外 | true |

CoreのAssemblyName=WalkEdgeLight.Validation.Core、RootNamespace=WalkEdgeLight.Validation、TreatWarningsAsErrors=false。警告を個別評価し、一律抑制しない。既存ソースの修正が必要と判明した場合は別途変更内容を承認する。Directory.Build.propsでUseArtifactsOutput=trueとする（MIG-27）。マルチターゲット化は行わない。

## 5. パッケージ・依存管理

Directory.Packages.propsで中央管理（ManagePackageVersionsCentrally=true）する。Coreは外部PackageReferenceを持たず、テストは下表の4パッケージを直接参照する。テストのProjectReferenceは ../../src/WalkEdgeLight.Validation.Core.csproj とする。

| パッケージ | 採用バージョン |
| --- | --- |
| NUnit | 5.0.0 |
| NUnit3TestAdapter | 6.4.0 |
| Microsoft.Testing.Platform | 2.5.3 |
| coverlet.MTP | 10.1.1 |

各プロジェクトのpackages.lock.jsonを生成・Git管理する。ENV-06のロックファイルを流用せず、本体のプロジェクト名・依存関係で生成する。通常の自動検証はlocked-modeで復元し、要求バージョンと解決済み直接依存を確認する。更新時は明示的に依存を変更・ロック更新し、再検証する。ロック不整合を自動修復して検証を続行しない。独自パッケージ管理機構やVSTest両対応は導入しない。

## 6. Coreライブラリ構成

CoreはSystem、System.Collections.Generic、System.Numerics等の.NET標準機能を利用する。SDK標準のC#ファイル収集を使用する。UnityEngine、Godot、検証用Runner、テストアセンブリをCoreの依存先としない。GodotにはCore csprojへのProjectReferenceで提供する予定とし、座標変換等のエンジン固有処理は後続の境界側で扱う。CoreにUnity互換用条件分岐、互換専用コード、不要な抽象化を追加しない。

| 名前空間 | 型 | 責務 |
| --- | --- | --- |
| WalkEdgeLight.Validation.Sensors | CameraIntrinsics | 投影内部パラメーター保持 |
| 同上 | DepthFrame | 深度・有効性配列、画像寸法 |
| 同上 | Pose3 | カメラ点の姿勢変換 |
| 同上 | SensorFrame | 1フレームの観測情報保持 |
| WalkEdgeLight.Validation.Reconstruction | PointReconstructor | 深度からカメラ／世界座標への復元 |
| 同上 | Plane3 | 平面パラメーターと符号付き距離計算 |
| 同上 | GroundPlaneEstimator | 理想点群からの最小二乗平面推定 |

## 7. 公開APIおよび現行動作

本章は現行ソースから確認した動作である。新たな入力制限や例外仕様を追加しない。未規定入力の動作は特性確認の対象であり、将来の正式APIの保証とは区別する。

### 7.1 CameraIntrinsics（CI）

readonly struct。コンストラクター (double fx, double fy, double cx, double cy, int width, int height)。Fx、Fy、Cx、Cy、Width、Heightの読み取り専用プロパティに引数をそのまま保持する。明示的入力検証なし。

### 7.2 DepthFrame（DF）

sealed class。コンストラクター (int width, int height, float[] depthMetres, bool[] valid)。Width、Height、DepthMetres、Validを公開する。幅または高さが0以下ならArgumentOutOfRangeException（ParamNameはwidth）。width*heightはchecked演算とし、オーバーフローはOverflowException。いずれかの配列長が積と不一致であればArgumentException。正常時は配列を複製せず同一参照を格納する。null配列は明示検証されず、対応するLength評価に到達すればNullReferenceExceptionとなる（短絡評価順序に依存）。

### 7.3 Pose3（P3）

readonly struct。コンストラクター (Vector3 position, Quaternion rotation)。Position、Rotationをそのまま保持する。TransformPoint(Vector3 cameraPoint)は Position + Vector3.Transform(cameraPoint, Rotation) を返す。Quaternionの妥当性検証・正規化は行わない。

### 7.4 SensorFrame（SF）

sealed class。コンストラクター (long frameId, double timestampSeconds, CameraIntrinsics intrinsics, Pose3 cameraToWorld, DepthFrame depth)。FrameId、TimestampSeconds、Intrinsics、CameraToWorld、Depthに格納する。Depthは同一参照。整合性・nullを含め明示的入力検証なし。

### 7.5 PointReconstructor（PR）

static class。ReconstructCameraPoint(SensorFrame frame, int u, int v)およびReconstructWorldPoint(SensorFrame frame, int u, int v)はVector3?を返す。

カメラ点は次の順に処理する。

1. frame.Intrinsicsを取得し、u、vをunsigned比較で画像寸法と照合する。正の画像寸法における範囲外座標はArgumentOutOfRangeException。
2. Depthの幅または高さがIntrinsicsと不一致ならInvalidOperationException。
3. index = v * Width + u。Valid[index]がfalseならnull。
4. z = DepthMetres[index]。NaN、正負Infinity、0以下ならnull。
5. x = ((u + 0.5) - Cx) / Fx * z、y = -((v + 0.5) - Cy) / Fy * z。x、yはfloatへ変換し、Vector3(x, y, z)を返す。

座標は+X右、+Y上、+Z前方、深度はメートル単位のZ深度、ピクセル中心は0.5オフセット。世界点はカメラ点が存在すればCameraToWorld.TransformPointで変換し、nullならnullを返す。frameや内部パラメーターの追加検証は行わない。

### 7.6 Plane3（PL）

struct。コンストラクター (Vector3 normal, float offset)。Normal、Offsetは公開get／private set。コンストラクターで正規化しない。SignedDistance(Vector3 point)は Vector3.Dot(Normal, point) + Offset を返す。幾何学的な単位距離として扱うには単位法線が必要であるが、現行APIはそれを強制しない。

### 7.7 GroundPlaneEstimator（GPE）

static class。FitLeastSquares(IList<Vector3> points)はPlane3を返す。

- pointsがnullならArgumentNullException（points）、Countが3未満ならArgumentException（points）。
- 重心を求め、重心からの差の二次積和xx、xy、xz、yy、yz、zzを現行実装どおり算出する。
- det = xx * zz - xz * xz。Math.Abs(det) < 1e-12ならInvalidOperationException。
- y = a*x + b*z + c の近似として a = (xy*zz-yz*xz)/det、b = (yz*xx-xy*xz)/det を算出する。
- normal = Vector3.Normalize(new Vector3((float)-a, 1f, (float)-b))、offset = -Vector3.Dot(normal, centroid)。
- 非有限点の明示検証なし。一般の任意向き平面への変更や外れ値除去は行わない。

### 7.8 参照した現行ソース

以下は設計作成時にdevelopから取得したGit blob SHA。実装時に最新ソースとの照合を行う。

| ファイル（src/相対） | blob SHA |
| --- | --- |
| [Sensors/CameraIntrinsics.cs](src/Sensors/CameraIntrinsics.cs) | dad0604e5362f4cc22cb646fbd60126b4f98849f |
| [Sensors/DepthFrame.cs](src/Sensors/DepthFrame.cs) | 99eb2cf27b5b190857d26a74fc324fdb89d02f7f |
| [Sensors/Pose3.cs](src/Sensors/Pose3.cs) | d3c14086431f5c121de2fcfe1ac51a1a39a1420c |
| [Sensors/SensorFrame.cs](src/Sensors/SensorFrame.cs) | f278b5c778b7ebc99782a6c0c9832ce31b44aaf6 |
| [Reconstruction/PointReconstructor.cs](src/Reconstruction/PointReconstructor.cs) | 5fe490e2f319e33e268672d2853bfb87de869594 |
| [Reconstruction/GroundPlaneEstimator.cs](src/Reconstruction/GroundPlaneEstimator.cs) | 26c4b5d8f532f9727fc17a198ec05f4ec6cbcdc1 |

## 8. 単体テスト設計

NUnit標準CategoryのSpecification（正常、境界、規定異常、数値精度）とCharacterization（未規定入力、現行例外動作、動作維持）を使用し、通常実行および総合カバレッジには双方を含める。Characterizationは将来のAPI保証ではない。正式仕様変更を承認した場合に見直す。

番号はCORE-{対象識別子}-TC-{3桁連番}、メソッド名はCORE_{対象識別子}_TC_{連番}_{検証内容}とする。Core全体で一意、対象型ごとに末尾追加し、削除番号は欠番・再利用不可、分類変更で改番しない。パラメーター化テストも個別に識別可能とする。

| 対象 | 識別子 | テストファイル（tests/Core.Tests/相対） | 主な検証対象 |
| --- | --- | --- | --- |
| CameraIntrinsics | CI | Sensors/CameraIntrinsicsTests.cs | 格納値、未規定値 |
| DepthFrame | DF | Sensors/DepthFrameTests.cs | 寸法、配列長、同一参照、境界、例外・短絡 |
| Pose3 | P3 | Sensors/Pose3Tests.cs | 格納値、姿勢変換、現行特性 |
| SensorFrame | SF | Sensors/SensorFrameTests.cs | 各格納値、深度参照、現行特性 |
| PointReconstructor | PR | Reconstruction/PointReconstructorTests.cs | 座標範囲、寸法不整合、有効フラグ、深度特性、カメラ・世界座標 |
| Plane3 | PL | Reconstruction/Plane3Tests.cs | 格納値、符号付き距離、非正規化特性 |
| GroundPlaneEstimator | GPE | Reconstruction/GroundPlaneEstimatorTests.cs | 平面推定、退化、点数、null、非有限点の現行特性 |

詳細ケース、期待値、分類、実行対象件数は後続のCoreテスト仕様で確定する。ソースの各分岐（短絡評価を含む）を追跡する。テストデータは各テストで個別記述し、独自アサーション／汎用データ生成機構は追加しない。

## 9. 数値精度・許容誤差

| 量 | 判定 | TestTolerances定数 |
| --- | --- | --- |
| 整数、bool、格納値 | 完全一致 | なし |
| 参照 | 同一参照 | なし |
| 例外型、null | 例外型完全一致、null明示 | なし |
| 3D座標 | ユークリッド距離 ≤ 1e-5 m | PositionToleranceMetres |
| 符号付き距離 | 絶対誤差 ≤ 1e-5 m | DistanceToleranceMetres |
| 平面オフセット | 絶対誤差 ≤ 1e-5 m | PlaneOffsetToleranceMetres |
| 単位法線 | ベクトル差の大きさ ≤ 1e-5（無次元） | UnitNormalTolerance |

上記定数のみCommon/TestTolerances.csに集約する。NUnitのEqualTo、Within、LessThanOrEqualTo、SameAs、Is.Null、Throws.TypeOf等と.NET標準Vector3.Distance等を利用する。NaN・Infinityは明示判定する。期待値は可能な限り解析的真値から独立に設定し、被試験処理と同一の式での期待値生成は原則禁止する。現PoCの数m程度を対象とする初期値で実測未確認。失敗時に無承認で許容誤差を緩和しない。統合検証の1mmは変更しない。

## 10. カバレッジ・合格ゲート

Coverlet.MTP標準閾値のtotal、line,branch、100を採用する。対象はWalkEdgeLight.Validation.Coreのみ。テスト・支援コードを対象とせず、対象ソースの任意除外による100%達成は行わない。両Categoryを実行し、全期待テストが成功、失敗・スキップ0件、終了0であることを確認する。strictと実行対象に応じた最小期待件数を指定する。個別の期待IDと検出・実行結果も照合する。

Coberturaレポートを検証し、対象パッケージ、計測対象の正の行数・分岐数、lines-covered=lines-valid、branches-covered=branches-validを確認する。丸め表示のみで100%と判定しない。レポートが未生成・解釈不能・対象不一致なら未検証として扱う。標準閾値機能が正常に働かない場合は検証を保留し、独自閾値判定は無承認で導入しない。

ENV-06の終了コード0、2、8、14は当該Probeの観測結果である。14を閾値不足専用コードとみなさず、終了コード・テスト結果・カバレッジレポートを合わせて確認する。

## 11. CLIビルド・テスト

validation/p0-synthetic/からPowerShellまたは自動検証環境で実行する。下記は独立化の設定・テスト実装後のコマンド設計であり、現時点の本体に対して実行済みではない。

```powershell
dotnet --version
dotnet --info

# 初回・承認済み依存更新時のみロックを生成／更新する。
dotnet restore tests/Core.Tests/WalkEdgeLight.Validation.Core.Tests.csproj

# 通常の検証ではロックを維持する。
dotnet restore tests/Core.Tests/WalkEdgeLight.Validation.Core.Tests.csproj --locked-mode
dotnet build src/WalkEdgeLight.Validation.Core.csproj -c Debug --no-restore
dotnet build tests/Core.Tests/WalkEdgeLight.Validation.Core.Tests.csproj -c Debug --no-restore
```

以降は各コマンドの終了コードを確認し、異常時に後続へ進まない。テスト件数と証跡出力先は後続テスト仕様・実行手順で指定する。フィルターは両Categoryの和集合とし、承認された全ケースが対象となることを一覧で確認する。

```powershell
$testProject = 'tests/Core.Tests/WalkEdgeLight.Validation.Core.Tests.csproj'
$filter = 'TestCategory=Specification|TestCategory=Characterization'

dotnet test --project $testProject --configuration Debug --no-build --no-restore --list-tests --filter $filter --no-ansi --progress off --results-directory $discoveryDirectory

dotnet test --project $testProject --configuration Debug --no-build --no-restore --filter $filter --minimum-expected-tests $expectedCount --zero-tests-policy strict --output Detailed --no-ansi --progress off --results-directory $resultsDirectory --coverlet --coverlet-include '[WalkEdgeLight.Validation.Core]*' --coverlet-output-format cobertura --coverlet-threshold 100 --coverlet-threshold-type 'line,branch' --coverlet-threshold-stat total
```

$expectedCountは承認済み仕様に基づく正の期待件数、$discoveryDirectoryおよび$resultsDirectoryは当該実行専用の証跡ディレクトリ。将来の自動検証はPowerShell／GitHub Actionsを利用するが、今回の設計段階でCIを実装しない。

## 12. 生成物・証跡

SDK標準Artifacts Output Layoutによりvalidation/p0-synthetic/artifacts/へビルド出力を集約する。artifacts/、bin/、obj/、TestResults/をGit管理から除外し、設定、ソース、ロックを管理する。既存Unity関連ファイルを誤って除外しない。MTP・Coverletの出力、Git追跡状態との組合せは独立化時に検証する。

継続検証の証跡は D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/ 配下の工程・実行単位別ディレクトリに保全し、Windows Tempを利用しない。SDK情報、依存解決・ロックSHA256、ビルド・テストのコマンドと出力（標準出力・標準エラー）、終了コード、検出・実行対象ID、サマリー、Cobertura、各判定を保存する。カバレッジファイルは当該実行の結果ディレクトリ内から coverage.cobertura*.xml で特定し、過去のレポート混入を防ぐ。ファイル名を固定と仮定しない。

## 13. 既知課題・未検証事項

| 課題 | 現行コードで確認した事項 |
| --- | --- |
| CORE-ISSUE-01 | CameraIntrinsics：焦点距離・寸法等の妥当性検証なし |
| CORE-ISSUE-02 | DepthFrame：null配列の明示検証なし |
| CORE-ISSUE-03 | Pose3：Quaternion妥当性検証・正規化なし |
| CORE-ISSUE-04 | SensorFrame：引数の妥当性検証なし |
| CORE-ISSUE-05 | PointReconstructor：null frameおよび内部パラメーターの明示検証なし |
| CORE-ISSUE-06 | GroundPlaneEstimator：非有限点の明示検証なし |

不具合確定または修正承認ではない。今回の独立化で修正せず、Godot移行または正式仕様策定時に再評価する。

ENV-06は独立したProbeで14項目PASS。行・分岐両不足時の閾値あり／なし対照、分岐単独不足時の異常終了等を確認したが、詳細閾値メッセージおよび終了14の公式定義は未照合。分岐単独不足時固有の閾値なし対照および行単独不足の独立検証は未実施。本体Coreのビルド・依存ロック・カバレッジ、初期数値許容値、Artifacts Output LayoutとMTP/Coverletとの併用、Godotとのプロジェクト参照および中央管理・出力レイアウトの併用、CIは未検証。

## 14. Core独立化完了判定

次のすべてを証跡と照合して判定する。

- 本書の設計と別途承認したCoreテスト仕様が登録され、テスト番号と対応が明確。
- テストコードを先行作成し、その後の必要な設定／実装を承認済み範囲内で行った。
- 既存C#ソースが単一正本で、公開API・処理・例外動作の無承認変更がない。既存Unity資産が保持されている。
- SDK選択、中央管理による直接依存解決、locked-mode復元、ロック不変、独立CoreおよびテストのCLIビルドが正常。
- 両Categoryの全期待ケースが成功し、失敗・スキップ0件、終了0、行および分岐100%、対象レポートが確認できる。
- 生成物の配置・Git除外と証跡保全が確認済み。警告は個別評価され、未承認の変更がない。
- CORE-REQ-01～11の評価根拠、および後続Godot連携時に実証するCORE-REQ-05の残事項を区別して記録する。

未実施・判定不能はPASSとしない。Core独立化の判定後、次段階のP0-A／Godot連携は別途進める。

---

[WalkEdgeLight](../../README.md) > [Validation](../README.md) > [P0 Synthetic Validation](README.md) > [P0-F-62 移行計画](P0-F-62-migration-plan.md) > Core独立ライブラリ詳細設計
