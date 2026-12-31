namespace Division_2_Item_Tracker.Services;

/// <summary>Where the update check looks for the latest release.</summary>
public sealed class UpdateOptions
{
    public const string SectionName = "Updates";

    /// <summary>The configuration key for <see cref="Repository"/>.</summary>
    public const string RepositoryKey = SectionName + ":" + nameof(Repository);

    /// <summary>The GitHub repository as <c>owner/name</c>.</summary>
    public string Repository { get; set; } = "SjoerdvanhetSchip/Division-2-Item-Tracker";

    /// <summary>Whether the check runs at all. When false, no request is made.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>The GitHub API origin, so a deployment or test can point elsewhere.</summary>
    public string ApiBaseAddress { get; set; } = "https://api.github.com/";
}
