[WalkEdgeLight](../../README.md) > [Validation](../README.md) > [P0 Synthetic Validation](README.md) > [P0-F-62 移行計画](P0-F-62-migration-plan.md) > ENV-06 テスト仕様

# P0-F-62-ENV-06 テスト仕様

## 1. 目的・範囲

[移行計画](P0-F-62-migration-plan.md) 3.8、3.11、3.15～3.22に基づき、Core独立ライブラリ化に先立って.NETテスト基盤を検証する。既存Core、Unity、Godotのコードは変更しない。本仕様はPoC用であり製品の正式テスト仕様ではない。

## 2. 環境

Windows x64、net10.0、C# 14。SDK最低10.0.401、latestFeature、allowPrerelease=false。global.jsonでMTPを選択する。候補はNUnit 5.0.0、NUnit3TestAdapter 6.4.0、Microsoft.Testing.Platform 2.5.3、coverlet.MTP 10.1.1。PRE-01、PRE-02は移行計画記載のとおりPASS（静的確認）。採用は実行検証後。

## 3. 構成

リポジトリ外 D:/WORKPLACE/M1SH/DEV/DotNet/WalkEdgeLightTestProbe に配置する。

```text
global.json
Directory.Packages.props
src/Probe.Core/Probe.Core.csproj
src/Probe.Core/BranchProbe.cs
tests/Probe.Core.Tests/Probe.Core.Tests.csproj
tests/Probe.Core.Tests/BranchProbeTests.cs
tests/Probe.Core.Tests/packages.lock.json
```

中央パッケージ管理とロックファイルを使用する。テストからライブラリをProjectReferenceする。生成された他のロックファイルも保存する。既存ディレクトリを無断で上書きしない。

## 4. 検証用ライブラリ

EvaluateBranch(int) は別行のif分岐、EvaluateConditional(int) は同一行の条件演算子を用いる。双方とも正数なら1、それ以外は0を返す。Debugビルドで実際の計測対象行・分岐を確認する。

## 5. 単体テスト

| 番号 | メソッド | 入力 | 期待値 | カテゴリー |
| --- | --- | --- | --- | --- |
| PROBE-TC-001 | EvaluateBranch | 1 | 1 | Normal |
| PROBE-TC-002 | EvaluateBranch | 0 | 0 | Normal |
| PROBE-TC-003 | EvaluateConditional | 1 | 1 | Normal |
| PROBE-TC-004 | EvaluateConditional | 0 | 0 | Normal |
| PROBE-TC-005 | EvaluateBranch | 1 | 0 | IntentionalFailure |

005は意図的失敗。正常系に含めない。テスト番号で選択可能にする。

## 6. 基盤検証

| 番号 | 操作 | 合格基準 |
| --- | --- | --- |
| ENV-06-01 | dotnet --version、--info | 10.0.401以上の10.0系安定版、x64 |
| ENV-06-02 | 初回復元 | 終了0、依存競合なし |
| ENV-06-03 | 解決済み直接依存確認 | 中央管理の4候補と一致 |
| ENV-06-04 | ロック生成確認 | ロックファイルが存在し解決済み依存を記録 |
| ENV-06-05 | locked-mode復元 | 終了0、ロックSHA256不変 |
| ENV-06-06 | Normalの一覧取得 | 001～004の4件のみ |
| ENV-06-07 | Normal実行 | 4件PASS、終了0 |
| ENV-06-08 | 005のみ実行 | 1件のアサーション失敗、終了非0 |
| ENV-06-09 | 001～004を計測 | 行100%、終了0 |
| ENV-06-10 | 同上 | 分岐100%、終了0 |
| ENV-06-11 | 001、003、004を計測 | 3件PASS、行・分岐100%未満、閾値未達で終了非0 |
| ENV-06-12 | 001、002、003を計測 | 3件PASS、行100%、分岐100%未満、閾値未達で終了非0 |
| ENV-06-13 | 一致しないフィルターで実行、最低期待件数1 | 0件、未検出を理由に終了非0 |
| ENV-06-14 | コピー内の直接依存バージョンをロックと不一致に変更しlocked-mode復元 | ロック不整合を理由に終了非0、原本不変 |

## 7. カバレッジ判定

対象はProbe.Coreのみ。行・分岐とも計測対象数が正であり、covered=totalを100%とする。丸め表示のみで判定しない。Coverlet.MTP標準閾値機能を優先する。復元後にヘルプで実際のオプションを確認する。標準機能で要件を満たせなければ保留し、PowerShell判定を別途承認する。各実行のレポートを分離し、過去結果の混入を防ぐ。異常系は期待した理由による失敗のみPASSとし、ビルド失敗等を代用しない。

## 8. 証跡

D:/WORKPLACE/M1SH/DEV/Backups/WalkEdgeLight/P0-F-62-ENV-06/ に実行単位で保存する。Windows Tempを証跡保存先としない。SDK情報、復元結果、ロックとSHA256、実行コマンド、標準出力・標準エラー、終了コード、テスト件数、カバレッジレポート、各判定を保存する。依存不整合用コピーも原本と分離する。

## 9. 採用判定

ENV-06-01～14すべてPASSを条件とする。未実施・判定不能はPASSとしない。実際の依存解決と標準閾値機能は未検証。検証合格後にバージョンと設定を確定し、本体に必要な設定のみ反映する。検証専用コードは本体に持ち込まない。

---

[WalkEdgeLight](../../README.md) > [Validation](../README.md) > [P0 Synthetic Validation](README.md) > [P0-F-62 移行計画](P0-F-62-migration-plan.md) > ENV-06 テスト仕様
