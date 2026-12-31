using System.Collections;
using Division_2_Item_Tracker.Services;
using Microsoft.AspNetCore.Http;

namespace Division_2_Item_Tracker.Tests;

public sealed class AvailableAcquisitionSourcesTests
{
    [Fact]
    public void Parse_MissingValue_ReturnsEmpty()
    {
        Assert.Empty(AvailableAcquisitionSources.Parse(null));
    }

    [Fact]
    public void Parse_CommaSeparatedTitles_TrimsDeduplicatesAndSorts()
    {
        IReadOnlyList<string> sources = AvailableAcquisitionSources.Parse(" Raid , Exotic Caches ,raid");

        Assert.Equal(["Exotic Caches", "Raid"], sources);
    }

    [Fact]
    public void Format_UnorderedTitles_WritesAStableValue()
    {
        string formatted = AvailableAcquisitionSources.Format(["Raid", "Exotic Caches"]);

        Assert.Equal("Exotic Caches,Raid", formatted);
    }

    [Fact]
    public void Parse_FormattedTitles_RoundTrips()
    {
        string[] original = ["Exotic Caches", "Raid · Dark", "Legacy", "Policy, Beta ~1"];

        Assert.Equal(original.OrderBy(s => s, StringComparer.OrdinalIgnoreCase),
            AvailableAcquisitionSources.Parse(AvailableAcquisitionSources.Format(original)));
    }

    [Fact]
    public void Format_CommaAndTildeTitles_UsesTheHiddenSourcesEscaping()
    {
        string[] titles = ["Policy, Beta ~1", "Raid"];

        Assert.Equal(HiddenAcquisitionSources.Format(titles), AvailableAcquisitionSources.Format(titles));
    }

    [Fact]
    public void GetAvailable_MissingOrUnreadablePreference_ReturnsEmpty()
    {
        foreach (string raw in new[] { "   ", "%ZZ" })
        {
            FakeCookieStore cookies = new();
            cookies.Values[AvailableAcquisitionSources.CookieName] = raw;
            Preferences preferences = new(cookies, new FakeSnapshot());

            Assert.Empty(AvailableAcquisitionSources.GetAvailable(preferences));
        }
    }

    [Fact]
    public async Task SetAvailableAsync_PersistsAndSurvivesAReload()
    {
        FakeCookieStore cookies = new();
        Preferences first = new(cookies, new FakeSnapshot());

        await AvailableAcquisitionSources.SetAvailableAsync(first, ["Exotic Caches", "Raid"]);
        Assert.Equal("Exotic Caches,Raid", cookies.Values[AvailableAcquisitionSources.CookieName]);

        Preferences second = new(cookies, new FakeSnapshot());
        Assert.Equal(["Exotic Caches", "Raid"], AvailableAcquisitionSources.GetAvailable(second));
    }

    [Fact]
    public async Task GetAvailable_TitleAlsoHidden_HiddenWins()
    {
        FakeCookieStore cookies = new();
        Preferences preferences = new(cookies, new FakeSnapshot());

        await HiddenAcquisitionSources.SetHiddenAsync(preferences, ["Raid", "Retired Source"]);
        await AvailableAcquisitionSources.SetAvailableAsync(preferences, ["Raid", "Exotic Caches"]);

        Preferences reloaded = new(cookies, new FakeSnapshot());
        Assert.Equal(["Exotic Caches"], AvailableAcquisitionSources.GetAvailable(reloaded));
        Assert.Equal(["Raid", "Retired Source"], HiddenAcquisitionSources.GetHidden(reloaded));
    }

    [Fact]
    public async Task GetAvailable_UnreadableHiddenCookie_StillReturnsAvailableTitles()
    {
        FakeCookieStore cookies = new();
        cookies.Values[HiddenAcquisitionSources.CookieName] = "%ZZ";
        Preferences preferences = new(cookies, new FakeSnapshot());

        await AvailableAcquisitionSources.SetAvailableAsync(preferences, ["Raid"]);

        Preferences reloaded = new(cookies, new FakeSnapshot());
        Assert.Equal(["Raid"], AvailableAcquisitionSources.GetAvailable(reloaded));
    }

    private sealed class FakeCookieStore : IPreferenceCookieStore
    {
        public Dictionary<string, string> Values { get; } = new(StringComparer.OrdinalIgnoreCase);

        public IReadOnlyDictionary<string, string> ReadAll() => PreferenceCookies.ReadAll(new FakeCookies(Values));

        public Task WriteAsync(string name, string value, CancellationToken cancellationToken)
        {
            Values[name] = value;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeSnapshot : IPreferenceSnapshot
    {
        public bool TryRestore(out IReadOnlyDictionary<string, string> values)
        {
            values = new Dictionary<string, string>();
            return false;
        }

        public void Persist(IReadOnlyDictionary<string, string> values)
        {
        }
    }

    private sealed class FakeCookies(Dictionary<string, string> values) : IRequestCookieCollection
    {
        public string? this[string key] => values.TryGetValue(key, out string? value) ? value : null;

        public ICollection<string> Keys => values.Keys;

        public int Count => values.Count;

        public bool ContainsKey(string key) => values.ContainsKey(key);

        public bool TryGetValue(string key, out string value)
        {
            if (values.TryGetValue(key, out string? stored))
            {
                value = stored;
                return true;
            }

            value = string.Empty;
            return false;
        }

        public IEnumerator<KeyValuePair<string, string>> GetEnumerator() => values.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
