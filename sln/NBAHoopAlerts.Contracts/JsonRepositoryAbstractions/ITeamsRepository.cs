namespace NBAHoopAlerts.Contracts.JsonRepositoryAbstractions;

public interface ITeamsRepository
{
    IReadOnlyList<string> LoadTeams();
    bool AddTeam(string teamName);
    bool RemoveTeam(string teamName);
}