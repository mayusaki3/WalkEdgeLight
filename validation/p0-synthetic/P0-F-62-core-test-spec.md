[WalkEdgeLight](../../README.md) > [Validation](../README.md) > [P0 Synthetic Validation](README.md) > [P0-F-62 移行計画](P0-F-62-migration-plan.md) > [Core独立ライブラリ詳細設計](P0-F-62-core-design.md) > Core単体テスト仕様

# P0-F-62 Core単体テスト仕様

## 1. 目的・前提

[Core独立ライブラリ詳細設計](P0-F-62-core-design.md) 7～11章に従い、現行公開7型の動作維持および行・分岐カバレッジ各100%の実証に必要な単体テストを定義する。対象は既存src/の6 C#ファイルのみ。Godot／UnityやRunnerの結合検証、製品としての入力仕様追加、既存アルゴリズム修正は対象外。

本書はMIG-30開始時に利用者承認済みのテスト仕様。期待値は現行ソースおよび解析的真値に基づく設計値であり、実行結果ではない。既存ソースに問題が見つかってもテスト期待値・許容値・本体を無承認で変更しない。

### 1.1 正本照合

developから取得した設計書 blob SHA: b6309687545080c385b3e9a100d69c512da57da0。各対象ソースは設計書7.8と一致した。

| ソース | blob SHA |
| --- | --- |
| [src/Sensors/CameraIntrinsics.cs](src/Sensors/CameraIntrinsics.cs) | dad0604e5362f4cc22cb646fbd60126b4f98849f |
| [src/Sensors/DepthFrame.cs](src/Sensors/DepthFrame.cs) | 99eb2cf27b5b190857d26a74fc324fdb89d02f7f |
| [src/Sensors/Pose3.cs](src/Sensors/Pose3.cs) | d3c14086431f5c121de2fcfe1ac51a1a39a1420c |
| [src/Sensors/SensorFrame.cs](src/Sensors/SensorFrame.cs) | f278b5c778b7ebc99782a6c0c9832ce31b44aaf6 |
| [src/Reconstruction/PointReconstructor.cs](src/Reconstruction/PointReconstructor.cs) | 5fe490e2f319e33e268672d2853bfb87de869594 |
| [src/Reconstruction/GroundPlaneEstimator.cs](src/Reconstruction/GroundPlaneEstimator.cs) | 26c4b5d8f532f9727fc17a198ec05f4ec6cbcdc1 |

## 2. 実行・判定規約

- S = NUnit Category Specification（正常、境界、規定異常、数値精度）、C = Characterization（未規定入力と現行挙動の維持）。Cの期待値は将来の正式仕様を保証しない。
- 各表の1行を1つの独立テストとする。メソッド名は番号のハイフンをアンダースコアへ置換し、検証内容欄の末尾を連結する（例: CORE_CI_TC_001_StoreIntrinsics）。番号の再利用、分類による改番は行わない。
- 格納値、整数、boolは完全一致、同一参照はSameAs、nullは明示判定、例外はThrows.TypeOf等で完全一致。ParamNameは表に記載した場合に確認する。非有限値はNaN・正負Infinityを明示判定する。
- 座標はPositionToleranceMetres=1e-5 mによるユークリッド距離、符号付き距離はDistanceToleranceMetres=1e-5 m、オフセットはPlaneOffsetToleranceMetres=1e-5 mの絶対誤差、単位法線はUnitNormalTolerance=1e-5のベクトル差を使用する。数値期待値は解析的な値をテスト内に記述し、試験対象処理で生成しない。
- 下記の入力略記は仕様書上の記述簡略化のみ。テストコードでは各ケースに個別に記述する。共通支援は既承認のTestTolerances.csの許容誤差定数のみとし、汎用フィクスチャ生成器・独自アサーションは追加しない。各ケースで新規の入力を作成し、他テストの実行順・状態に依存しない。
- nullは参照型の未規定入力を意図的に渡す記述である。Nullable設定の一律抑制は行わず、意図が明確な個別のnull-forgiving指定等で記述する。

