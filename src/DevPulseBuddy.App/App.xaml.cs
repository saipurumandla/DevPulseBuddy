using System.Windows;
using DevPulseBuddy.App.Services;
using DevPulseBuddy.App.Views;
using DevPulseBuddy.App.Views.Standup;
using DevPulseBuddy.Core.Infrastructure;
using DevPulseBuddy.Core.Services;
using DevPulseBuddy.Core.Summaries;
using DevPulseBuddy.Data;
using DevPulseBuddy.Data.Repositories;

namespace DevPulseBuddy.App;

public partial class App : Application
{
    private TrayManager? _trayManager;
    private HotkeyManager? _hotkeyManager;
    private TimerService? _timerService;
    private ReminderScheduler? _reminders;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        LoggingBootstrap.Configure();
        DatabaseBootstrap.Initialize();

        var sessionRepo = new TimeSessionRepository(DatabaseBootstrap.GetConnectionString());
        _timerService = new TimerService(sessionRepo);

        var overlay = new OverlayWindow(_timerService);
        _trayManager = new TrayManager(overlay, _timerService);
        overlay.Show();

        overlay.Loaded += (_, _) =>
        {
            _hotkeyManager = HotkeyManager.Attach(overlay, OpenQuickCapture);
        };

        _reminders = new ReminderScheduler(
            onStandup: () => new StandupView().Show(),
            onEod: () => new EndOfDaySummaryView(_timerService!).Show());
        _reminders.Start();
    }

    private void OpenQuickCapture()
    {
        if (_timerService is null) return;
        var w = new QuickCaptureWindow(_timerService);
        w.Show();
        w.Activate();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _reminders?.Dispose();
        _hotkeyManager?.Dispose();
        _trayManager?.Dispose();
        LoggingBootstrap.CloseAndFlush();
        base.OnExit(e);
    }
}
