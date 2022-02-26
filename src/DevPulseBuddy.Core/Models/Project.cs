namespace DevPulseBuddy.Core.Models;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Color { get; set; } = "#4A90E2";
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; }
}
