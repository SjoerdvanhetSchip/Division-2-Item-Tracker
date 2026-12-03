using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class PreferencesTests
{
    private const string ThemeName = "d2it.theme";
    private const string DefaultTheme = "system";

    [Fact]
    public void Get_NoStoredValue_ReturnsDefault()
    {
        Preferences preferences = new(new FakeCookieStore(), new FakeSnapshot());

        string value = preferences.Get(ThemeName, DefaultTheme);

        Assert.Equal(DefaultTheme, value);
    }

    [Fact]
    public void Get_StoredValue_ReturnsIt()
    {
        FakeCookieStore cookies = new();
        cookies.Values[ThemeName] = "dark";
        Preferences preferences = new(cookies, new FakeSnapshot());

        string value = preferences.Get(ThemeName, DefaultTheme);

        Assert.Equal("dark", value);
    }

    [Fact]
    public void Get_EmptyStoredValue_ReturnsDefault()
    {
        FakeCookieStore cookies = new();
        cookies.Values[ThemeName] = string.Empty;
        Preferences preferences = new(cookies, new FakeSnapshot());

        string value = preferences.Get(ThemeName, DefaultTheme);

        Assert.Equal(DefaultTheme, value);
    }

    [Fact]
    public void Get_FirstRead_PersistsTheRequestCookiesForTheCircuit()
    {
        FakeCookieStore cookies = new();
        cookies.Values[ThemeName] = "dark";
        FakeSnapshot snapshot = new();
        Preferences preferences = new(cookies, snapshot);

        preferences.Get(ThemeName, DefaultTheme);

        Assert.NotNull(snapshot.Persisted);
        Assert.Equal("dark", snapshot.Persisted[ThemeName]);
    }

    [Fact]
    public void Get_RestoredSnapshot_IsUsedInsteadOfTheRequestCookies()
    {
        FakeCookieStore cookies = new();
        cookies.Values[ThemeName] = "dark";
        FakeSnapshot snapshot = new() { Restored = new Dictionary<string, string> { [ThemeName] = "light" } };
        Preferences preferences = new(cookies, snapshot);

        string value = preferences.Get(ThemeName, DefaultTheme);

        Assert.Equal("light", value);
    }

    [Fact]
    public async Task SetAsync_NewValue_SavesItWritesTheCookieAndRaisesChanged()
    {
        FakeCookieStore cookies = new();
        FakeSnapshot snapshot = new() { Restored = new Dictionary<string, string> { [ThemeName] = "light" } };
        Preferences preferences = new(cookies, snapshot);
        int changes = 0;
        preferences.Changed += () => changes++;

        await preferences.SetAsync(ThemeName, "dark");

        Assert.Equal("dark", preferences.Get(ThemeName, DefaultTheme));
        Assert.Equal((ThemeName, "dark"), Assert.Single(cookies.Writes));
        Assert.Equal(1, changes);
    }

    [Fact]
    public async Task SetAsync_OnePreference_KeepsTheOtherStoredValues()
    {
        FakeCookieStore cookies = new();
        cookies.Values["d2it.culture"] = "en";
        Preferences preferences = new(cookies, new FakeSnapshot());

        await preferences.SetAsync(ThemeName, "dark");

        Assert.Equal("en", preferences.Get("d2it.culture", "en"));
    }

    private sealed class FakeCookieStore : IPreferenceCookieStore
    {
        public Dictionary<string, string> Values { get; } = new(StringComparer.OrdinalIgnoreCase);

        public List<(string Name, string Value)> Writes { get; } = [];

        public IReadOnlyDictionary<string, string> ReadAll() => Values;

        public Task WriteAsync(string name, string value, CancellationToken cancellationToken)
        {
            Writes.Add((name, value));
            Values[name] = value;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeSnapshot : IPreferenceSnapshot
    {
        public Dictionary<string, string>? Restored { get; init; }

        public Dictionary<string, string>? Persisted { get; private set; }

        public bool TryRestore(out IReadOnlyDictionary<string, string> values)
        {
            if (Restored is null)
            {
                values = new Dictionary<string, string>();
                return false;
            }

            values = Restored;
            return true;
        }

        public void Persist(IReadOnlyDictionary<string, string> values) => Persisted = new(values);
    }
}
