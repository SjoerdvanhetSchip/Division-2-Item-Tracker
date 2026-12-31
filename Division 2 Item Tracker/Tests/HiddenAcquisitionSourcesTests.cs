using System.Collections;
using Division_2_Item_Tracker.Services;
using Microsoft.AspNetCore.Http;

namespace Division_2_Item_Tracker.Tests;

public sealed class HiddenAcquisitionSourcesTests
{
    [Fact]
    public void Parse_MissingValue_ReturnsEmpty()
    {
        Assert.Empty(HiddenAcquisitionSources.Parse(null));
    }

    [Fact]
    public void Parse_CommaSeparatedTitles_TrimsAndSorts()
    {
        IReadOnlyList<string> sources = HiddenAcquisitionSources.Parse(" Raid , Exotic Caches ,raid");

        Assert.Equal(["Exotic Caches", "Raid"], sources);
    }

    [Fact]
    public void Format_UnorderedTitles_WritesAStableValue()
    {
        string formatted = HiddenAcquisitionSources.Format(["Raid", "Exotic Caches"]);

        Assert.Equal("Exotic Caches,Raid", formatted);
    }

    [Fact]
    public void Parse_FormattedTitles_RoundTrips()
    {
        string[] original = ["Exotic Caches", "Raid · Dark", "Legacy", "Policy, Beta ~1"];

        Assert.Equal(original.OrderBy(s => s, StringComparer.OrdinalIgnoreCase),
            HiddenAcquisitionSources.Parse(HiddenAcquisitionSources.Format(original)));
    }

    [Fact]
    public void GetHidden_MissingOrUnreadablePreference_ReturnsEmpty()
    {
        foreach (string raw in new[] { "   ", "%ZZ" })
        {
            FakeCookieStore cookies = new();
            cookies.Values[HiddenAcquisitionSources.CookieName] = raw;
            Preferences preferences = new(cookies, new FakeSnapshot());

            Assert.Empty(HiddenAcquisitionSources.GetHidden(preferences));
        }
    }

    [Fact]
    public async Task SetHiddenAsync_HideAndUnhide_SurvivesAReload()
    {
        FakeCookieStore cookies = new();
        Preferences first = new(cookies, new FakeSnapshot());

        await HiddenAcquisitionSources.SetHiddenAsync(first,
            HiddenAcquisitionSources.WithHidden(HiddenAcquisitionSources.GetHidden(first), ["Raid"]));

        Preferences second = new(cookies, new FakeSnapshot());
        Assert.Equal(["Raid"], HiddenAcquisitionSources.GetHidden(second));

        await HiddenAcquisitionSources.SetHiddenAsync(second,
            HiddenAcquisitionSources.WithoutHidden(HiddenAcquisitionSources.GetHidden(second), ["Raid"]));

        Preferences third = new(cookies, new FakeSnapshot());
        Assert.Empty(HiddenAcquisitionSources.GetHidden(third));
    }

    [Fact]
    public void WithHidden_ObsoleteHiddenTitle_IsKept()
    {
        IReadOnlyList<string> updated = HiddenAcquisitionSources.WithHidden(["Retired Source"], ["Raid"]);

        Assert.Equal(["Raid", "Retired Source"], updated);
    }

    [Fact]
    public void WithoutHidden_ObsoleteHiddenTitle_IsKept()
    {
        IReadOnlyList<string> updated = HiddenAcquisitionSources.WithoutHidden(["Raid", "Retired Source"], ["RAID"]);

        Assert.Equal(["Retired Source"], updated);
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

    private sealed class FakeCookies(string raw) : IRequestCookieCollection
    {
        public string? this[string key] =>
            key == HiddenAcquisitionSources.CookieName ? raw : null;

        public ICollection<string> Keys => [HiddenAcquisitionSources.CookieName];

        public int Count => 1;

        public bool ContainsKey(string key) => key == HiddenAcquisitionSources.CookieName;

        public bool TryGetValue(string key, out string value)
        {
            if (key == HiddenAcquisitionSources.CookieName)
            {
                value = raw;
                return true;
            }

            value = string.Empty;
            return false;
        }

        public IEnumerator<KeyValuePair<string, string>> GetEnumerator() =>
            new[] { new KeyValuePair<string, string>(HiddenAcquisitionSources.CookieName, raw) }.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
