namespace DevPulseBuddy.Core.Models;

public class TimeSession
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int? TaskId { get; set; }
    public DateTime StartTs { get; set; }
    public DateTime? EndTs { get; set; }
    public int? DurationSeconds { get; set; }
    public string Source { get; set; } = "manual";
    public string? Tags { get; set; }
}
