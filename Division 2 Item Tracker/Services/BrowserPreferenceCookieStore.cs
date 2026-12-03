using Microsoft.AspNetCore.Http;
using Microsoft.JSInterop;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Reads preference cookies from the current request and writes them through a small browser
/// module, because the circuit cannot set response cookies once the response has started.
/// </summary>
internal sealed class BrowserPreferenceCookieStore(IHttpContextAccessor httpContextAccessor, IJSRuntime js)
    : IPreferenceCookieStore, IAsyncDisposable
{
    private const string ModulePath = "./js/preferences.js";

    private IJSObjectReference? _module;

    public IReadOnlyDictionary<string, string> ReadAll() =>
        httpContextAccessor.HttpContext is { } context
            ? PreferenceCookies.ReadAll(context.Request.Cookies)
            : new Dictionary<string, string>();

    public async Task WriteAsync(string name, string value, CancellationToken cancellationToken)
    {
        _module ??= await js.InvokeAsync<IJSObjectReference>("import", ModulePath);
        await _module.InvokeVoidAsync("write", cancellationToken, PreferenceCookies.BuildCookie(name, value));
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is null)
        {
            return;
        }

        try
        {
            await _module.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The circuit is already gone; the browser drops the module with it.
        }
    }
}
