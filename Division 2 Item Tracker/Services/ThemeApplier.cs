using Microsoft.JSInterop;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Applies a theme to the open document and keeps it in step with the operating system preference
/// while the choice is <see cref="ThemePreference.System"/>.
/// </summary>
internal sealed class ThemeApplier(IJSRuntime js) : IAsyncDisposable
{
    private const string ModulePath = "./js/preferences.js";

    private IJSObjectReference? _module;

    public async Task ApplyAsync(string theme, CancellationToken cancellationToken = default)
    {
        _module ??= await js.InvokeAsync<IJSObjectReference>("import", ModulePath);
        await _module.InvokeVoidAsync("applyTheme", cancellationToken, theme);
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
