using Dapper;
using DevPulseBuddy.Core.Summaries;
using Microsoft.Data.Sqlite;

namespace DevPulseBuddy.Data.Repositories;

public class DbWeeklyReportDataSource : IWeeklyReportDataSource
{
    private readonly string _cs;

    public DbWeeklyReportDataSource(string connectionString)
    {
        _cs = connectionString;
    }

    public IEnumerable<(int ProjectId, string ProjectName, int DurationSeconds)> GetWeekSessions(DateTime weekStart, DateTime weekEnd)
    {
        using var conn = new SqliteConnection(_cs);
        var rows = conn.Query<dynamic>(
            @"SELECT ts.project_id, p.name AS project_name, COALESCE(ts.duration_seconds, 0) AS duration_seconds
              FROM time_sessions ts
              JOIN projects p ON p.id = ts.project_id
              WHERE ts.start_ts >= @start AND ts.start_ts < @end AND ts.end_ts IS NOT NULL",
            new { start = weekStart.ToString("O"), end = weekEnd.ToString("O") });

        return rows.Select(r => ((int)r.project_id, (string)r.project_name, (int)r.duration_seconds));
    }
}
