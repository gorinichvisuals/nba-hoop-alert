namespace NBAHoopAlerts.Core.Notifications;

public interface IMatchNotificationSender
{
    void Send(MatchInfo match);
}