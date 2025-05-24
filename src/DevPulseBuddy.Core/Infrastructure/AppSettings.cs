namespace DevPulseBuddy.Core.Infrastructure;

public class AppSettings
{
    public string StandupTime { get; set; } = "09:30";
    public string EodTime { get; set; } = "17:00";
    public bool StartOnLogin { get; set; }
    public bool MinimizeToTrayOnClose { get; set; } = true;
    public string HotkeyModifiers { get; set; } = "Ctrl+Shift";
    public string HotkeyKey { get; set; } = "Space";
    public string DefaultStandupStyle { get; set; } = "Concise";
    public string SlackWebhookUrl { get; set; } = "";
    public bool HasShownWelcome { get; set; }
}
