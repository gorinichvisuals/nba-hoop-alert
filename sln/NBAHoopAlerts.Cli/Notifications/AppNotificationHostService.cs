namespace NBAHoopAlerts.Cli.Notifications;

internal sealed class AppNotificationHostService(ILogger<AppNotificationHostService> logger) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        AppNotificationManager.Default.Register();
        logger.LogInformation("Windows app notifications are registered.");
        
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        AppNotificationManager.Default.Unregister();
        
        return Task.CompletedTask;
    }
}