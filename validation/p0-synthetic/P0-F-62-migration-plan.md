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

## 4. 判定原則

エンジン間では共通の幾何学的真値と許容誤差を基準とし、Fingerprint完全一致は要求しない。同一エンジン・同一条件での再現性は完全一致を要求する。既存の境界検出合格基準を緩和しない。深度・3D点群座標の数値計算許容誤差は1mmを維持する。

Godotでの実現性・移行工数は未検証。境界検出アルゴリズムは変更しない。

---

[WalkEdgeLight](../../README.md) > [Validation](../README.md) > [P0 Synthetic Validation](README.md) > P0-F-62 移行計画
