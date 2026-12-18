namespace NBAHoopAlerts.Core.Notifications;

public interface IMatchNotificationService
{
    IReadOnlyList<MatchInfo> GetUpcomingMatches(DateTimeOffset nowUtc, TimeSpan window);
}