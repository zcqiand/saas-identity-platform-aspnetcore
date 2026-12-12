# SaaS マルチテナント・マルチアプリケーション ID プラットフォーム · ASP.NET Core バックエンド

[English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | 日本語

SaaS マルチテナント・マルチアプリケーション ID プラットフォームの C# バックエンド —— NSwag codegen による abstract Controller + 手書き partial 実装（saas-identity マルチスタックファミリーの一員）。

本リポジトリは『（書籍情報未定）』のケース（未定）の実行可能な伴走プロジェクトであり、書籍コードブロックの **source of truth** です。

## クイックスタート

```bash
dotnet restore
dotnet test                        # 全量テスト（xUnit、直列）
bash scripts/gen-shared.sh         # shared リポジトリ変更後の NSwag 成果物再生成
dotnet run --project src           # サービスをローカル起動
```

## 機能

- NSwag が shared の OpenAPI を読み込み、abstract ベース Controller 11 個 + DTO record 33 個を生成
- 手書き partial クラス `src/Controllers/Implementation/` がビジネスロジックを担う。ランタイムストアは InMemoryStore（再起動で消失）
- JwtBearer + tenant_id claim 検証（TenantGuard。tenant スコープの各エンドポイントの先頭行で呼び出し）

## 技術スタック

| 技術 | バージョン |
| :--- | :--- |
| .NET | 8.0 (net8.0) |
| JwtBearer | 8.0.0 |
| EF Core | 8.0.0 |
| Swashbuckle.AspNetCore | 6.6.2 |
| Npgsql.EntityFrameworkCore.PostgreSQL | 8.0.0 |
| xUnit | 2.9.0 |
| Moq | 4.20.70 |

> 依存パッケージのバージョンは `version-lock.json` の `version_lock` と一致させており、lock 外のライブラリは導入しません。

## 関連書籍と章マッピング

| 章 | トピック | 対応ソースファイル |
| :--- | :--- | :--- |
| （未定） | | |

### 書籍1『ASP.NET Core 基礎から実プロジェクトまで』

- 書籍での位置づけ：xr-know-016。第26・27・28・29・30・31章の本文コードブロックが本リポジトリの `source=` アンカーに紐付く
- 対応バージョン：`v0.3.33-20260928`（registry 凍結タグ。コードはこれを正とする）

| 章 | 章題 | 対応ソースファイル |
| :--- | :--- | :--- |
| 26 | Identity ユーザー体系 | `src/Controllers/Implementation/AdminTenantsController.cs` + `src/Controllers/Implementation/TenantMembersController.cs` + `src/Controllers/Implementation/TenantRolesController.cs` + `src/Controllers/Implementation/TenantRoleMenusController.cs` + `src/Controllers/Implementation/MeController.cs` + `src/Controllers/Implementation/TenantApplicationsController.cs` |
| 27 | JWT と API 認証 | `src/Controllers/Implementation/AuthApi.cs` |
| 28 | OAuth/OIDC と外部ログイン | `src/Controllers/Implementation/AdminClientsController.cs` + `src/Controllers/Implementation/ClientsController.cs` + `src/Controllers/Implementation/OAuthController.cs` |
| 29 | データ保護とセキュリティ強化 | `src/Security/FailedLoginStore.cs` + `src/Security/TenantGuard.cs` |
| 30 | 単体テスト：xUnit と Moq | `src/Security/FailedLoginStore.cs` |
| 31 | 結合テストと Testcontainers | `tests/ErrorSemanticsTests.cs` + `tests/ModelStateValidationTests.cs` |
## クイックリンク

- [CLAUDE.md](CLAUDE.md) — 開発規約とコーディング規範
- [系统架构.md](docs/ARCHITECTURE.md) — 構成 / 境界 / データフロー / 意思決定
- [功能规格.md](docs/functions/function-tree.md) — 機能名・説明・受け入れ基準
- [今後の開発計画](PLAN.md) — TODO とイテレーション方針
- [更新履歴](CHANGELOG.md) — バージョン変更履歴
