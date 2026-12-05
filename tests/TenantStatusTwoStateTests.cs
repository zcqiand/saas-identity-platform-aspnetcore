using Microsoft.EntityFrameworkCore;
using Saas.Identity.AspNetCore.Controllers.Generated;
using Saas.Identity.AspNetCore.Controllers.Implementation;
using Saas.Identity.AspNetCore.Infrastructure.Persistence;
using Saas.Identity.AspNetCore.Infrastructure.Persistence.Generated;
using DbTenant = Saas.Identity.AspNetCore.Infrastructure.Persistence.Generated.Tenant;
using Xunit;

namespace Saas.Identity.AspNetCore.Tests;

/// <summary>
/// 2026-12-05 人裁两态正典（全家族 tenant status 两态收敛批）：tenant.status smallint
/// <b>1=active / 0=suspended</b>，弃 1/2 制。读写两侧往返断言；
/// InMemory 构造行承载，不依赖重浇。
/// </summary>
public class TenantStatusTwoStateTests
{
    private static AppDbContext MakeDb(string name)
        => new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(name).Options);

    private static DbTenant NewTenant(string key, short status) => new()
    {
        Id = Guid.NewGuid(), TenantKey = key, Name = "n",
        Status = status, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow,
    };

    // ---- 读侧：DB smallint → 契约枚举（1=active，其余=suspended） ----

    [Theory]
    [InlineData(1, TenantStatus.Active)]
    [InlineData(0, TenantStatus.Suspended)]
    [Trait("Fn", "M00.F01.I01")]
    public void MapTenantStatus_readsTwoStateCanonical(short db, TenantStatus expected)
        => Assert.Equal(expected, StatusEnumMaps.MapTenantStatus(db));

    [Theory]
    [InlineData(1, TenantStatus.Active)]
    [InlineData(0, TenantStatus.Suspended)]
    [Trait("Fn", "M00.F01.I03")]
    public async Task TenantsGet_readsTwoStateCanonical(short dbStatus, TenantStatus expected)
    {
        var db = MakeDb($"tenant-two-state-read-{dbStatus}");
        db.Tenants.Add(NewTenant($"t-two-state-read-{dbStatus}", dbStatus));
        db.SaveChanges();
        var ctrl = new AdminTenantsController(db);
        var id = db.Tenants.Single(t => t.TenantKey == $"t-two-state-read-{dbStatus}").Id.ToString();

        var dto = await ctrl.TenantsGet(id);

        Assert.Equal(expected, dto.Status);
    }

    // ---- 写侧：契约枚举 → DB smallint（active→1，suspended→0） ----

    [Theory]
    [InlineData(TenantStatus.Active, (short)1)]
    [InlineData(TenantStatus.Suspended, (short)0)]
    [Trait("Fn", "M00.F01.I04")]
    public void ToDbTenantStatus_writesTwoStateCanonical(TenantStatus status, short expected)
        => Assert.Equal(expected, StatusEnumMaps.ToDbTenantStatus(status));

    [Fact]
    [Trait("Fn", "M00.F01.I04")]
    public async Task TenantsPatch_suspended_roundTripsDbZero()
    {
        var db = MakeDb("tenant-two-state-patch");
        db.Tenants.Add(NewTenant("t-two-state", 1));
        db.SaveChanges();
        var ctrl = new AdminTenantsController(db);
        var id = db.Tenants.Single(t => t.TenantKey == "t-two-state").Id.ToString();

        // PATCH suspended → DB 0（两态正典；弃 1/2 制的写 2）
        var dto = await ctrl.TenantsPatch(id, new UpdateTenantRequest
        {
            Status = TenantStatus.Suspended,
        });
        Assert.Equal(TenantStatus.Suspended, dto.Status);
        Assert.Equal((short)0, db.Tenants.Single(t => t.TenantKey == "t-two-state").Status);

        // 往返：PATCH 回 active → DB 1
        var dto2 = await ctrl.TenantsPatch(id, new UpdateTenantRequest
        {
            Status = TenantStatus.Active,
        });
        Assert.Equal(TenantStatus.Active, dto2.Status);
        Assert.Equal((short)1, db.Tenants.Single(t => t.TenantKey == "t-two-state").Status);
    }
}
