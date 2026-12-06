namespace Division_2_Item_Tracker.Services;

/// <summary>A captured failure: the report text, where it was written, and the pre-filled issue link.</summary>
public sealed record CrashReport(string Text, string? FilePath, Uri IssueUrl);
