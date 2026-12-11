namespace NBAHoopAlerts.Contracts.Teams;

public interface ITeamsRepository
{
    IReadOnlyList<string> LoadTeams();
    bool AddTeam(string teamName);
    bool RemoveTeam(string teamName);
}