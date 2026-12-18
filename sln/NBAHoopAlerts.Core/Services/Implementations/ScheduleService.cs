namespace NBAHoopAlerts.Core.Services.Implementations;

public sealed class ScheduleService(
    INbaScheduleClient scheduleClient,
    ITeamsRepository teamsRepository,
    IMatchesRepository matchesRepository,
    TeamMatchStore<MatchInfo> matchStore) : IScheduleService
{
    private readonly SemaphoreSlim _operationLock = new(1, 1);

    public void Initialize()
    {
        HashSet<string> configuredTeams = new(teamsRepository.LoadTeams(), StringComparer.OrdinalIgnoreCase);
        IReadOnlyDictionary<string, IReadOnlyList<MatchInfo>> cachedMatches = matchesRepository.LoadMatches();
        DateTimeOffset nowUtc = DateTimeOffset.UtcNow;
        bool cacheChanged = cachedMatches.Keys.Any(team => !configuredTeams.Contains(team));

        foreach (string team in matchStore.GetTeamNames())
            if (!configuredTeams.Contains(team))
                matchStore.RemoveTeam(team);

        foreach (string team in configuredTeams)
        {
            if (cachedMatches.TryGetValue(team, out IReadOnlyList<MatchInfo>? matches))
            {
                MatchInfo[] upcomingMatches = matches.Where(match => IsUpcoming(match, nowUtc)).ToArray();
                cacheChanged |= upcomingMatches.Length != matches.Count;
                matchStore.ReplaceTeamMatches(team, upcomingMatches);
            }
            else
                matchStore.EnsureTeam(team);
        }

        if (cacheChanged)
            matchesRepository.SaveMatches(matchStore.GetSnapshot());
    }

    public async Task<ScheduleRefreshResult> RefreshAsync(CancellationToken cancellationToken)
    {
        await _operationLock.WaitAsync(cancellationToken);
        try
        {
            RefreshTrackedTeams();
            IReadOnlyList<string> trackedTeams = matchStore.GetTeamNames();

            if (trackedTeams.Count is 0)
                return new ScheduleRefreshResult(0, 0);

            DateTimeOffset nowUtc = DateTimeOffset.UtcNow;
            int addedMatchCount = 0;
            IReadOnlyList<MatchInfo> schedule = await scheduleClient.GetScheduleAsync(trackedTeams, cancellationToken);

            foreach (string team in trackedTeams)
            {
                IReadOnlyList<MatchInfo> existingMatches = matchStore.GetTeamMatches(team);
                HashSet<long> existingMatchIds = existingMatches.Select(match => match.MatchId).ToHashSet();

                MatchInfo[] newMatches = schedule
                    .Where(match => (IsTeam(match.HomeTeam, team) || IsTeam(match.AwayTeam, team))
                                    && IsUpcoming(match, nowUtc)
                                    && existingMatchIds.Add(match.MatchId))
                    .ToArray();

                if (newMatches.Length > 0)
                {
                    matchStore.ReplaceTeamMatches(team, existingMatches.Concat(newMatches));
                    addedMatchCount += newMatches.Length;
                }
            }

            if (addedMatchCount > 0)
                matchesRepository.SaveMatches(matchStore.GetSnapshot());
            
            return new ScheduleRefreshResult(addedMatchCount, trackedTeams.Count);
        }
        finally
        {
            _operationLock.Release();
        }
    }

    public async Task<int> RemoveCompletedMatchesAsync(CancellationToken cancellationToken)
    {
        await _operationLock.WaitAsync(cancellationToken);
        
        try
        {
            DateTimeOffset nowUtc = DateTimeOffset.UtcNow;
            int removedCount = 0;

            foreach (string team in matchStore.GetTeamNames())
            {
                IReadOnlyList<MatchInfo> currentMatches = matchStore.GetTeamMatches(team);
                MatchInfo[] upcomingMatches = currentMatches.Where(match => IsUpcoming(match, nowUtc)).ToArray();
                removedCount += currentMatches.Count - upcomingMatches.Length;

                if (upcomingMatches.Length != currentMatches.Count)
                    matchStore.ReplaceTeamMatches(team, upcomingMatches);
            }

            if (removedCount > 0)
                matchesRepository.SaveMatches(matchStore.GetSnapshot());

            return removedCount;
        }
        finally
        {
            _operationLock.Release();
        }
    }

    private void RefreshTrackedTeams()
    {
        HashSet<string> configuredTeams = new(teamsRepository.LoadTeams(), StringComparer.OrdinalIgnoreCase);

        bool changed = matchStore.GetTeamNames()
            .Where(currentTeam => !configuredTeams.Contains(currentTeam))
            .Aggregate(false, (current, currentTeam) => current | matchStore.RemoveTeam(currentTeam));

        changed = configuredTeams.Aggregate(changed, (current, team) => current | matchStore.EnsureTeam(team));

        if (changed)
            matchesRepository.SaveMatches(matchStore.GetSnapshot());
    }

    private static bool IsUpcoming(MatchInfo match, DateTimeOffset nowUtc) =>
        match.StartsAtUtc is { } startsAtUtc && startsAtUtc > nowUtc;

    private static bool IsTeam(string scheduleName, string trackedName) =>
        string.Equals(scheduleName, trackedName, StringComparison.OrdinalIgnoreCase);
}