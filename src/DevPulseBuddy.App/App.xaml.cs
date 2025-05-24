using System.IO;
using System.Windows;
using System.Windows.Threading;
using DevPulseBuddy.App.Onboarding;
using DevPulseBuddy.App.Services;
using Serilog;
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

        ThemeManager.Apply();
        LoggingBootstrap.Configure();
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        DatabaseBootstrap.Initialize();

        var cs = DatabaseBootstrap.GetConnectionString();
        var sessionRepo = new TimeSessionRepository(cs);
        _timerService = new TimerService(sessionRepo);

        var overlay = new OverlayWindow(_timerService);
        _trayManager = new TrayManager(overlay, _timerService);
        overlay.Show();

        overlay.Loaded += (_, _) =>
        {
            _hotkeyManager = HotkeyManager.Attach(overlay, OpenQuickCapture);
        };

        overlay.KeyDown += (_, ke) =>
        {
            if (ke.Key == System.Windows.Input.Key.P &&
                (System.Windows.Input.Keyboard.Modifiers & System.Windows.Input.ModifierKeys.Control) != 0)
            {
                new CommandPaletteWindow(_timerService!).Show();
                ke.Handled = true;
            }
        };

        _reminders = new ReminderScheduler(
            onStandup: () => new StandupView().Show(),
            onEod: () => new EndOfDaySummaryView(_timerService!).Show());
        _reminders.Start();

        ShowWelcomeIfFirstRun();
    }

    private static void ShowWelcomeIfFirstRun()
    {
        var repo = new SettingsRepository();
        var settings = repo.Load();
        if (!settings.HasShownWelcome)
        {
            settings.HasShownWelcome = true;
            repo.Save(settings);
            new WelcomeWindow().Show();
        }
    }

    private void OpenQuickCapture()
    {
        if (_timerService is null) return;
        var w = new QuickCaptureWindow(_timerService);
        w.Show();
        w.Activate();
    }

    private static void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Log.Fatal(e.Exception, "Unhandled exception on UI thread");

        var crashDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "DevPulseBuddy", "crashes");
        Directory.CreateDirectory(crashDir);
        var crashFile = Path.Combine(crashDir, $"crash-{DateTime.Now:yyyyMMdd-HHmmss}.txt");
        File.WriteAllText(crashFile, $"{DateTime.Now:O}\n{e.Exception}");

        MessageBox.Show(
            $"An unexpected error occurred. DevPulse Buddy will close.\n\nCrash log saved to:\n{crashFile}",
            "DevPulse Buddy — Unexpected Error",
            MessageBoxButton.OK,
            MessageBoxImage.Error);

        e.Handled = true;
        Current.Shutdown(1);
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
