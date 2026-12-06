using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services;
using Microsoft.EntityFrameworkCore;

namespace Division_2_Item_Tracker.Tests;

public sealed class GearModServiceTests : IDisposable
{
    private readonly SqliteTestDatabase _database = new();
    private readonly TestTimeProvider _clock = new(new DateTimeOffset(2026, 10, 30, 12, 0, 0, TimeSpan.Zero));

    private GearModService CreateService() => new(_database.Factory, _clock);

    [Fact]
    public async Task GetModsAsync_NoStoredState_ReturnsTheCatalogDefaults()
    {
        IReadOnlyList<GearModState> mods = await CreateService().GetModsAsync(CancellationToken.None);

        Assert.Equal(GearModCatalog.All.Select(definition => definition.Key), mods.Select(mod => mod.Key));
        Assert.All(mods, mod =>
        {
            Assert.Equal(1, mod.WantedCount);
            Assert.Empty(mod.Copies);
            Assert.Equal(0, mod.Percentage);
            Assert.False(mod.IsComplete);
        });
    }

    [Fact]
    public async Task SetWantedCountAsync_StoresTheCount()
    {
        GearModService service = CreateService();

        await service.SetWantedCountAsync("skill-haste", 3, CancellationToken.None);

        GearModState mod = (await service.GetModsAsync(CancellationToken.None)).Single(mod => mod.Key == "skill-haste");
        Assert.Equal(3, mod.WantedCount);
    }

    [Fact]
    public async Task SetWantedCountAsync_InvalidCount_ThrowsAndKeepsTheStoredCount()
    {
        GearModService service = CreateService();
        await service.SetWantedCountAsync("skill-haste", 2, CancellationToken.None);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.SetWantedCountAsync("skill-haste", 0, CancellationToken.None));

