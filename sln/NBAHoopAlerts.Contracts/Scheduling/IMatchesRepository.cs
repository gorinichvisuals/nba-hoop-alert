namespace NBAHoopAlerts.Contracts.Scheduling;

public interface IMatchesRepository
{
    IReadOnlyDictionary<string, IReadOnlyList<MatchInfo>> LoadMatches();
    void SaveMatches(IReadOnlyDictionary<string, IReadOnlyList<MatchInfo>> matchesByTeam);
}