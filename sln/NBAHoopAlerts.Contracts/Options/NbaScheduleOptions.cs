namespace NBAHoopAlerts.Contracts.Options;

public sealed class NbaScheduleOptions
{
    public const string SectionName = nameof(NbaScheduleOptions);

    public string ApiBaseUrl { get; init; } = string.Empty;
    public string ApiKey { get; init; } = string.Empty;
    public int RefreshIntervalHours { get; init; }
    public int MatchCleanupIntervalHours { get; init; }
    public int RequestTimeoutSeconds { get; init; }
}