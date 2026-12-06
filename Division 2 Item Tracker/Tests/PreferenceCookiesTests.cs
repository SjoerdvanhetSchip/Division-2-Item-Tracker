using System.Collections;
using Division_2_Item_Tracker.Services;
using Microsoft.AspNetCore.Http;

namespace Division_2_Item_Tracker.Tests;

public sealed class PreferenceCookiesTests
{
    [Fact]
    public void Read_EncodedValue_DecodesIt()
    {
        FakeCookies cookies = new FakeCookies(new Dictionary<string, string>
        {
            ["d2it.culture"] = "en%7Cuic%3Den"
        });

        string? value = PreferenceCookies.Read(cookies, "d2it.culture");

        Assert.Equal("en|uic=en", value);
    }

    [Fact]
    public void Read_MissingName_ReturnsNull()
    {
        FakeCookies cookies = new FakeCookies([]);

        string? value = PreferenceCookies.Read(cookies, "d2it.theme");

        Assert.Null(value);
    }

    [Fact]
    public void Read_EmptyValue_ReturnsNull()
    {
        FakeCookies cookies = new FakeCookies(new Dictionary<string, string> { ["d2it.theme"] = string.Empty });

        string? value = PreferenceCookies.Read(cookies, "d2it.theme");

        Assert.Null(value);
    }

    [Fact]
    public void Read_MalformedEscape_ReturnsNull()
    {
        FakeCookies cookies = new FakeCookies(new Dictionary<string, string> { ["d2it.theme"] = "dark%2" });

        string? value = PreferenceCookies.Read(cookies, "d2it.theme");

        Assert.Null(value);
    }

    [Fact]
    public void ReadAll_MixedCookies_KeepsOnlyReadablePreferenceCookies()
    {
        FakeCookies cookies = new FakeCookies(new Dictionary<string, string>
        {
            ["d2it.theme"] = "dark",
            ["d2it.culture"] = "en%7Cuic%3Den",
            ["d2it.empty"] = string.Empty,
            ["d2it.broken"] = "%ZZ",
            ["unrelated"] = "1"
        });

        IReadOnlyDictionary<string, string> values = PreferenceCookies.ReadAll(cookies);

        Assert.Equal(["d2it.culture", "d2it.theme"], values.Keys.Order());
        Assert.Equal("dark", values["d2it.theme"]);
        Assert.Equal("en|uic=en", values["d2it.culture"]);
    }

    [Fact]
    public void BuildCookie_SeparatorValue_EncodesValueAndAddsAttributes()
    {
        string cookie = PreferenceCookies.BuildCookie("d2it.culture", "en|uic=en");

        Assert.Equal("d2it.culture=en%7Cuic%3Den; path=/; max-age=31536000; samesite=lax", cookie);
    }

    [Fact]
    public void BuildCookie_NameWithoutPrefix_Throws()
    {
        Assert.Throws<ArgumentException>(() => PreferenceCookies.BuildCookie("theme", "dark"));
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
