namespace DevPulseBuddy.Core.Models;

public class Note
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int? TaskId { get; set; }
    public int? SessionId { get; set; }
    public DateTime Ts { get; set; }
    public string Body { get; set; } = "";
    public string? MeetingTag { get; set; }
}
