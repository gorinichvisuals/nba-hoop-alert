namespace NBAHoopAlerts.Core.Services.Abstractions;

public interface IMatchNotificationService
{
    IReadOnlyList<MatchInfo> GetUpcomingMatches(DateTimeOffset nowUtc, TimeSpan window);
}