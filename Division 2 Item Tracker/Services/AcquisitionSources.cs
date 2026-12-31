namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Splits a stored acquisition string into its individual source titles. The ProtoTrack parser joins
/// distinct source titles with <c> · </c>, so hiding one title hides every item acquired only that way.
/// </summary>
public static class AcquisitionSources
{
    public const string Separator = " · ";

    public static IReadOnlyList<string> Split(string? acquisition)
    {
        if (string.IsNullOrWhiteSpace(acquisition))
        {
            return [];
        }

        HashSet<string> sources = new(StringComparer.OrdinalIgnoreCase);
        foreach (string part in acquisition.Split("·", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            sources.Add(part);
        }

        return sources.OrderBy(source => source, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>
    /// Whether an item should be hidden: it has at least one source title and every one is hidden.
    /// Items without acquisition text stay visible.
    /// </summary>
    public static bool IsHidden(string? acquisition, IReadOnlyCollection<string> hiddenSources)
    {
        if (hiddenSources.Count == 0)
        {
            return false;
        }

        IReadOnlyList<string> sources = Split(acquisition);
        return sources.Count > 0
               && sources.All(source => hiddenSources.Contains(source, StringComparer.OrdinalIgnoreCase));
    }
}
