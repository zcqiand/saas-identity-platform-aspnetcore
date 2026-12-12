# SaaS Multi-Tenant Multi-App Identity Platform · ASP.NET Core Backend

English | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [日本語](README.ja.md)

The C# backend of the SaaS Multi-Tenant Multi-App Identity Platform — NSwag codegen abstract Controllers + handwritten partial implementations (part of the saas-identity multi-stack family).

This repository is the runnable companion project for the case of "(book info TBD)" (TBD) and serves as the **source of truth** for the book's code blocks.

## Quick Start

```bash
dotnet restore
dotnet test                        # Full test suite (xUnit, serial)
bash scripts/gen-shared.sh         # Regenerate NSwag artifacts after changing the shared repo
dotnet run --project src           # Start the service locally
```

## Features

- NSwag reads the shared OpenAPI to generate 11 abstract base Controllers + 33 DTO records
- Handwritten partial classes under `src/Controllers/Implementation/` carry the business logic; InMemoryStore as the runtime store (lost on restart)
- JwtBearer + tenant_id claim validation (TenantGuard, called on the first line of every tenant-scoped endpoint)

## Tech Stack

| Technology | Version |
| :--- | :--- |
| .NET | 8.0 (net8.0) |
| JwtBearer | 8.0.0 |
| EF Core | 8.0.0 |
| Swashbuckle.AspNetCore | 6.6.2 |
| Npgsql.EntityFrameworkCore.PostgreSQL | 8.0.0 |
| xUnit | 2.9.0 |
| Moq | 4.20.70 |

> Dependency versions match `version_lock` in `version-lock.json`; no libraries outside the lock are introduced.

## Companion Books and Chapter Mapping

| Chapter | Topic | Source Files |
| :--- | :--- | :--- |
| (TBD) | | |

### Book 1 "ASP.NET Core: From Basics to Real-World Projects"

- Book position: xr-know-016; the body code blocks of chapters 26, 27, 28, 29, 30 and 31 anchor to this repo via `source=`
- Companion version: `v0.3.33-20260928` (registry frozen tag; the code follows this tag)

| Chapter | Chapter Title | Source Files |
| :--- | :--- | :--- |
| 26 | Identity User System | `src/Controllers/Implementation/AdminTenantsController.cs` + `src/Controllers/Implementation/TenantMembersController.cs` + `src/Controllers/Implementation/TenantRolesController.cs` + `src/Controllers/Implementation/TenantRoleMenusController.cs` + `src/Controllers/Implementation/MeController.cs` + `src/Controllers/Implementation/TenantApplicationsController.cs` |
| 27 | JWT and API Authentication | `src/Controllers/Implementation/AuthApi.cs` |
| 28 | OAuth/OIDC and External Login | `src/Controllers/Implementation/AdminClientsController.cs` + `src/Controllers/Implementation/ClientsController.cs` + `src/Controllers/Implementation/OAuthController.cs` |
| 29 | Data Protection and Security Hardening | `src/Security/FailedLoginStore.cs` + `src/Security/TenantGuard.cs` |
| 30 | Unit Testing: xUnit and Moq | `src/Security/FailedLoginStore.cs` |
| 31 | Integration Testing and Testcontainers | `tests/ErrorSemanticsTests.cs` + `tests/ModelStateValidationTests.cs` |
## Quick Links

- [CLAUDE.md](CLAUDE.md) — Development conventions and coding standards
- [系统架构.md](docs/ARCHITECTURE.md) — Structure / Boundaries / Data Flow / Decisions
- [功能规格.md](docs/functions/function-tree.md) — Feature names, descriptions, and acceptance criteria
- [Future Development Plan](PLAN.md) — TODOs and iteration roadmap
- [Changelog](CHANGELOG.md) — Version change history
