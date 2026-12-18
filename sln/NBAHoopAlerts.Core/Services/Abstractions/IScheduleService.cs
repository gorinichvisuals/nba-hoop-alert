namespace NBAHoopAlerts.Core.Services.Abstractions;

public interface IScheduleService
{
    void Initialize();
    Task<ScheduleRefreshResult> RefreshAsync(CancellationToken cancellationToken);
    Task<int> RemoveCompletedMatchesAsync(CancellationToken cancellationToken);
}