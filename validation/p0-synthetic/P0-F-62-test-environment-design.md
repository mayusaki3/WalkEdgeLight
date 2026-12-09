[WalkEdgeLight](../../README.md) > [Validation](../README.md) > [P0 Synthetic Validation](README.md) > P0-F-62 テスト環境・差分展開設計

# P0-F-62 テスト環境・差分展開設計

## 1. 対象
[P0-F-62 投影条件固定設計](P0-F-62-design.md) の検証環境を整備する。境界検出処理は変更しない。本書は設計であり、実装済みを意味しない。

## 2. 基準環境
- Windows 11、Unity 6000.3.25f1
- com.unity.test-framework 1.6.0
- com.unity.ext.nunit 2.0.5
- com.unity.testtools.codecoverage 1.3.0

ローカルのパッケージ解決結果を確認済み。Test RunnerとCoverageの実動作は未確認。
単体・結合テストはEditMode、表示環境と回帰検証は既存Probeを使用する。

## 3. アセンブリと配置
展開先 Assets/WalkEdgeLight/Probe/ の既存パスを維持する。

| 配置 | アセンブリ | 責務 |
| --- | --- | --- |
| Runtime/ | WalkEdgeLight.Validation.Probe | Core・Simulation |
| Editor/ | WalkEdgeLight.Validation.Probe.Editor | ProbeSetup・メニュー |
| Tests/EditMode/ | WalkEdgeLight.Validation.Probe.Tests | NUnitテスト |

EditorとTestsはRuntimeを参照する。テストとEditorコードはEditor限定とする。テスト正本の配置案は tests/ とする。既存のシーン参照およびアセンブリ変更の影響を移行テストで確認する。

## 4. ビルド・展開
BuildProbeAssets.ps1 の一時ビルド再生成方式は維持する。Unityへの展開のみ差分同期とする。展開元の妥当性とファイル名重複を変更前に検証する。
- 新規ファイルをコピーする。
- SHA-256が異なる管理対象ファイルを上書きする。既存.metaは保持する。
- 同一内容は変更しない。
- 前回管理対象で今回存在しないファイルは対応する.metaとともに削除する。
- 管理対象外ファイルを変更・削除しない。
- 初回移行では正本に存在しない既存ファイルを削除しない。

初回移行時、正本と同一相対パスの既存ファイルは管理対象として引き継ぐ。内容が異なる場合は上書きし、既存.metaは保持する。初回専用の衝突確認は行わない。正本にない既存ファイルは削除しない。現行ローカルProbeには指示外の変更がないことを利用者に確認済み。

## 5. 管理マニフェスト
配置案: ProjectSettings/WalkEdgeLight/ProbeDeployment.json。
JSONのschemaVersionは1、filesはProbeルートからの相対パス配列とする。ハッシュは記録しない。正常終了時のみ更新する。
存在しない場合は初回扱いとする。破損、未対応バージョン、管理範囲外パス、重複は展開前に拒否する。

## 6. 異常時
操作失敗または展開結果不一致の場合は中止し、エラーを通知する。前回正常終了時のマニフェストを維持する。ロールバックは実装せず、原因解消後に再実行する。失敗時に追加され、その後正本から削除された未登録ファイルは管理対象外として残る。失敗中は検証を開始しない。

## 7. 検証
[P0-F-62 テスト仕様書](P0-F-62-test-spec.md) を参照する。単体テストのカバレッジ100%を必須とする。実行結果は未取得。

### 7.1 PowerShellテスト基盤

差分展開処理のテストにはPesterを使用する。単体テスト対象コードはPester Code Coverageで計測し、100%を要求する。導入済みバージョンと実動作は未確認。

## 8. 参照
- [現行展開スクリプト](probe/BuildProbeAssets.ps1)
- [Unity Code Coverage 1.3](https://docs.unity3d.com/Packages/com.unity.testtools.codecoverage@1.3/manual/index.html)

---

[WalkEdgeLight](../../README.md) > [Validation](../README.md) > [P0 Synthetic Validation](README.md) > P0-F-62 テスト環境・差分展開設計
