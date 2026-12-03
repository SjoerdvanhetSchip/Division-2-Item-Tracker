namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Carries the preferences read during static rendering into the interactive circuit, where the
/// request cookies are no longer reachable.
/// </summary>
public interface IPreferenceSnapshot
{
    /// <summary>Restores the snapshot taken during static rendering, when one exists.</summary>
    bool TryRestore(out IReadOnlyDictionary<string, string> values);

    /// <summary>Registers the values to carry into the circuit.</summary>
    void Persist(IReadOnlyDictionary<string, string> values);
}
