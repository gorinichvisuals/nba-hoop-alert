namespace NBAHoopAlerts.Contracts.Scheduling;

public sealed record MatchInfo(
    long MatchId,
    string HomeTeam,
    string AwayTeam,
    DateTimeOffset? StartsAtUtc);