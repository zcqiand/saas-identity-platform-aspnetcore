# SaaS 多租戶多應用身份平臺 · ASP.NET Core 後端

[English](README.md) | [简体中文](README.zh-CN.md) | 繁體中文 | [日本語](README.ja.md)

SaaS 多租戶多應用身份平臺的 C# 後端 —— NSwag codegen abstract Controllers + 手寫 partial 實現（屬於 saas-identity 多棧家族）。

本倉為《（書稿資訊待補）》案例（待補）的可執行配套工程，是書稿程式碼塊的 **source of truth**。

## 快速開始

```bash
dotnet restore
dotnet test                        # 全量测试（xUnit，串行）
bash scripts/gen-shared.sh         # 改了 shared 仓后同步 NSwag 产物
dotnet run --project src           # 本地起服务
```

## 功能特性

- NSwag 讀 shared OpenAPI 生成 11 個 abstract base Controller + 33 個 DTO record
- 手寫 partial 類 `src/Controllers/Implementation/` 承接業務；InMemoryStore 執行時儲存（重啟丟失）
- JwtBearer + tenant_id claim 校驗（TenantGuard，每個 tenant-scoped endpoint 第一行調）

## 技術棧

| 技術 | 版本 |
| :--- | :--- |
| .NET | 8.0 (net8.0) |
| JwtBearer | 8.0.0 |
| EF Core | 8.0.0 |
| Swashbuckle.AspNetCore | 6.6.2 |
| Npgsql.EntityFrameworkCore.PostgreSQL | 8.0.0 |
| xUnit | 2.9.0 |
| Moq | 4.20.70 |

> 依賴版本與 `version-lock.json` 的 `version_lock` 一致，不引入 lock 外的庫。

## 配套書籍及章節對映

| 章 | 主題 | 對應原始檔 |
| :--- | :--- | :--- |
| （待補） | | |

### 書一《ASP.NET Core 從入門到專案實踐》

- 書稿定位：xr-know-016，第 26、27、28、29、30、31 章正文程式碼塊掛本倉 `source=` 錨點
- 配套版本：`v0.3.33-20260928`（registry 凍結 tag，程式碼以此為準）

| 章 | 章題 | 對應原始檔 |
| :--- | :--- | :--- |
| 26 | Identity 使用者體系 | `src/Controllers/Implementation/AdminTenantsController.cs` + `src/Controllers/Implementation/TenantMembersController.cs` + `src/Controllers/Implementation/TenantRolesController.cs` + `src/Controllers/Implementation/TenantRoleMenusController.cs` + `src/Controllers/Implementation/MeController.cs` + `src/Controllers/Implementation/TenantApplicationsController.cs` |
| 27 | JWT 與 API 鑑權 | `src/Controllers/Implementation/AuthApi.cs` |
| 28 | OAuth/OIDC 與外部登入 | `src/Controllers/Implementation/AdminClientsController.cs` + `src/Controllers/Implementation/ClientsController.cs` + `src/Controllers/Implementation/OAuthController.cs` |
| 29 | 資料保護與安全加固 | `src/Security/FailedLoginStore.cs` + `src/Security/TenantGuard.cs` |
| 30 | 單元測試：xUnit 與 Moq | `src/Security/FailedLoginStore.cs` |
| 31 | 整合測試與 Testcontainers | `tests/ErrorSemanticsTests.cs` + `tests/ModelStateValidationTests.cs` |
## 快速連結

- [CLAUDE.md](CLAUDE.md) — 開發約定與編碼規範
- [系統架構.md](docs/ARCHITECTURE.md) — 結構 / 邊界 / 資料流 / 決策
- [功能規格.md](docs/functions/function-tree.md) — 功能名稱、描述與驗收標準
- [未來開發計劃](PLAN.md) — 待辦與迭代方向
- [更新日誌](CHANGELOG.md) — 版本變更記錄
