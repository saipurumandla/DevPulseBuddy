namespace DevPulseBuddy.Core.Services;

public interface IDailyTotalRepository
{
    int GetTodayTotalSeconds();
}

public class DailyTotalService
{
    private readonly IDailyTotalRepository _repo;
    private readonly TimerService _timerService;

    public DailyTotalService(IDailyTotalRepository repo, TimerService timerService)
    {
        _repo = repo;
        _timerService = timerService;
    }

    public TimeSpan GetTodayTotal()
    {
        var completed = _repo.GetTodayTotalSeconds();
        var active = _timerService.GetElapsed();
        return TimeSpan.FromSeconds(completed) + active;
    }

    public string FormatTodayTotal()
    {
        var total = GetTodayTotal();
        return total.TotalHours >= 1
            ? $"{(int)total.TotalHours}h {total.Minutes}m"
            : $"{total.Minutes}m {total.Seconds}s";
    }
}
