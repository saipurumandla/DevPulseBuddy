using System.Diagnostics;
using Microsoft.Win32;
using Serilog;

namespace DevPulseBuddy.Core.Infrastructure;

public static class StartupManager
{
    private const string RegKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
    private const string AppName = "DevPulseBuddy";

    public static bool IsStartupEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RegKey);
        return key?.GetValue(AppName) is not null;
    }

    public static void Enable()
    {
        var exePath = Process.GetCurrentProcess().MainModule?.FileName;
        if (exePath is null) return;

        using var key = Registry.CurrentUser.OpenSubKey(RegKey, writable: true);
        key?.SetValue(AppName, $"\"{exePath}\"");
        Log.Information("Start on login enabled");
    }

    public static void Disable()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RegKey, writable: true);
        key?.DeleteValue(AppName, throwOnMissingValue: false);
        Log.Information("Start on login disabled");
    }
}
