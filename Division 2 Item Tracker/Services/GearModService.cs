using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Models;
using Microsoft.EntityFrameworkCore;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Reads the gear-mod catalog with the user's targets and copies, and saves every change to the
/// wanted count or a copy's roll.
/// </summary>
public sealed class GearModService(IDbContextFactory<ItemTrackerDbContext> dbFactory, TimeProvider timeProvider)
{
    private const int MaximumCopiesPerMod = 3;

    public async Task<IReadOnlyList<GearModState>> GetModsAsync(CancellationToken cancellationToken)
    {
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);

        Dictionary<string, GearModTarget> targets = await db.GearModTargets
            .AsNoTracking()
            .ToDictionaryAsync(target => target.ModKey, cancellationToken);
        List<GearModCopy> copies = await db.GearModCopies
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        Dictionary<string, List<GearModCopy>> copiesByMod = copies
            .GroupBy(copy => copy.ModKey)
            .ToDictionary(
                group => group.Key,
                group => group.OrderBy(copy => copy.Id).ToList());

        List<GearModState> mods = new List<GearModState>(GearModCatalog.All.Count);
        foreach (GearModDefinition definition in GearModCatalog.All)
        {
            int wantedCount = targets.TryGetValue(definition.Key, out GearModTarget? target)
                ? Math.Clamp(target.WantedCount, 1, MaximumCopiesPerMod)
                : 1;
            List<GearModCopy> modCopies = copiesByMod.GetValueOrDefault(definition.Key) ?? [];

            mods.Add(new GearModState(definition, wantedCount, modCopies));
        }

        return mods;
    }

    /// <summary>Stores the wanted copy count of a mod.</summary>
    public async Task SetWantedCountAsync(string modKey, int wantedCount, CancellationToken cancellationToken)
    {
        FindDefinition(modKey);
        if (wantedCount is < 1 or > MaximumCopiesPerMod)
        {
            throw new ArgumentOutOfRangeException(
                nameof(wantedCount),
                wantedCount,
                "The wanted count must be between 1 and 3.");
        }

        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        GearModTarget? target = await db.GearModTargets
            .FirstOrDefaultAsync(stored => stored.ModKey == modKey, cancellationToken);

        if (target is null)
        {
            db.GearModTargets.Add(new GearModTarget
            {
                ModKey = modKey,
                WantedCount = wantedCount
            });
        }
        else
        {
            target.WantedCount = wantedCount;
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Adds a collected copy with the current UTC time and a roll inside the mod's range.</summary>
    public async Task<GearModCopy> AddCopyAsync(string modKey, double value, CancellationToken cancellationToken)
    {
        GearModDefinition definition = FindDefinition(modKey);

        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        int storedCopies = await db.GearModCopies
            .CountAsync(copy => copy.ModKey == modKey, cancellationToken);
        if (storedCopies >= MaximumCopiesPerMod)
        {
            throw new InvalidOperationException($"Gear mod '{modKey}' already has three collected copies.");
        }

        GearModCopy copy = new GearModCopy
        {
            ModKey = modKey,
            Value = Normalize(value, definition),
            CollectedUtc = timeProvider.GetUtcNow().UtcDateTime
        };

        db.GearModCopies.Add(copy);
        await db.SaveChangesAsync(cancellationToken);

        return copy;
    }

    /// <summary>Updates the roll of one collected copy.</summary>
    public async Task SetCopyValueAsync(Guid copyId, double value, CancellationToken cancellationToken)
    {
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        GearModCopy copy = await db.GearModCopies
                       .FirstOrDefaultAsync(stored => stored.Id == copyId, cancellationToken)
                   ?? throw new InvalidOperationException($"Gear mod copy {copyId} is not stored.");

        GearModDefinition definition = FindDefinition(copy.ModKey);
        copy.Value = Normalize(value, definition);
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Removes one collected copy, or does nothing when it is already gone.</summary>
    public async Task RemoveCopyAsync(Guid copyId, CancellationToken cancellationToken)
    {
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        GearModCopy? copy = await db.GearModCopies
            .FirstOrDefaultAsync(stored => stored.Id == copyId, cancellationToken);
        if (copy is null)
        {
            return;
        }

        db.GearModCopies.Remove(copy);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static GearModDefinition FindDefinition(string modKey)
    {
        return GearModCatalog.Find(modKey)
               ?? throw new InvalidOperationException($"Gear mod '{modKey}' is not in the catalog.");
    }

    private static double Normalize(double value, GearModDefinition definition)
    {
        double clamped = Math.Clamp(value, definition.Minimum, definition.Maximum);
        return GearModUnitVocabulary.Round(clamped, definition.Unit);
    }
}
