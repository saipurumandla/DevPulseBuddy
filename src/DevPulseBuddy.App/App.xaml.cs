using System.Windows;
using DevPulseBuddy.App.Services;
using DevPulseBuddy.App.Views;
using DevPulseBuddy.Data;

namespace DevPulseBuddy.App;

public partial class App : Application
{
    private TrayManager? _trayManager;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        DatabaseBootstrap.Initialize();

        var overlay = new OverlayWindow();
        _trayManager = new TrayManager(overlay);
        overlay.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _trayManager?.Dispose();
        base.OnExit(e);
    }
}