## 3. 入力表記

CI=CameraIntrinsics、DF=DepthFrame、Pose=Pose3、SF=SensorFrame、PL=Plane3、Fit=GroundPlaneEstimator.FitLeastSquares、Cam=PointReconstructor.ReconstructCameraPoint、World=PointReconstructor.ReconstructWorldPoint。引数はCore設計書7章の順。点および姿勢の位置はVector3、配列内の深度はfloat、Quaternionは(X,Y,Z,W)。I=(0,0,0,1)、s=√0.5（float）。NaN、Infinityは対象型の浮動小数点の値を用いる。空配列は型に応じた長さ0の配列を意味する。

PRの入力Fは以下のSensorFrameを表す。各ケースで個別に生成し、置換は新規フレーム構築、配列の変更は当該ケース内でのみ行う。

- FrameId=1、TimestampSeconds=0、Intrinsics=CI(2,4,1.5,0.5,3,2)。
- CameraToWorld=Pose((0,0,0),I)。
- Depth=DF(3,2,[1,2,3,4,5,6],[true,true,true,true,true,true])。配列は行優先。
- F, Cam(u,v)／F, World(u,v)はそれぞれCam(F,u,v)／World(F,u,v)を示す。
- 正常カメラ点・世界点は戻り値がnullでないことを確認し、座標誤差で判定する。
- Fitの入力は列挙された座標順のIList<Vector3>。平面推定の期待値は単位法線とオフセットの許容誤差を適用する。点別距離は符号付き距離許容誤差を適用する。

## 4. テストケース

### 4.1 CameraIntrinsics（CI）

対象ファイル: `tests/Core.Tests/Sensors/CameraIntrinsicsTests.cs`

| テスト番号 | 分類 | 検証内容（メソッド名末尾） | 入力・操作 | 期待値 | 対応 |
| --- | --- | --- | --- | --- | --- |
| CORE-CI-TC-001 | S | StoreIntrinsics | CI(200,300,1.5,0.5,3,2) | Fx=200, Fy=300, Cx=1.5, Cy=0.5, Width=3, Height=2（全項目完全一致） | CI-01 |
| CORE-CI-TC-002 | C | StoreNonPositiveValues | CI(0,-1,-2,-3,0,-1) | 全項目が入力と完全一致、例外なし | CI-01 / ISSUE-01 |
| CORE-CI-TC-003 | C | StoreNonFiniteValues | CI(NaN,+Infinity,-Infinity,NaN,3,2) | FxとCyはNaN、Fyは正Infinity、Cxは負Infinity、寸法一致 | CI-01 / ISSUE-01 |
| CORE-CI-TC-004 | C | DefaultValue | default(CameraIntrinsics) | 全6プロパティ=0 | CI-01 / ISSUE-01 |

### 4.2 DepthFrame（DF）

対象ファイル: `tests/Core.Tests/Sensors/DepthFrameTests.cs`

