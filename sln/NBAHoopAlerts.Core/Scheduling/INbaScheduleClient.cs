namespace NBAHoopAlerts.Core.Scheduling;

public interface INbaScheduleClient
{
    Task<IReadOnlyList<MatchInfo>> GetScheduleAsync(IReadOnlyCollection<string> trackedTeams, CancellationToken cancellationToken);
}