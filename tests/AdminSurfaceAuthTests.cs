using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Saas.Identity.AspNetCore.Infrastructure.Persistence;
using Saas.Identity.AspNetCore.Infrastructure.Persistence.Generated;
using DbTenant = Saas.Identity.AspNetCore.Infrastructure.Persistence.Generated.Tenant;
using Saas.Identity.AspNetCore.Security;
using Xunit;

namespace Saas.Identity.AspNetCore.Tests;

/// <summary>
/// 2026-12-07 安全缺陷根修批 —— admin 面（及 client-menus 面）匿名可达缺陷的红→绿测试。
///
/// 缺陷证据（2026-12-07 prod 实测）：GET https://saas-aspnetcore.xiangru.uk/api/v1/admin/tenants
/// 无任何凭据 → 200 真实租户数据；同端点 nextjs/springboot/rails/fastapi/laravel/go 五 peer
/// 无凭据全 401（nextjs verifyPathTenant(null, auth) 即要求任意有效 JWT）。
/// 本仓根因：Program.cs 管道无全局鉴权策略（UseAuthentication/UseAuthorization 在但
/// 三控制器无 [Authorize] 无 FallbackPolicy），SaasSessionMiddleware 只注入 Items 不拦。
///
/// 端点×鉴权矩阵（对照 shared 契约面 + nextjs 正典，详见 commit message 与批报告）：
///   须 401（本批补 [Authorize]）：AdminTenantsController(5 op) /
///     AdminClientsController(6 op) / ClientMenusController(7 op) —— nextjs 同面全 guarded；
///   公开面（保持不动）：/health、/ → swagger、/swagger、auth/login、auth/logout、
///     oauth/authorize、oauth/token（自管 session/bearer 语义）、GET /api/v1/clients/{clientId}
///     （M04.F01 公共读侧，免鉴权是设计）；
///   已自守（不动）：me/*（控制器自带 UnauthorizedAccessException → 401）、
///     tenants/{tenantId}/*（TenantGuard 缺 tenant_id claim throw → 401）。
///
/// 401 body 形状对齐仓内既有 UNAUTHORIZED 形状 { code, message }
///（Program.cs UseExceptionHandler / nextjs tenant-guard.ts 同构）。
///
/// 走真管线（WebApplicationFactory，RootSwaggerRedirectTests / ErrorSemanticsTests 同模式）；
/// ADR-0019 fail-fast 三件套 env 显式给足；InMemory 替身不碰 PG（家族 saas_test 串行纪律无涉）。
/// 安全加固测试：不挂 [Trait("Fn")]（无新功能 ID；RootSwaggerRedirectTests 基建同款先例）。
/// </summary>
public class AdminSurfaceAuthTests : IClassFixture<AdminSurfaceAuthTests.Factory>
{
    public sealed class Factory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("JWT_SIGNING_KEY", "unit-test-signing-key-0123456789abcdef-32b!");
            builder.UseSetting("JWT_ISSUER", "https://unit-test-auth.local");
            builder.UseSetting("JWT_AUDIENCE", "unit-test-auth");
            builder.UseSetting("SAAS_CORS_ALLOWED_ORIGINS", "http://localhost:5173");
            builder.UseSetting("DATABASE_URL", "Host=localhost;Port=5432;Database=unused_auth;Username=test;Password=test");
            builder.ConfigureServices(services =>
            {
                // InMemory 替身（csproj 既有 8.0.10 依赖）：替换 Program 的 Npgsql DbContextOptions，不碰 PG。
                services.RemoveAll<DbContextOptions<AppDbContext>>();
                services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase("admin-auth-20261207"));
            });
        }
    }

    private readonly Factory _factory;

    public AdminSurfaceAuthTests(Factory factory) => _factory = factory;

    private HttpClient AnonymousClient() => _factory.CreateClient();

    private HttpClient BearerClient(Guid tenantId)
    {
        var jwt = _factory.Services.GetRequiredService<JwtIssuer>()
            .IssueAccessTokenForTest(Guid.NewGuid().ToString(), tenantId.ToString());
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", jwt);
        return client;
    }

    private static async Task<JsonElement> BodyAsync(HttpResponseMessage resp)
    {
        var text = await resp.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(text);
        return doc.RootElement.Clone();
    }

    private Guid SeedTenant(string key)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var tenant = new DbTenant
        {
            Id = Guid.NewGuid(),
            TenantKey = key,
            Name = $"tenant-{key}",
            Status = 1,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        db.Tenants.Add(tenant);
        db.SaveChanges();
        return tenant.Id;
    }

    // ---- admin-tenants：缺陷主证面 ----

    [Fact]
    public async Task AdminTenants_anonymousGet_returns401_withUnauthorizedBody()
    {
        using var client = AnonymousClient();

        using var resp = await client.GetAsync("api/v1/admin/tenants");

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
        var body = await BodyAsync(resp);
        Assert.Equal("UNAUTHORIZED", body.GetProperty("code").GetString());
        Assert.False(string.IsNullOrEmpty(body.GetProperty("message").GetString()));
    }

    [Fact]
    public async Task AdminTenants_anonymousPost_returns401_beforeHandlerPenetration()
    {
        // 缺陷证据之一：匿名 POST 空 body 曾穿透到 handler（MalformedBodyFilter 400）。
        // 修复后鉴权必须先于 body 校验短路。
        using var client = AnonymousClient();

        using var resp = await client.PostAsync(
            "api/v1/admin/tenants",
            new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
        var body = await BodyAsync(resp);
        Assert.Equal("UNAUTHORIZED", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task AdminTenants_invalidBearer_returns401()
    {
        using var client = AnonymousClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", "not-a-real-token");

        using var resp = await client.GetAsync("api/v1/admin/tenants");

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task AdminTenants_validBearer_get_returns200()
    {
        var id = SeedTenant($"auth-ok-{Guid.NewGuid():N}");
        using var client = BearerClient(id);

        using var resp = await client.GetAsync("api/v1/admin/tenants");

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var body = await BodyAsync(resp);
        Assert.True(body.TryGetProperty("items", out _));
    }

    [Fact]
    public async Task AdminTenants_anonymousGetById_returns401()
    {
        using var client = AnonymousClient();

        using var resp = await client.GetAsync($"api/v1/admin/tenants/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    // ---- admin-clients：同缺陷面（nextjs 同面 guarded） ----

    [Fact]
    public async Task AdminClients_anonymousGet_returns401()
    {
        using var client = AnonymousClient();

        using var resp = await client.GetAsync("api/v1/admin/clients");

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
        var body = await BodyAsync(resp);
        Assert.Equal("UNAUTHORIZED", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task AdminClients_anonymousGetById_returns401()
    {
        using var client = AnonymousClient();

        using var resp = await client.GetAsync($"api/v1/admin/clients/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    // ---- client-menus：同缺陷面（nextjs 同面 guarded） ----

    [Fact]
    public async Task ClientMenus_anonymousGet_returns401()
    {
        using var client = AnonymousClient();

        using var resp = await client.GetAsync($"api/v1/clients/{Guid.NewGuid()}/menus");

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
        var body = await BodyAsync(resp);
        Assert.Equal("UNAUTHORIZED", body.GetProperty("code").GetString());
    }

    // ---- 公开面：不得被误伤 ----

    [Fact]
    public async Task Health_anonymousGet_stays200()
    {
        using var client = AnonymousClient();

        using var resp = await client.GetAsync("health");

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
    }

    [Fact]
    public async Task ClientsPublicRead_anonymousGet_notBlockedByAuth()
    {
        // M04.F01 公共读侧（免鉴权是设计）：不存在 id 走 404 NOT_FOUND 而非 401 ——
        // 证明请求穿透到 handler 而未被鉴权拦下。
        using var client = AnonymousClient();

        using var resp = await client.GetAsync($"api/v1/clients/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    [Fact]
    public async Task AuthLogin_anonymousPost_reachesHandler_not401AuthBlocked()
    {
        // 登录面必须保持匿名可达：空 body 命中 MalformedBodyFilter 400（handler 级），
        // 若被 [Authorize] 误伤会变成 401。
        using var client = AnonymousClient();

        using var resp = await client.PostAsync(
            "api/v1/auth/login",
            new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));

        Assert.NotEqual(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    // ---- 已自守面：回归锚（TenantGuard 缺 claim throw → 401 形状不变） ----

    [Fact]
    public async Task TenantMembers_anonymousGet_returns401_guardBehaviorUnchanged()
    {
        using var client = AnonymousClient();

        using var resp = await client.GetAsync($"api/v1/tenants/{Guid.NewGuid()}/members");

        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
        var body = await BodyAsync(resp);
        Assert.Equal("UNAUTHORIZED", body.GetProperty("code").GetString());
    }
}
