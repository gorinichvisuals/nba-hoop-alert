namespace NBAHoopAlerts.Contracts.Options;

public sealed class MatchNotificationOptions
{
    public const string SectionName = nameof(MatchNotificationOptions);

    public TimeOnly NotificationTime { get; init; }
    public int NotificationWindowHours { get; init; }
    public int StartupCatchUpDelayMinutes { get; init; }
}