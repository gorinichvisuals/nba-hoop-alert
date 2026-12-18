namespace NBAHoopAlerts.Cli.Workers;

internal sealed class MatchCleanupWorker(
    IScheduleService scheduleService,
    IOptions<NbaScheduleOptions> options,
    ILogger<MatchCleanupWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(TimeSpan.FromHours(options.Value.MatchCleanupIntervalHours), stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                int removedCount = await scheduleService.RemoveCompletedMatchesAsync(stoppingToken);
                
                logger.LogInformation("Removed {RemovedCount} completed or undated matches.", removedCount);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to remove completed matches.");
            }

            await Task.Delay(TimeSpan.FromHours(options.Value.MatchCleanupIntervalHours), stoppingToken);
        }
    }
}