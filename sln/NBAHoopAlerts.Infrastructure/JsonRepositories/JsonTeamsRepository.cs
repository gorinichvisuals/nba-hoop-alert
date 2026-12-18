namespace NBAHoopAlerts.Infrastructure.JsonRepositories;

public sealed class JsonTeamsRepository : ITeamsRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly string _filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NBAHoopAlerts", "teams.json");

    public IReadOnlyList<string> LoadTeams() => Load().Teams.ToArray();

    public bool AddTeam(string teamName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(teamName);
        teamName = teamName.Trim();

        TeamsConfiguration configuration = Load();
        
        if (configuration.Teams.Contains(teamName, StringComparer.OrdinalIgnoreCase))
            return false;

        configuration = new TeamsConfiguration { Teams = [.. configuration.Teams, teamName] };
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        File.WriteAllText(_filePath, JsonSerializer.Serialize(configuration, JsonOptions));
        
        return true;
    }

    public bool RemoveTeam(string teamName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(teamName);
        teamName = teamName.Trim();

        TeamsConfiguration configuration = Load();
        int removedCount = configuration.Teams.RemoveAll(team =>
            string.Equals(team, teamName, StringComparison.OrdinalIgnoreCase));

        if (removedCount is 0)
            return false;

        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        File.WriteAllText(_filePath, JsonSerializer.Serialize(configuration, JsonOptions));
        return true;
    }

    private TeamsConfiguration Load()
    {
        if (!File.Exists(_filePath))
            return new TeamsConfiguration();

        string json = File.ReadAllText(_filePath);
        
        return JsonSerializer.Deserialize<TeamsConfiguration>(json, JsonOptions) ?? new TeamsConfiguration();
    }
}