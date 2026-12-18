using NBAHoopAlerts.Contracts.JsonRepositoryAbstractions;

namespace NBAHoopAlerts.Infrastructure.JsonRepositories;

public sealed class JsonMatchesRepository : IMatchesRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly string _filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NBAHoopAlerts", "matches.json");

    public IReadOnlyDictionary<string, IReadOnlyList<MatchInfo>> LoadMatches()
    {
        if (!File.Exists(_filePath))
            return new Dictionary<string, IReadOnlyList<MatchInfo>>(StringComparer.OrdinalIgnoreCase);

        string json = File.ReadAllText(_filePath);
        MatchesConfiguration configuration = JsonSerializer.Deserialize<MatchesConfiguration>(json, JsonOptions)
                                             ?? new MatchesConfiguration();

        return configuration.MatchesByTeam.ToDictionary(
            entry => entry.Key,
            entry => (IReadOnlyList<MatchInfo>)entry.Value.ToArray(),
            StringComparer.OrdinalIgnoreCase);
    }

    public void SaveMatches(IReadOnlyDictionary<string, IReadOnlyList<MatchInfo>> matchesByTeam)
    {
        ArgumentNullException.ThrowIfNull(matchesByTeam);

        MatchesConfiguration configuration = new()
        {
            MatchesByTeam = matchesByTeam.ToDictionary(
                entry => entry.Key,
                entry => entry.Value.ToList(),
                StringComparer.OrdinalIgnoreCase)
        };

        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        File.WriteAllText(_filePath, JsonSerializer.Serialize(configuration, JsonOptions));
    }
}