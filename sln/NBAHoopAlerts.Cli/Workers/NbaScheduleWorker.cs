namespace NBAHoopAlerts.Cli.Workers;

internal sealed class NbaScheduleWorker(
    IScheduleService scheduleService,
    IOptions<NbaScheduleOptions> options,
    ILogger<NbaScheduleWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            scheduleService.Initialize();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to restore saved NBA matches.");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                ScheduleRefreshResult result = await scheduleService.RefreshAsync(stoppingToken);

                if (result.TrackedTeamCount is 0)
                {
                    logger.LogInformation("No tracked teams. Skipping NBA schedule request.");
                }
                else
                {
                    logger.LogInformation("Added {GameCount} new NBA games for {TeamCount} tracked teams.", result.GameCount, result.TrackedTeamCount);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to refresh NBA schedule.");
            }

            await Task.Delay(TimeSpan.FromHours(options.Value.RefreshIntervalHours), stoppingToken);
        }
    }
}