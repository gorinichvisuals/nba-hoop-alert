namespace NBAHoopAlerts.Contracts.Scheduling;

public sealed class MatchesConfiguration
{
    public Dictionary<string, List<MatchInfo>> MatchesByTeam { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}