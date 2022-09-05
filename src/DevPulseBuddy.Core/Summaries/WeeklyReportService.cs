using DevPulseBuddy.Core.Models;

namespace DevPulseBuddy.Core.Summaries;

public class WeeklyProjectSummary
{
    public string ProjectName { get; init; } = "";
    public int TotalSeconds { get; init; }
    public int SessionCount { get; init; }

    public string TotalLabel
    {
        get
        {
            var t = TimeSpan.FromSeconds(TotalSeconds);
            return t.TotalHours >= 1 ? $"{(int)t.TotalHours}h {t.Minutes}m" : $"{t.Minutes}m";
        }
    }
}

public interface IWeeklyReportDataSource
{
    IEnumerable<(int ProjectId, string ProjectName, int DurationSeconds)> GetWeekSessions(DateTime weekStart, DateTime weekEnd);
}

public class WeeklyReportService
{
    private readonly IWeeklyReportDataSource _data;

    public WeeklyReportService(IWeeklyReportDataSource data)
    {
        _data = data;
    }

    public IReadOnlyList<WeeklyProjectSummary> BuildReport(DateTime weekStart)
    {
        var weekEnd = weekStart.AddDays(7);
        var sessions = _data.GetWeekSessions(weekStart.Date, weekEnd.Date).ToList();

        return sessions
            .GroupBy(s => s.ProjectId)
            .Select(g => new WeeklyProjectSummary
            {
                ProjectName = g.First().ProjectName,
                TotalSeconds = g.Sum(s => s.DurationSeconds),
                SessionCount = g.Count()
            })
            .OrderByDescending(p => p.TotalSeconds)
            .ToList();
    }
}
