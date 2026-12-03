using Microsoft.AspNetCore.Components;

namespace Division_2_Item_Tracker.Services;

/// <summary>Moves the preferences read during static rendering into the interactive circuit.</summary>
internal sealed class PersistentPreferenceSnapshot : IPreferenceSnapshot, IDisposable
{
    private const string StateKey = "d2it.preferences";

    private readonly PersistentComponentState _state;
    private readonly PersistingComponentStateSubscription _subscription;
    private Dictionary<string, string>? _pending;

    public PersistentPreferenceSnapshot(PersistentComponentState state)
    {
        _state = state;
        _subscription = state.RegisterOnPersisting(PersistPendingAsync);
    }

    public bool TryRestore(out IReadOnlyDictionary<string, string> values)
    {
        if (_state.TryTakeFromJson<Dictionary<string, string>>(StateKey, out Dictionary<string, string>? restored)
            && restored is not null)
        {
            values = restored;
            return true;
        }

        values = new Dictionary<string, string>();
        return false;
    }

    public void Persist(IReadOnlyDictionary<string, string> values) =>
        _pending = new Dictionary<string, string>(values, StringComparer.OrdinalIgnoreCase);

    public void Dispose() => _subscription.Dispose();

    // PersistAsJson is only allowed while the state is being persisted, so the values wait for the
    // callback instead of being written during the render that read them.
    private Task PersistPendingAsync()
    {
        if (_pending is not null)
        {
            _state.PersistAsJson(StateKey, _pending);
        }

        return Task.CompletedTask;
    }
}
