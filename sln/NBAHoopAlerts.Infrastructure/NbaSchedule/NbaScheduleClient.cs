namespace NBAHoopAlerts.Infrastructure.NbaSchedule;

public sealed class NbaScheduleClient(HttpClient httpClient) : INbaScheduleClient
{
    public async Task<IReadOnlyList<MatchInfo>> GetScheduleAsync(IReadOnlyCollection<string> trackedTeams, CancellationToken cancellationToken)
    {
        if (trackedTeams.Count is 0)
            return [];

        BallDontLieTeamsResponse teamsResponse = await GetAsync<BallDontLieTeamsResponse>("teams", cancellationToken);
        
        IReadOnlyList<BallDontLieTeam> allTeams = teamsResponse.Data ?? throw new InvalidDataException("The BALLDONTLIE teams response did not contain a data array.");

        HashSet<string> trackedTeamNames = new(trackedTeams, StringComparer.OrdinalIgnoreCase);
        BallDontLieTeam[] selectedTeams = allTeams
            .Where(team => !string.IsNullOrWhiteSpace(team.FullName) && trackedTeamNames.Contains(team.FullName))
            .ToArray();

        string[] unmatchedTeamNames = trackedTeams
            .Where(teamName => !selectedTeams.Any(team =>
                string.Equals(team.FullName, teamName, StringComparison.OrdinalIgnoreCase)))
            .ToArray();

        if (unmatchedTeamNames.Length > 0)
            throw new InvalidOperationException($"Could not find tracked team name(s) in BALLDONTLIE full_name: {string.Join(", ", unmatchedTeamNames)}.");

        string teamIdParameters = string.Join("&", selectedTeams.Select(team => $"team_ids%5B%5D={team.Id}"));
        
        DateTime startDate = DateTime.UtcNow.Date;
        DateTime endDate = startDate.AddDays(365);
        string requestUri = $"games?{teamIdParameters}&per_page=100&start_date={startDate:yyyy-MM-dd}&end_date={endDate:yyyy-MM-dd}";
        
        BallDontLieGamesResponse response = await GetAsync<BallDontLieGamesResponse>(requestUri, cancellationToken);

        return (response.Data ?? throw new InvalidDataException("The BALLDONTLIE games response did not contain a data array."))
            .Where(game => game.HomeTeam is not null && game.VisitorTeam is not null)
            .Select(game => new MatchInfo(
                game.Id,
                game.HomeTeam!.FullName ?? string.Empty,
                game.VisitorTeam!.FullName ?? string.Empty,
                game.DateTime?.ToUniversalTime()))
            .Where(game => !string.IsNullOrWhiteSpace(game.HomeTeam)
                           && !string.IsNullOrWhiteSpace(game.AwayTeam))
            .ToArray();
    }

    private async Task<TResponse> GetAsync<TResponse>(string relativeUrl, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await httpClient.GetAsync(relativeUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<TResponse>(cancellationToken: cancellationToken) ?? throw new InvalidDataException("The BALLDONTLIE response was empty.");
        
        string responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        const int maxErrorBodyLength = 1000;

        if (responseBody.Length > maxErrorBodyLength)
            responseBody = responseBody[..maxErrorBodyLength];

        throw new HttpRequestException(
            $"BALLDONTLIE request to '{response.RequestMessage?.RequestUri}' failed with " +
            $"HTTP {(int)response.StatusCode} ({response.StatusCode}). Response: {responseBody}",
            inner: null,
            statusCode: response.StatusCode);
    }
}