| テスト番号 | 分類 | 検証内容（メソッド名末尾） | 入力・操作 | 期待値 | 対応 |
| --- | --- | --- | --- | --- | --- |
| CORE-DF-TC-001 | S | StoreArraysAndDimensions | DF(2,2,[1,2,3,4],[true,false,true,false]) | Width=2, Height=2、配列内容一致、DepthMetresとValidがそれぞれ入力と同一参照。入力配列の要素0をそれぞれ9とfalseに変更後、同じ値を取得 | DF-01,02,03 |
| CORE-DF-TC-002 | S | MinimumDimensions | DF(1,1,[1],[true]) | 寸法1×1、同一参照、値1とtrue | DF-01,02,03 |
| CORE-DF-TC-003 | S | ZeroWidth | DF(0,1,[],[]) | ArgumentOutOfRangeException、ParamName=width | DF-01 |
| CORE-DF-TC-004 | S | NegativeWidth | DF(-1,1,[],[]) | ArgumentOutOfRangeException、ParamName=width | DF-01 |
| CORE-DF-TC-005 | S | ZeroHeight | DF(1,0,[],[]) | ArgumentOutOfRangeException、ParamName=width | DF-01 |
| CORE-DF-TC-006 | S | NegativeHeight | DF(1,-1,[],[]) | ArgumentOutOfRangeException、ParamName=width | DF-01 |
| CORE-DF-TC-007 | S | CountOverflow | DF(int.MaxValue,2,[],[]) | OverflowException（配列サイズ確保不要） | DF-02 |
| CORE-DF-TC-008 | S | DepthLengthMismatch | DF(2,2,[1,2,3],[true,true,true,true]) | ArgumentException（型完全一致） | DF-03 |
| CORE-DF-TC-009 | S | ValidityLengthMismatch | DF(2,2,[1,2,3,4],[true,true,true]) | ArgumentException（型完全一致） | DF-03 |
| CORE-DF-TC-010 | C | NullDepthArray | DF(1,1,null,[true]) | NullReferenceException | DF-03 / ISSUE-02 |
| CORE-DF-TC-011 | C | NullValidityArray | DF(1,1,[1],null) | NullReferenceException | DF-03 / ISSUE-02 |
| CORE-DF-TC-012 | C | DepthMismatchShortCircuitsNullValidity | DF(1,1,[],null) | ArgumentException。valid.Lengthは評価に到達しない | DF-03 / ISSUE-02 |
| CORE-DF-TC-013 | C | InvalidWidthPrecedesNullArrays | DF(0,1,null,null) | ArgumentOutOfRangeException、ParamName=width | DF-01 / ISSUE-02 |

### 4.3 Pose3（P3）

対象ファイル: `tests/Core.Tests/Sensors/Pose3Tests.cs`

| テスト番号 | 分類 | 検証内容（メソッド名末尾） | 入力・操作 | 期待値 | 対応 |
| --- | --- | --- | --- | --- | --- |
| CORE-P3-TC-001 | S | StorePose | Pose((1,2,3),(0,0,s,s)) | PositionとRotationの全成分が入力と完全一致 | P3-01 |
| CORE-P3-TC-002 | S | IdentityTransform | Pose((0,0,0),I).TransformPoint((1,-2,3)) | (1,-2,3) m、座標誤差内 | P3-02 |
| CORE-P3-TC-003 | S | Translation | Pose((1,-2,3),I).TransformPoint((2,3,-1)) | (3,1,2) m、座標誤差内 | P3-02 |
| CORE-P3-TC-004 | S | RotationAndTranslation | Pose((1,2,3),(0,0,s,s)).TransformPoint((1,0,0)) | (1,3,3) m、座標誤差内（Z軸正90度回転後に並進） | P3-02 |
| CORE-P3-TC-005 | C | StoreNonUnitRotation | Pose((1,2,3),(0,0,1,1)) | Position、Rotationの全成分が完全一致。正規化されない | P3-01 / ISSUE-03 |
| CORE-P3-TC-006 | C | DefaultPose | default(Pose3) | Position=(0,0,0)、Rotation=(0,0,0,0)（完全一致） | P3-01 / ISSUE-03 |

### 4.4 SensorFrame（SF）

対象ファイル: `tests/Core.Tests/Sensors/SensorFrameTests.cs`

| テスト番号 | 分類 | 検証内容（メソッド名末尾） | 入力・操作 | 期待値 | 対応 |
| --- | --- | --- | --- | --- | --- |
| CORE-SF-TC-001 | S | StoreFrame | SF(4294967297L,12.25,CI(2,4,1.5,0.5,3,2),Pose((1,2,3),I),DF(3,2,[1,2,3,4,5,6],[true,true,true,true,true,true])) | FrameId=4294967297L、TimestampSeconds=12.25、Intrinsics全6項目、CameraToWorld全成分一致、Depthは同一参照 | SF-01 |
| CORE-SF-TC-002 | C | StoreUnvalidatedValues | SF(-1,NaN,CI(0,0,0,0,0,0),default(Pose3),null) | FrameId=-1、TimestampSecondsはNaN、Intrinsics全項目0、Poseの全成分0、Depth=null | SF-01 / ISSUE-04 |
| CORE-SF-TC-003 | C | StoreMismatchedDepth | SF(1,0,CI(2,4,1.5,0.5,3,2),Pose((0,0,0),I),DF(1,1,[1],[true])) | 各項目完全一致、Depth同一参照、例外なし（不整合は保持） | SF-01 / ISSUE-04 |

