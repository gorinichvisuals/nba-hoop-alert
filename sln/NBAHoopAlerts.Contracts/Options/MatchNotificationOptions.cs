namespace NBAHoopAlerts.Contracts.Options;

public sealed class MatchNotificationOptions
{
    public const string SectionName = nameof(MatchNotificationOptions);

    public TimeOnly NotificationTime { get; set; } = new(20, 0);
    public int NotificationWindowHours { get; set; } = 12;
    public int StartupCatchUpDelayMinutes { get; set; } = 2;
}