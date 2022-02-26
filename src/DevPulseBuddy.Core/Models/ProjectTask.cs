namespace DevPulseBuddy.Core.Models;

public class ProjectTask
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Title { get; set; } = "";
    public string State { get; set; } = "active";
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
