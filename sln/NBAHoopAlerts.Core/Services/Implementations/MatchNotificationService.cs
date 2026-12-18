namespace NBAHoopAlerts.Core.Services.Implementations;

public sealed class MatchNotificationService(TeamMatchStore<MatchInfo> matchStore) : IMatchNotificationService
{
    public IReadOnlyList<MatchInfo> GetUpcomingMatches(DateTimeOffset nowUtc, TimeSpan window)
    {
        if (window <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(window), "The notification window must be greater than zero.");

        DateTimeOffset endUtc = nowUtc.Add(window);

        return matchStore.GetSnapshot()
            .Values
            .SelectMany(matches => matches)
            .DistinctBy(match => match.MatchId)
            .Where(match => match.StartsAtUtc is { } startsAtUtc
                            && startsAtUtc > nowUtc
                            && startsAtUtc <= endUtc)
            .OrderBy(match => match.StartsAtUtc)
            .ToArray();
    }
}