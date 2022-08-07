using System.Text;
using DevPulseBuddy.Core.Models;

namespace DevPulseBuddy.Core.Summaries;

public interface IStandupDataSource
{
    IEnumerable<TimeSession> GetYesterdaySessions();
    IEnumerable<TimeSession> GetTodaySessions();
    IEnumerable<ProjectTask> GetCompletedYesterday();
    IEnumerable<ProjectTask> GetActiveTasks();
    IEnumerable<Blocker> GetOpenBlockers();
    string GetProjectName(int projectId);
    string GetTaskTitle(int taskId);
}

public class StandupGenerator
{
    private readonly IStandupDataSource _data;

    public StandupGenerator(IStandupDataSource data)
    {
        _data = data;
    }

    public DailySummary Generate(DateTime day)
    {
        return new DailySummary
        {
            Day = day.Date,
            YesterdayMd = BuildYesterday(),
            TodayMd = BuildToday(),
            BlockersMd = BuildBlockers()
        };
    }

    private string BuildYesterday()
    {
        var sb = new StringBuilder();
        var completed = _data.GetCompletedYesterday().ToList();
        if (completed.Count == 0)
        {
            var sessions = _data.GetYesterdaySessions().ToList();
            if (sessions.Count == 0) return "- Nothing logged";
            foreach (var s in sessions)
            {
                var project = _data.GetProjectName(s.ProjectId);
                var mins = (s.DurationSeconds ?? 0) / 60;
                sb.AppendLine($"- Worked on {project} ({mins}m)");
            }
        }
        else
        {
            foreach (var task in completed)
                sb.AppendLine($"- Completed: {task.Title}");
        }
        return sb.ToString().TrimEnd();
    }

    private string BuildToday()
    {
        var sb = new StringBuilder();
        var active = _data.GetActiveTasks().ToList();
        if (active.Count == 0) return "- No tasks planned";
        foreach (var task in active)
            sb.AppendLine($"- {task.Title}");
        return sb.ToString().TrimEnd();
    }

    private string BuildBlockers()
    {
        var blockers = _data.GetOpenBlockers().ToList();
        if (blockers.Count == 0) return "- None";
        var sb = new StringBuilder();
        foreach (var b in blockers)
            sb.AppendLine($"- [{b.Severity.ToUpper()}] {b.Text}");
        return sb.ToString().TrimEnd();
    }
}
