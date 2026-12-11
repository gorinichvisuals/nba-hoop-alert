namespace NBAHoopAlerts.Core.Teams;

public sealed class TeamStoreBootstrapper<TMatch>(ITeamsRepository teamsRepository, TeamMatchStore<TMatch> teamMatchStore)
    where TMatch : notnull
{
    public void Initialize()
    {
        foreach (string team in teamsRepository.LoadTeams())
            teamMatchStore.EnsureTeam(team);
    }
}