### 4.5 PointReconstructor（PR）

対象ファイル: `tests/Core.Tests/Reconstruction/PointReconstructorTests.cs`

| テスト番号 | 分類 | 検証内容（メソッド名末尾） | 入力・操作 | 期待値 | 対応 |
| --- | --- | --- | --- | --- | --- |
| CORE-PR-TC-001 | S | CameraPrincipalPoint | F, Cam(1,0) | (0,0,2) m | PR-01～05 |
| CORE-PR-TC-002 | S | CameraTopLeft | F, Cam(0,0) | (-0.5,0,1) m | PR-01～05 |
| CORE-PR-TC-003 | S | CameraBottomRight | F, Cam(2,1) | (3,-1.5,6) m | PR-01～05 |
| CORE-PR-TC-004 | S | NegativeU | F, Cam(-1,0) | ArgumentOutOfRangeException | PR-01 |
| CORE-PR-TC-005 | S | UAtWidth | F, Cam(3,0) | ArgumentOutOfRangeException | PR-01 |
| CORE-PR-TC-006 | S | NegativeV | F, Cam(0,-1) | ArgumentOutOfRangeException | PR-01 |
| CORE-PR-TC-007 | S | VAtHeight | F, Cam(0,2) | ArgumentOutOfRangeException | PR-01 |
| CORE-PR-TC-008 | S | DepthWidthMismatch | FのDepthをDF(2,2,[1,2,3,4],[true,true,true,true])に置換、Cam(0,0) | InvalidOperationException | PR-02 |
| CORE-PR-TC-009 | S | DepthHeightMismatch | FのDepthをDF(3,1,[1,2,3],[true,true,true])に置換、Cam(0,0) | InvalidOperationException | PR-02 |
| CORE-PR-TC-010 | S | InvalidFlag | FのValid[0]をfalseに変更、Cam(0,0) | null | PR-03 |
| CORE-PR-TC-011 | S | NaNDepth | FのDepthMetres[0]をNaNに変更、Cam(0,0) | null | PR-04 |
| CORE-PR-TC-012 | S | PositiveInfinityDepth | FのDepthMetres[0]を+Infinityに変更、Cam(0,0) | null | PR-04 |
| CORE-PR-TC-013 | S | NegativeInfinityDepth | FのDepthMetres[0]を-Infinityに変更、Cam(0,0) | null | PR-04 |
| CORE-PR-TC-014 | S | ZeroDepth | FのDepthMetres[0]を0に変更、Cam(0,0) | null | PR-04 |
| CORE-PR-TC-015 | S | NegativeDepth | FのDepthMetres[0]を-1に変更、Cam(0,0) | null | PR-04 |
| CORE-PR-TC-016 | S | WorldTransform | FのPoseをPose((1,2,3),(0,0,s,s))に置換、World(0,0) | (1,1.5,4) m（回転と並進の独立真値） | PR-01～06 |
| CORE-PR-TC-017 | S | WorldInvalidPoint | FのValid[0]をfalseに変更、World(0,0) | null | PR-03,06 |
| CORE-PR-TC-018 | C | NullFrame | Cam(null,0,0) | NullReferenceException | PR-01 / ISSUE-05 |
| CORE-PR-TC-019 | C | NullDepth | FのDepthをnullに置換、Cam(0,0) | NullReferenceException | PR-02 / ISSUE-05 |
| CORE-PR-TC-020 | C | ZeroFocalLengths | FのIntrinsicsをCI(0,0,1.5,0.5,3,2)に置換、Cam(0,0) | 戻り値あり、X=-Infinity、Y=NaN、Z=1（非有限成分を明示判定） | PR-05 / ISSUE-05 |
| CORE-PR-TC-021 | S | WorldPropagatesRangeException | F, World(3,0) | ArgumentOutOfRangeException | PR-01,06 |
| CORE-PR-TC-022 | C | NegativeIntrinsicWidth | FのIntrinsicsをCI(2,4,1.5,0.5,-1,2)に置換、Cam(0,0) | InvalidOperationException（unsigned比較後の寸法不整合） | PR-01,02 / ISSUE-05 |

