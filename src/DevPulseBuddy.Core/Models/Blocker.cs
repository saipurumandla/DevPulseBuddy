namespace DevPulseBuddy.Core.Models;

public class Blocker
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int? TaskId { get; set; }
    public DateTime OpenedTs { get; set; }
    public string Text { get; set; } = "";
    public string Severity { get; set; } = "medium";
    public string Status { get; set; } = "open";
    public DateTime? ResolvedTs { get; set; }
}