        GearModState mod = (await service.GetModsAsync(CancellationToken.None)).Single(mod => mod.Key == "skill-haste");
        Assert.Equal(2, mod.WantedCount);
    }

    [Fact]
    public async Task SetWantedCountAsync_UnknownMod_ThrowsWithTheKey()
    {
        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService().SetWantedCountAsync("retired-mod", 2, CancellationToken.None));

        Assert.Contains("retired-mod", exception.Message);
    }

    [Fact]
    public async Task AddCopyAsync_StoresTheCurrentTimeAndClampsAboveTheMaximum()
    {
        GearModCopy copy = await CreateService().AddCopyAsync("critical-hit-chance", 99, CancellationToken.None);

        Assert.NotEqual(Guid.Empty, copy.Id);
        Assert.Equal(6.0, copy.Value);
        Assert.Equal(_clock.Now.UtcDateTime, copy.CollectedUtc);
    }

    [Fact]
    public async Task AddCopyAsync_RollBelowTheMinimum_StoresTheMinimum()
    {
        GearModCopy copy = await CreateService().AddCopyAsync("critical-hit-chance", 0, CancellationToken.None);

        Assert.Equal(0.5, copy.Value);
    }

    [Fact]
    public async Task AddCopyAsync_PercentRoll_RoundsToOneDecimal()
    {
        GearModCopy copy = await CreateService().AddCopyAsync("critical-hit-chance", 5.94, CancellationToken.None);

        Assert.Equal(5.9, copy.Value);
    }

    [Fact]
    public async Task AddCopyAsync_ArmorRoll_RoundsToWholeArmor()
    {
        GearModCopy copy = await CreateService().AddCopyAsync("armor-on-kill", 17452.4, CancellationToken.None);

        Assert.Equal(17452, copy.Value);
    }

    [Fact]
    public async Task AddCopyAsync_FourthCopy_ThrowsAndKeepsThree()
    {
        GearModService service = CreateService();
        await service.AddCopyAsync("critical-hit-chance", 6.0, CancellationToken.None);
        await service.AddCopyAsync("critical-hit-chance", 6.0, CancellationToken.None);
        await service.AddCopyAsync("critical-hit-chance", 6.0, CancellationToken.None);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AddCopyAsync("critical-hit-chance", 6.0, CancellationToken.None));

        GearModState mod = (await service.GetModsAsync(CancellationToken.None)).Single(mod => mod.Key == "critical-hit-chance");
        Assert.Equal(3, mod.Copies.Count);
    }

    [Fact]
    public async Task AddCopyAsync_UnknownMod_ThrowsWithTheKey()
    {
        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService().AddCopyAsync("retired-mod", 5, CancellationToken.None));

        Assert.Contains("retired-mod", exception.Message);
    }

    [Fact]
    public async Task SetCopyValueAsync_ClampsAndRoundsTheStoredRoll()
    {
        GearModService service = CreateService();
        GearModCopy copy = await service.AddCopyAsync("critical-hit-chance", 0.5, CancellationToken.None);

        await service.SetCopyValueAsync(copy.Id, 4.26, CancellationToken.None);

        GearModCopy stored = (await service.GetModsAsync(CancellationToken.None))
            .Single(mod => mod.Key == "critical-hit-chance")
            .Copies.Single();
        Assert.Equal(4.3, stored.Value);
    }

    [Fact]
    public async Task SetCopyValueAsync_UnknownCopy_ThrowsWithTheId()
    {
        Guid missingId = Guid.NewGuid();
        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService().SetCopyValueAsync(missingId, 4.0, CancellationToken.None));

        Assert.Contains(missingId.ToString(), exception.Message);
    }

    [Fact]
    public async Task RemoveCopyAsync_RemovesOnlyThatCopy()
    {
        GearModService service = CreateService();
        GearModCopy first = await service.AddCopyAsync("critical-hit-chance", 6.0, CancellationToken.None);
        GearModCopy second = await service.AddCopyAsync("critical-hit-chance", 3.0, CancellationToken.None);

        await service.RemoveCopyAsync(first.Id, CancellationToken.None);

        GearModState mod = (await service.GetModsAsync(CancellationToken.None)).Single(mod => mod.Key == "critical-hit-chance");
        GearModCopy remaining = Assert.Single(mod.Copies);
        Assert.Equal(second.Id, remaining.Id);
    }

    [Fact]
    public async Task RemoveCopyAsync_MissingCopy_DoesNothing()
    {
        GearModService service = CreateService();

        await service.RemoveCopyAsync(Guid.NewGuid(), CancellationToken.None);

        IReadOnlyList<GearModState> mods = await service.GetModsAsync(CancellationToken.None);
        Assert.Equal(GearModCatalog.All.Count, mods.Count);
    }

    [Fact]
    public async Task SetWantedCountAsync_LoweringTheCount_KeepsEveryCopy()
    {
        GearModService service = CreateService();
        await service.AddCopyAsync("critical-hit-chance", 6.0, CancellationToken.None);
        await service.AddCopyAsync("critical-hit-chance", 3.0, CancellationToken.None);
        await service.AddCopyAsync("critical-hit-chance", 1.5, CancellationToken.None);
        await service.SetWantedCountAsync("critical-hit-chance", 3, CancellationToken.None);

        await service.SetWantedCountAsync("critical-hit-chance", 1, CancellationToken.None);

        GearModState mod = (await service.GetModsAsync(CancellationToken.None)).Single(mod => mod.Key == "critical-hit-chance");
        Assert.Equal(1, mod.WantedCount);
        Assert.Equal(3, mod.Copies.Count);
        Assert.Equal(100, mod.Percentage);
        Assert.True(mod.IsComplete);
    }

    [Fact]
    public async Task GetModsAsync_UnknownStoredKeys_AreIgnoredButKept()
    {
        await using (ItemTrackerDbContext db = _database.Factory.CreateDbContext())
        {
            db.GearModTargets.Add(new GearModTarget { ModKey = "retired-mod", WantedCount = 2 });
            db.GearModCopies.Add(new GearModCopy
            {
                ModKey = "retired-mod",
                Value = 5,
                CollectedUtc = _clock.Now.UtcDateTime
            });
            await db.SaveChangesAsync();
        }

        IReadOnlyList<GearModState> mods = await CreateService().GetModsAsync(CancellationToken.None);

        Assert.DoesNotContain(mods, mod => mod.Key == "retired-mod");
        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.Equal(1, await verify.GearModTargets.CountAsync(target => target.ModKey == "retired-mod"));
        Assert.Equal(1, await verify.GearModCopies.CountAsync(copy => copy.ModKey == "retired-mod"));
    }

    public void Dispose()
    {
        _database.Dispose();
    }
}