### 4.6 Plane3（PL）

対象ファイル: `tests/Core.Tests/Reconstruction/Plane3Tests.cs`

| テスト番号 | 分類 | 検証内容（メソッド名末尾） | 入力・操作 | 期待値 | 対応 |
| --- | --- | --- | --- | --- | --- |
| CORE-PL-TC-001 | S | StorePlane | PL((0,1,0),-1) | Normal=(0,1,0)、Offset=-1を完全一致 | PL-01 |
| CORE-PL-TC-002 | S | PositiveDistance | PL((0,1,0),-1).SignedDistance((2,3,-1)) | +2 m、距離誤差内 | PL-02 |
| CORE-PL-TC-003 | S | OnPlane | PL((0,1,0),-1).SignedDistance((2,1,-1)) | 0 m、距離誤差内 | PL-02 |
| CORE-PL-TC-004 | S | NegativeDistance | PL((0,1,0),-1).SignedDistance((2,-1,-1)) | -2 m、距離誤差内 | PL-02 |
| CORE-PL-TC-005 | C | NonUnitNormal | PL((0,2,0),-2)、SignedDistance((1,3,0)) | Normal=(0,2,0)、Offset=-2を完全一致、戻り値4を完全一致（幾何学的距離2ではない） | PL-01,02 |
| CORE-PL-TC-006 | C | DefaultPlane | default(Plane3)、SignedDistance((1,2,3)) | Normal=(0,0,0)、Offset=0、戻り値0（完全一致） | PL-01,02 |

### 4.7 GroundPlaneEstimator（GPE）

対象ファイル: `tests/Core.Tests/Reconstruction/GroundPlaneEstimatorTests.cs`

| テスト番号 | 分類 | 検証内容（メソッド名末尾） | 入力・操作 | 期待値 | 対応 |
| --- | --- | --- | --- | --- | --- |
| CORE-GPE-TC-001 | S | NullPoints | Fit(null) | ArgumentNullException、ParamName=points | GPE-01 |
| CORE-GPE-TC-002 | S | EmptyPoints | Fit([]) | ArgumentException、ParamName=points | GPE-02 |
| CORE-GPE-TC-003 | S | TwoPoints | Fit([(0,1,0),(1,1,0)]) | ArgumentException、ParamName=points | GPE-02 |
| CORE-GPE-TC-004 | S | MinimumHorizontalPlane | Fit([(0,1,0),(1,1,0),(0,1,1)]) | Normal=(0,1,0)、Offset=-1、各点のSignedDistance=0（許容誤差内） | GPE-01～05 |
| CORE-GPE-TC-005 | S | TiltedPlane | Fit([(0,1,0),(1,2,0),(1,4,1),(2,5,1)]) | Normal=(-1,1,-2)/√6、Offset=-1/√6、各点のSignedDistance=0（許容誤差内） | GPE-03～05 |
| CORE-GPE-TC-006 | S | LeastSquaresNonPlanar | Fit([(-1,-1.5,-1),(-1,1.5,1),(1,-0.5,-1),(1,4.5,1)]) | Normal=(-1,1,-2)/√6、Offset=-1/√6。各点のSignedDistanceは入力順に +0.5/√6, -0.5/√6, -0.5/√6, +0.5/√6（許容誤差内） | GPE-03～05 |
| CORE-GPE-TC-007 | S | CollinearSamples | Fit([(0,1,0),(1,1,1),(2,1,2)]) | InvalidOperationException | GPE-03,04 |
| CORE-GPE-TC-008 | S | CoincidentSamples | Fit([(1,2,3),(1,2,3),(1,2,3)]) | InvalidOperationException | GPE-03,04 |
| CORE-GPE-TC-009 | S | NearDegenerateSamples | Fit([(0,1,0),(0.0001,1,0),(0,1,0.0001)]) | InvalidOperationException（detは約3.33e-17で現行閾値未満） | GPE-03,04 |
| CORE-GPE-TC-010 | C | NonFiniteNaN | Fit([(NaN,1,0),(1,1,0),(0,1,1)]) | 戻り値のNormal全成分およびOffsetがNaN（明示判定） | GPE-04,05 / ISSUE-06 |
| CORE-GPE-TC-011 | C | NonFiniteInfinity | Fit([(0,+Infinity,0),(1,1,0),(0,1,1)]) | 戻り値のNormal全成分およびOffsetがNaN（明示判定） | GPE-04,05 / ISSUE-06 |

