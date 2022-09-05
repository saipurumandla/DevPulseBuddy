using System.Windows.Threading;

namespace DevPulseBuddy.Core.Summaries;

public class ReminderScheduler : IDisposable
{
    private readonly DispatcherTimer _timer;
    private TimeSpan _standupTime = new(9, 30, 0);
    private TimeSpan _eodTime = new(17, 0, 0);
    private Action? _onStandup;
    private Action? _onEod;

    public ReminderScheduler(Action onStandup, Action onEod)
    {
        _onStandup = onStandup;
        _onEod = onEod;

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(1) };
        _timer.Tick += Check;
    }

    public void Configure(TimeSpan standupTime, TimeSpan eodTime)
    {
        _standupTime = standupTime;
        _eodTime = eodTime;
    }

    public void Start() => _timer.Start();
    public void Stop() => _timer.Stop();

    private void Check(object? sender, EventArgs e)
    {
        var now = DateTime.Now.TimeOfDay;
        var nowMinute = new TimeSpan(now.Hours, now.Minutes, 0);

        if (nowMinute == _standupTime) _onStandup?.Invoke();
        if (nowMinute == _eodTime) _onEod?.Invoke();
    }

    public void Dispose()
    {
        _timer.Stop();
        _onStandup = null;
        _onEod = null;
    }
}
