namespace NBAHoopAlerts.Cli.Workers;

internal sealed class ScheduleStoreInitializationService(
    IScheduleService scheduleService,
    TeamMatchStore<MatchInfo> matchStore,
    ILogger<ScheduleStoreInitializationService> logger) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            scheduleService.Initialize();

            int matchCount = matchStore.GetSnapshot().Values.Sum(matches => matches.Count);
            logger.LogInformation(
                "Restored {MatchCount} saved matches for {TeamCount} tracked teams.",
                matchCount,
                matchStore.GetTeamNames().Count);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to restore saved NBA matches.");
        }

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}