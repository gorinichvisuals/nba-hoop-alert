namespace NBAHoopAlerts.Core.Scheduling;

public interface IScheduleService
{
    void Initialize();
    Task<ScheduleRefreshResult> RefreshAsync(CancellationToken cancellationToken);
    Task<int> RemoveCompletedMatchesAsync(CancellationToken cancellationToken);
}