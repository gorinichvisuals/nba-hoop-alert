namespace NBAHoopAlerts.Contracts.Scheduling;

public sealed class TeamMatchStore<TMatch> where TMatch : notnull
{
    private readonly ConcurrentDictionary<string, List<TMatch>> _matchesByTeam = new(StringComparer.OrdinalIgnoreCase);

    public bool EnsureTeam(string team)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(team);
        
        return _matchesByTeam.TryAdd(team.Trim(), []);
    }

    public bool RemoveTeam(string team)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(team);
        return _matchesByTeam.TryRemove(team.Trim(), out _);
    }
    
    public void ReplaceTeamMatches(string team, IEnumerable<TMatch> matches)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(team);
        ArgumentNullException.ThrowIfNull(matches);

        _matchesByTeam[team.Trim()] = [.. matches];
    }
    
    public IReadOnlyList<TMatch> GetTeamMatches(string team)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(team);

        return _matchesByTeam.TryGetValue(team, out List<TMatch>? matches)
            ? matches.ToArray()
            : Array.Empty<TMatch>();
    }

    public IReadOnlyList<string> GetTeamNames() => _matchesByTeam.Keys.ToArray();

    public IReadOnlyDictionary<string, IReadOnlyList<TMatch>> GetSnapshot() =>
        _matchesByTeam.ToDictionary(
            entry => entry.Key,
            entry => (IReadOnlyList<TMatch>)entry.Value.ToArray(),
            StringComparer.OrdinalIgnoreCase);
}