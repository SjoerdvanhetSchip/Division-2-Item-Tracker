namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Builds a new-issue URL with the report already filled in. The app opens nothing and sends
/// nothing; the user reviews the form and submits it.
/// </summary>
public static class GitHubIssueLink
{
    /// <summary>The body is cut here so the URL stays usable; the full text stays in the report file.</summary>
    public const int MaximumBodyLength = 2000;

    /// <summary>Builds the issue form URL, keeping a footer (such as the report path) after a truncation.</summary>
    public static Uri Build(string repository, string title, string body, string? footer = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(repository);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(body);

        string[] parts = repository.Split('/');
        if (parts.Length != 2 || parts.Any(part => part.Length == 0 ||
            part.Any(character => !char.IsAsciiLetterOrDigit(character) && character is not ('.' or '_' or '-'))))
        {
            throw new ArgumentException("Repository must be in 'owner/name' form.", nameof(repository));
        }

        string bounded = body.Length > MaximumBodyLength
            ? string.Concat(body.AsSpan(0, MaximumBodyLength), "\n... (truncated)")
            : body;
        if (!string.IsNullOrWhiteSpace(footer))
        {
            bounded = $"{bounded}\n\n{footer}";
        }

        return new Uri(
            $"https://github.com/{repository}/issues/new" +
            $"?title={Uri.EscapeDataString(title)}" +
            $"&body={Uri.EscapeDataString(bounded)}");
    }
}