非共面点の最小二乗ケース（GPE-006）の解析的根拠: x,zがそれぞれ±1の四隅に、y=1+x+2zの平面に対し交互符号の0.5の高さ残差を付加している。残差の総和およびx・zとの積和が0であるため、期待平面はy=1+x+2zのまま。正Y向き単位法線は(-1,1,-2)/√6となる。GPE-005も同じ平面上にあるがxzの相関を含む点配置とする。これらは対象アルゴリズムの再計算ではなく、幾何学上の真値である。

## 5. ソース行・分岐対応

対応IDはテスト番号とは別の本書限定の追跡識別子。短絡評価では前段falseの場合のみ後段を評価する。以下はソースレベルでの設計上の網羅であり、IL計測点数や分岐数を推測で確定しない。

| 対応ID | 対象処理・条件 | 評価状態と代表テスト（CORE-接頭辞、-TC-省略） |
| --- | --- | --- |
| CI-01 | コンストラクターと全get | CI-001（全プロパティ）、CI-002～004（特性） |
| DF-01 | width<=0 OR height<=0 | 幅true DF-003/004、幅false・高さtrue DF-005/006、両false DF-001/002 |
| DF-02 | checked(width*height) | 正常 DF-001/002、overflow DF-007 |
| DF-03 | depthMetres.Length!=count OR valid.Length!=count、格納とget | 前段true DF-008、前段false・後段true DF-009、両false DF-001/002、nullと評価順 DF-010～013 |
| P3-01 | コンストラクターと全get | P3-001、005/006（特性） |
| P3-02 | TransformPoint | P3-002～004 |
| SF-01 | コンストラクターと全get | SF-001～003 |
| PR-01 | (uint)u>=(uint)Width OR (uint)v>=(uint)Height | 前段true PR-004/005、前段false・後段true PR-006/007、両false PR-001～003、現行特性 PR-018/022 |
| PR-02 | Depth.Width!=Width OR Depth.Height!=Height | 前段true PR-008、前段false・後段true PR-009、両false PR-001～003、PR-019/022（特性） |
| PR-03 | !Valid[index] | true PR-010/017、false PR-001～003 |
| PR-04 | IsNaN(z) OR IsInfinity(z) OR z<=0 | NaN true PR-011、NaN false・Infinity true PR-012/013、両false・z<=0 true PR-014/015、全false PR-001～003 |
| PR-05 | 有効深度から座標生成、float変換 | PR-001～003、020（特性） |
| PR-06 | p.HasValue ? TransformPoint : null | true PR-016、false PR-017、例外伝播 PR-021 |
| PL-01 | コンストラクターと全get | PL-001、005/006（特性） |
| PL-02 | SignedDistance | PL-002～006 |
| GPE-01 | points==null | true GPE-001、false GPE-002～011 |
| GPE-02 | Count<3 | true GPE-002/003、false GPE-004～011 |
| GPE-03 | 重心と積和の2つのfor、中心化 | 各ループの継続true、終了false GPE-004～011 |
| GPE-04 | Math.Abs(det)<1e-12 | true GPE-007～009、false GPE-004～006、非有限特性 GPE-010/011 |
| GPE-05 | a,b、単位法線、オフセット生成とreturn | GPE-004～006、010/011（特性） |

