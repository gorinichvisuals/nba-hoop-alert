namespace NBAHoopAlerts.Core.Services.Implementations;

public sealed class TeamRegistrationService<TMatch>(ITeamsRepository teamsRepository, TeamMatchStore<TMatch> teamMatchStore)
    where TMatch : notnull
{
    public bool AddTeam(string teamName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(teamName);

        bool added = teamsRepository.AddTeam(teamName);
        
        if (added)
            teamMatchStore.EnsureTeam(teamName);

        return added;
    }

    public bool RemoveTeam(string teamName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(teamName);

        bool removed = teamsRepository.RemoveTeam(teamName);
        
        if (removed)
            teamMatchStore.RemoveTeam(teamName);

        return removed;
    }
}