namespace DevPulseBuddy.Core.Models;

public class DailySummary
{
    public int Id { get; set; }
    public DateTime Day { get; set; }
    public string YesterdayMd { get; set; } = "";
    public string TodayMd { get; set; } = "";
    public string BlockersMd { get; set; } = "";
    public DateTime GeneratedTs { get; set; }
}
