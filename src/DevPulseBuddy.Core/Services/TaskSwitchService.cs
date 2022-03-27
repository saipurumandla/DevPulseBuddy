namespace DevPulseBuddy.Core.Services;

public class TaskSwitchService
{
    private readonly TimerService _timerService;

    public TaskSwitchService(TimerService timerService)
    {
        _timerService = timerService;
    }

    public void SwitchTo(int projectId, int? taskId = null)
    {
        if (_timerService.IsRunning)
            _timerService.Stop();
        _timerService.Start(projectId, taskId, source: "switch");
    }
}
