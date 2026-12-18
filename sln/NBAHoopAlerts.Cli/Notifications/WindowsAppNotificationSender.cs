namespace NBAHoopAlerts.Cli.Notifications;

internal sealed class WindowsAppNotificationSender : IMatchNotificationSender
{
    public void Send(MatchInfo match)
    {
        DateTimeOffset localStartTime = match.StartsAtUtc!.Value.ToLocalTime();
        string title = $"NBA: {match.AwayTeam} vs {match.HomeTeam}";
        string message = localStartTime.ToString("ddd, dd MMM · HH:mm", CultureInfo.CurrentCulture);
        string logoPath = Path.Combine(AppContext.BaseDirectory, "Assets", "nba-notification-logo.png");

        AppNotification notification = new AppNotificationBuilder()
            .AddText(title)
            .AddText(message)
            .SetAppLogoOverride(new Uri(logoPath))
            .BuildNotification();

        AppNotificationManager.Default.Show(notification);
    }
}