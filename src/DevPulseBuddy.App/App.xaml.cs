using System.Windows;
using DevPulseBuddy.App.Services;
using DevPulseBuddy.App.Views;
using DevPulseBuddy.Data;

namespace DevPulseBuddy.App;

public partial class App : Application
{
    private TrayManager? _trayManager;
    private HotkeyManager? _hotkeyManager;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        DatabaseBootstrap.Initialize();

        var overlay = new OverlayWindow();
        _trayManager = new TrayManager(overlay);
        overlay.Show();

        overlay.Loaded += (_, _) =>
        {
            _hotkeyManager = HotkeyManager.Attach(overlay, () => ShowOverlay(overlay));
        };
    }

    private static void ShowOverlay(OverlayWindow overlay)
    {
        overlay.Show();
        overlay.WindowState = WindowState.Normal;
        overlay.Activate();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _hotkeyManager?.Dispose();
        _trayManager?.Dispose();
        base.OnExit(e);
    }
}
