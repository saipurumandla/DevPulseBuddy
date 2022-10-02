using System.IO;
using Serilog;
using Serilog.Events;

namespace DevPulseBuddy.Core.Infrastructure;

public static class LoggingBootstrap
{
    public static void Configure()
    {
        var logDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "DevPulseBuddy",
            "logs");
        Directory.CreateDirectory(logDir);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .WriteTo.File(
                path: Path.Combine(logDir, "devpulse-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 14,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();

        Log.Information("DevPulse Buddy starting up");
    }

    public static void CloseAndFlush()
    {
        Log.CloseAndFlush();
    }
}