ISSUE-01～06は設計書13章のCORE-ISSUE-01～06に対応する。テスト対象とした現行特性の代表例であり、未規定のすべての入力の保証ではない。単純な代入・getter・算術演算に明示分岐がなくても行カバレッジ対象となる実行処理を通過する。実際のCoverletレポートで未通過があれば、レポートとソースを照合して不足ケースまたは計測要因を特定し、必要な仕様変更を承認してから補強する。

## 6. 期待テスト件数・実行条件

| 対象型 | 識別子 | Specification | Characterization | 合計 | ファイル（tests/Core.Tests/相対） |
| --- | --- | ---: | ---: | ---: | --- |
| CameraIntrinsics | CI | 1 | 3 | 4 | Sensors/CameraIntrinsicsTests.cs |
| DepthFrame | DF | 9 | 4 | 13 | Sensors/DepthFrameTests.cs |
| Pose3 | P3 | 4 | 2 | 6 | Sensors/Pose3Tests.cs |
| SensorFrame | SF | 1 | 2 | 3 | Sensors/SensorFrameTests.cs |
| PointReconstructor | PR | 18 | 4 | 22 | Reconstruction/PointReconstructorTests.cs |
| Plane3 | PL | 4 | 2 | 6 | Reconstruction/Plane3Tests.cs |
| GroundPlaneEstimator | GPE | 9 | 2 | 11 | Reconstruction/GroundPlaneEstimatorTests.cs |
| 合計 | — | 46 | 19 | 65 | — |

全65件のIDどおりの検出および実行を要求する。通常実行は両Categoryの和集合、最低期待件数=65、strictを使用し、合計65、成功65、失敗0、スキップ0、終了0とする。最低期待件数のみでは余分なテストを検出できないため、件数と個別IDの一致も確認する。テストの重複番号・未分類・想定外ケースは合格としない。

実行は設計書11章のDebug、locked-mode復元、ビルド、一覧・カバレッジ付き実行の順序に従う。結果ディレクトリは実行単位で分離する。カバレッジ対象はWalkEdgeLight.Validation.Coreのみ、Coverlet閾値 line,branch=100、stat=total。coverage.cobertura*.xmlの対象パッケージ、対象ソース、正の計測対象行・分岐数と総数／通過数の一致を確認する。テスト・支援コードは対象外とし、対象Coreコードを除外して閾値を達成させない。

## 7. 判定・証跡・後続工程

本書の承認後にテストコード（7テストファイルと許容誤差定数ファイル）を先行作成する。次に設計どおりの設定・プロジェクト定義を作成し、Coreソースを維持してビルドと実行を行う。既存公開API・ソース変更が必要と判断した場合は別途承認を求める。

証跡は設計書12章に従い D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/ 配下に保存する。各ケース結果、全件サマリー、SDK・パッケージ・ロック、ビルド情報、コマンド、終了コード、Cobertura、未通過行・分岐の調査結果を保全する。設定と実行結果がすべて設計書14章の基準を満たすことを確認する。MIG-30でテストコード7ファイルおよび許容誤差定数1ファイルを作成・登録し、65件のテスト番号・メソッド名・Categoryと登録後のファイル内容を照合した。コード登録完了コミット: 91bcafb642b00254eb0365051d4f107c7c30cb80。既存Coreソース6ファイルおよびビルド設定は未変更。コンパイル、テスト検出・実行、数値許容誤差の実測、カバレッジ実測は未実施であり、未確認事項はPASSとしない。

---

[WalkEdgeLight](../../README.md) > [Validation](../README.md) > [P0 Synthetic Validation](README.md) > [P0-F-62 移行計画](P0-F-62-migration-plan.md) > [Core独立ライブラリ詳細設計](P0-F-62-core-design.md) > Core単体テスト仕様
