using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using PartsRequest.Api.Contracts;
using PartsRequest.Api.Data;
using PartsRequest.Api.Domain;
using PartsRequest.Api.Services;
using Xunit;

namespace PartsRequest.Api.Tests;

public class PartsRequestServiceTests
{
    private static (PartsRequestService svc, PartsDbContext db, FakeTimeProvider clock) Create()
    {
        var options = new DbContextOptionsBuilder<PartsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var db = new PartsDbContext(options);
        db.Database.EnsureCreated(); // applies HasData inventory seed
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero));
        return (new PartsRequestService(db, clock), db, clock);
    }

    private static CreatePartsRequestDto Dto(string part = "bp-100", int qty = 2) =>
        new(part, "Front brake pad", qty, "1hgcm82633a004352", "Asha");

    [Fact]
    public async Task Create_normalises_input_and_checks_stock()
    {
        var (svc, _, _) = Create();
        var created = await svc.CreateAsync(Dto(), default);

        Assert.Equal("BP-100", created.PartNumber);
        Assert.Equal("1HGCM82633A004352", created.Vin);
        Assert.Equal("Pending", created.Status);
        Assert.True(created.InStock);
    }

    [Fact]
    public async Task Create_marks_backorder_when_stock_is_short()
    {
        var (svc, _, _) = Create();
        Assert.False((await svc.CreateAsync(Dto("OF-220"), default)).InStock);
        Assert.False((await svc.CreateAsync(Dto("WB-310", qty: 7), default)).InStock);
        Assert.False((await svc.CreateAsync(Dto("UNKNOWN-1"), default)).InStock);
    }

    [Fact]
    public async Task Fulfilling_reduces_inventory()
    {
        var (svc, db, _) = Create();
        var created = await svc.CreateAsync(Dto(qty: 4), default);
        await svc.ChangeStatusAsync(created.Id, RequestStatus.Approved, default);
        await svc.ChangeStatusAsync(created.Id, RequestStatus.Fulfilled, default);

        Assert.Equal(20, (await db.Inventory.FindAsync("BP-100"))!.OnHand);
    }

    [Fact]
    public async Task Invalid_transition_throws()
    {
        var (svc, _, _) = Create();
        var created = await svc.CreateAsync(Dto(), default);
        await Assert.ThrowsAsync<InvalidStatusTransitionException>(
            () => svc.ChangeStatusAsync(created.Id, RequestStatus.Fulfilled, default));
    }

    [Fact]
    public async Task ChangeStatus_returns_null_for_missing_request()
    {
        var (svc, _, _) = Create();
        Assert.Null(await svc.ChangeStatusAsync(999, RequestStatus.Approved, default));
    }

    [Fact]
    public async Task List_filters_by_status_newest_first()
    {
        var (svc, _, clock) = Create();
        var a = await svc.CreateAsync(Dto(), default);
        clock.Advance(TimeSpan.FromMinutes(5));
        var b = await svc.CreateAsync(Dto(), default);
        clock.Advance(TimeSpan.FromMinutes(5));
        await svc.ChangeStatusAsync(a.Id, RequestStatus.Approved, default);

        var pending = await svc.ListAsync(RequestStatus.Pending, default);
        Assert.Single(pending);
        Assert.Equal(b.Id, pending[0].Id);

        var all = await svc.ListAsync(null, default);
        Assert.Equal(a.Id, all[0].Id); // most recently updated first
    }
}
