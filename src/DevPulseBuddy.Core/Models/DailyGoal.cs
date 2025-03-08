namespace DevPulseBuddy.Core.Models;

public class DailyGoal
{
    public int Id { get; set; }
    public DateTime Day { get; set; }
    public double GoalHours { get; set; } = 8.0;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}
