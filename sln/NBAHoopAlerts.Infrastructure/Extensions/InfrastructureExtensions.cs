namespace NBAHoopAlerts.Infrastructure.Extensions;

public static class InfrastructureExtensions
{
    public static void AddNbaHoopInfrastructure(this IServiceCollection services, string apiBaseUrl, string apiKey, int requestTimeoutSeconds)
    {
        services.AddSingleton<ITeamsRepository, JsonTeamsRepository>();
        services.AddSingleton<IMatchesRepository, JsonMatchesRepository>();
        services.AddSingleton(_ => CreateNbaHttpClient(apiBaseUrl, apiKey, requestTimeoutSeconds));
        services.AddSingleton<INbaScheduleClient, NbaScheduleClient>();
    }

    private static HttpClient CreateNbaHttpClient(string apiBaseUrl, string apiKey, int requestTimeoutSeconds)
    {
        SocketsHttpHandler handler = new()
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(10)
        };

        HttpClient client = new(handler)
        {
            BaseAddress = new Uri(apiBaseUrl, UriKind.Absolute),
            Timeout = TimeSpan.FromSeconds(requestTimeoutSeconds)
        };

        client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", apiKey);

        return client;
    }
}