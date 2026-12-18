namespace NBAHoopAlerts.Cli.Workers;

internal sealed class MatchNotificationWorker(
    IMatchNotificationService notificationService,
    IMatchNotificationSender notificationSender,
    IOptions<MatchNotificationOptions> options,
    ILogger<MatchNotificationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        bool isFirstRun = true;

        while (!stoppingToken.IsCancellationRequested)
        {
            bool isStartupCatchUp = isFirstRun && HasNotificationTimePassedToday(options.Value.NotificationTime);
            TimeSpan delay = isStartupCatchUp
                ? TimeSpan.FromMinutes(options.Value.StartupCatchUpDelayMinutes)
                : GetDelayUntilNextNotification(options.Value.NotificationTime);
            
            isFirstRun = false;

            if (delay > TimeSpan.Zero)
            {
                if (isStartupCatchUp)
                    logger.LogInformation("Checking for missed match notifications after a startup delay of {Delay}.", delay);
                else
                    logger.LogInformation("Next match notification check is in {Delay}.", delay);

                try
                {
                    await Task.Delay(delay, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
            }
            else
                logger.LogInformation("The notification time has passed today. Checking upcoming NBA games now.");

            DateTimeOffset nowUtc = DateTimeOffset.UtcNow;

            try
            {
                TimeSpan notificationWindow = TimeSpan.FromHours(options.Value.NotificationWindowHours);
                IReadOnlyList<MatchInfo> matches = notificationService.GetUpcomingMatches(nowUtc, notificationWindow);

                if (matches.Count is 0)
                {
                    logger.LogInformation("No NBA games are starting in the next {WindowHours} hours.", options.Value.NotificationWindowHours);
                    
                    continue;
                }

                foreach (MatchInfo match in matches)
                {
                    try
                    {
                        notificationSender.Send(match);
                        
                        logger.LogInformation("Sent match notification for {AwayTeam} at {HomeTeam}.", match.AwayTeam, match.HomeTeam);
                    }
                    catch (Exception exception)
                    {
                        logger.LogError(exception, "Failed to send notification for match {MatchId}.", match.MatchId);
                    }
                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to check upcoming matches for notifications.");
            }
        }
    }

    private static TimeSpan GetDelayUntilNextNotification(TimeOnly notificationTime)
    {
        TimeZoneInfo localTimeZone = TimeZoneInfo.Local;
        DateTimeOffset nowLocal = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, localTimeZone);
        DateTime nextLocalRun = DateTime.SpecifyKind(nowLocal.Date.Add(notificationTime.ToTimeSpan()), DateTimeKind.Unspecified);

        if (nextLocalRun <= nowLocal.DateTime)
            nextLocalRun = nextLocalRun.AddDays(1);

        DateTimeOffset nextRun = new(nextLocalRun, localTimeZone.GetUtcOffset(nextLocalRun));
        
        return nextRun - DateTimeOffset.UtcNow;
    }

    private static bool HasNotificationTimePassedToday(TimeOnly notificationTime)
    {
        DateTimeOffset nowLocal = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, TimeZoneInfo.Local);
        
        return TimeOnly.FromDateTime(nowLocal.DateTime) >= notificationTime;
    }
}