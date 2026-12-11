namespace NBAHoopAlerts.Contracts.Options;

public sealed class NbaScheduleOptions
{
    public const string SectionName = nameof(NbaScheduleOptions);

    public string ApiBaseUrl { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public int RefreshIntervalHours { get; set; }
    public int MatchCleanupIntervalHours { get; set; }
    public int RequestTimeoutSeconds { get; set; }
}