using Microsoft.AspNetCore.Components;

namespace Division_2_Item_Tracker.Services;

/// <summary>Moves the preferences read during static rendering into the interactive circuit.</summary>
internal sealed class PersistentPreferenceSnapshot(PersistentComponentState state) : IPreferenceSnapshot
{
    private const string StateKey = "d2it.preferences";

    public bool TryRestore(out IReadOnlyDictionary<string, string> values)
    {
        if (state.TryTakeFromJson<Dictionary<string, string>>(StateKey, out Dictionary<string, string>? restored)
            && restored is not null)
        {
            values = restored;
            return true;
        }

        values = new Dictionary<string, string>();
        return false;
    }

    public void Persist(IReadOnlyDictionary<string, string> values) =>
        state.PersistAsJson(StateKey, new Dictionary<string, string>(values, StringComparer.OrdinalIgnoreCase));
}
