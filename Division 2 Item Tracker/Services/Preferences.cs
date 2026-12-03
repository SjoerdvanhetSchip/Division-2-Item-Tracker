namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Reads and writes the user's per-browser preferences. Values are cached for the circuit, so a
/// read never depends on the request after static rendering.
/// </summary>
public sealed class Preferences(IPreferenceCookieStore cookies, IPreferenceSnapshot snapshot)
{
    private readonly Dictionary<string, string> _values = new(StringComparer.OrdinalIgnoreCase);
    private bool _loaded;

    /// <summary>Raised after a preference is saved, so open components can apply it.</summary>
    public event Action? Changed;

    /// <summary>Returns the stored value, or the supplied default when it is absent or unreadable.</summary>
    public string Get(string name, string defaultValue)
    {
        Load();

        return _values.TryGetValue(name, out string? value) && !string.IsNullOrEmpty(value)
            ? value
            : defaultValue;
    }

    /// <summary>Stores a value and applies it immediately.</summary>
    public async Task SetAsync(string name, string value, CancellationToken cancellationToken = default)
    {
        Load();
        await cookies.WriteAsync(name, value, cancellationToken);
        _values[name] = value;
        Changed?.Invoke();
    }

    private void Load()
    {
        if (_loaded)
        {
            return;
        }

        _loaded = true;

        if (snapshot.TryRestore(out IReadOnlyDictionary<string, string> restored))
        {
            foreach ((string name, string value) in restored)
            {
                _values[name] = value;
            }

            return;
        }

        foreach ((string name, string value) in cookies.ReadAll())
        {
            _values[name] = value;
        }

        // Only the initial render can persist. An empty set would give the circuit nothing to
        // restore, and its defaults match an absent cookie.
        if (_values.Count > 0)
        {
            snapshot.Persist(new Dictionary<string, string>(_values, StringComparer.OrdinalIgnoreCase));
        }
    }
}
