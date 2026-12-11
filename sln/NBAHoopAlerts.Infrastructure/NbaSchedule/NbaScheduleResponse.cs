namespace NBAHoopAlerts.Infrastructure.NbaSchedule;

internal sealed class BallDontLieGamesResponse
{
    [JsonPropertyName("data")]
    public List<BallDontLieGame>? Data { get; set; }
}

internal sealed class BallDontLieTeamsResponse
{
    [JsonPropertyName("data")]
    public List<BallDontLieTeam>? Data { get; set; }
}

internal sealed class BallDontLieGame
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("datetime")]
    public DateTimeOffset? DateTime { get; set; }

    [JsonPropertyName("home_team")]
    public BallDontLieTeam? HomeTeam { get; set; }

    [JsonPropertyName("visitor_team")]
    public BallDontLieTeam? VisitorTeam { get; set; }
}

internal sealed class BallDontLieTeam
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("full_name")]
    public string? FullName { get; set; }
}