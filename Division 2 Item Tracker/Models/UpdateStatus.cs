namespace Division_2_Item_Tracker.Models;

/// <summary>What the update check knows about the latest GitHub release.</summary>
public enum UpdateState
{
    /// <summary>No usable answer: disabled, offline, rate-limited, or unreadable.</summary>
    Unknown,
    UpToDate,
    Available
}

/// <summary>The result of comparing the running version with the latest GitHub release.</summary>
public sealed record UpdateStatus(UpdateState State, Version? LatestVersion = null, string? ReleaseUrl = null)
{
    public static UpdateStatus Unknown { get; } = new(UpdateState.Unknown);

    public static UpdateStatus UpToDate { get; } = new(UpdateState.UpToDate);

    public static UpdateStatus Available(Version version, string? releaseUrl) =>
        new(UpdateState.Available, version, releaseUrl);
}
