# FoolSettingsSync

Slay the Spire 2 用の非公式パッチ MOD です。ClaudeFool の作者とは無関係です。

Claude Fool のエフェクト段階とキルムービーの設定を、ロビーの全員で共有します。

## 対象

| 対象 MOD | 動作を確認した版 |
|---|---|
| ClaudeFool | 1.0.0 |

対象 MOD の版が上がると、フックの署名が変わって効かなくなることがあります。`compat.json` に確認済みの版とフックの署名を記録しています。

## 導入

1. [Releases](https://github.com/STS2-Modding/FoolSettingsSync/releases) から ZIP を取得します。
2. ZIP の中の `FoolSettingsSync` フォルダーを、ゲームの `mods` フォルダーへ置きます。
3. 対象 MOD(ClaudeFool)を有効にしたまま、ゲームを起動します。

## テスト

**単体テスト**(このリポジトリだけで実行できます)

前提: .NET 9 SDK、対象の MOD とゲームが導入済みであること。ゲームのフォルダーは環境変数 `STS2_PATH` で指します。

```
pwsh tools/test.ps1
```

シミュレーションしたプレイヤーによる同期の検証と、導入済みのゲームおよび対象 MOD に対するフックの存在確認を行います。何も導入・変更しません。

**結合テスト**(実ゲーム 2〜4 人の隔離実行)は、このリポジトリには含みません。実ゲームを複数起動できる専用のテスト環境が必要です。

## 既知の制約

- 対象 MOD の確認済み版以外では動作を保証しません。
- Steam Workshop では配布していません。

## ビルド

.NET 9 SDK とゲームの導入先が必要です。環境変数 `STS2_PATH`(または `-p:Sts2Path=...`)でゲームのフォルダーを指します。

```
pwsh tools/package.ps1
```

`dist/FoolSettingsSync-<版>.zip` ができます。

## ライセンス

MIT License(`LICENSE`)。Copyright (c) 2026 LoserCorgi。ClaudeFool のコードは含みません。
