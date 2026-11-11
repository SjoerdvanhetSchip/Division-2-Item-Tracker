namespace Division_2_Item_Tracker.Models;

/// <summary>
/// The read model of one gear mod: its definition, wanted count, stored copies, and the
/// power-weighted completion that combines the count with how close each counted copy is to the
/// maximum roll.
/// </summary>
public sealed class GearModState
{
    public GearModState(GearModDefinition definition, int wantedCount, IEnumerable<GearModCopy> copies)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(copies);

        if (wantedCount is < 1 or > 3)
        {
            throw new ArgumentOutOfRangeException(nameof(wantedCount), wantedCount, "The wanted count must be between 1 and 3.");
        }

        Definition = definition;
        WantedCount = wantedCount;
        Copies = copies.OrderBy(copy => copy.Id).ToList();
        CopiesHighestFirst = Copies
            .OrderByDescending(copy => copy.Value)
            .ThenBy(copy => copy.Id)
            .ToList();
        SelectedCopies = Copies
            .OrderByDescending(copy => copy.Value)
            .ThenBy(copy => copy.Id)
            .Take(wantedCount)
            .ToList();

        Completion = SelectedCopies.Sum(Power) / wantedCount;
        Percentage = (int)Math.Round(100 * Completion);
        IsComplete = Copies.Count >= wantedCount
                     && SelectedCopies.All(copy => copy.Value >= definition.Maximum);
    }

    public GearModDefinition Definition { get; }

    public string Key => Definition.Key;

    public string Name => Definition.Name;

    public GearModGroup Group => Definition.Group;

    public GearModUnit Unit => Definition.Unit;

    public int WantedCount { get; }

    /// <summary>Every stored copy, ordered by id.</summary>
    public IReadOnlyList<GearModCopy> Copies { get; }

    /// <summary>Every stored copy, highest roll first, for the page's sort toggle.</summary>
    public IReadOnlyList<GearModCopy> CopiesHighestFirst { get; }

    /// <summary>The best copies up to the wanted count, highest power first.</summary>
    public IReadOnlyList<GearModCopy> SelectedCopies { get; }

    /// <summary>Average power of the selected copies, from 0 to 1.</summary>
    public double Completion { get; }

    /// <summary>The completion as a whole percentage.</summary>
    public int Percentage { get; }

    /// <summary>True only when the wanted count is present and every counted copy is at maximum.</summary>
    public bool IsComplete { get; }

    private double Power(GearModCopy copy) =>
        Definition.Maximum <= 0 ? 0 : Math.Clamp(copy.Value / Definition.Maximum, 0, 1);
}
