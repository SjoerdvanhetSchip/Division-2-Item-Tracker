// Writes one preference cookie. The server builds the complete cookie text, including the encoded
// value and attributes, so the format is defined in one place.
export function write(cookie) {
    document.cookie = cookie;
}

let systemQuery;

// Applies a theme to the document. While the choice is "system", it follows the operating system
// preference and keeps doing so when that preference changes.
export function applyTheme(theme) {
    if (theme === 'system') {
        systemQuery ??= window.matchMedia('(prefers-color-scheme: dark)');
        systemQuery.removeEventListener('change', onSystemThemeChanged);
        systemQuery.addEventListener('change', onSystemThemeChanged);
        setTheme(systemQuery.matches ? 'dark' : 'light');
        return;
    }

    systemQuery?.removeEventListener('change', onSystemThemeChanged);
    setTheme(theme === 'dark' ? 'dark' : 'light');
}

function setTheme(theme) {
    document.documentElement.dataset.bsTheme = theme;
}

function onSystemThemeChanged(event) {
    setTheme(event.matches ? 'dark' : 'light');
}
