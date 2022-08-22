using Dapper;
using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Core.Summaries;
using Microsoft.Data.Sqlite;

namespace DevPulseBuddy.Data.Repositories;

public class DbStandupDataSource : IStandupDataSource
{
    private readonly string _cs;

    public DbStandupDataSource(string connectionString)
    {
        _cs = connectionString;
    }

    public IEnumerable<TimeSession> GetYesterdaySessions()
    {
        var yesterday = DateTime.UtcNow.Date.AddDays(-1).ToString("yyyy-MM-dd");
        using var conn = new SqliteConnection(_cs);
        var rows = conn.Query<dynamic>(
            "SELECT id, project_id, task_id, start_ts, end_ts, duration_seconds, source FROM time_sessions WHERE start_ts LIKE @yesterday || '%' AND end_ts IS NOT NULL",
            new { yesterday });
        return rows.Select(MapSession).ToList();
    }

    public IEnumerable<TimeSession> GetTodaySessions()
    {
        var today = DateTime.UtcNow.Date.ToString("yyyy-MM-dd");
        using var conn = new SqliteConnection(_cs);
        var rows = conn.Query<dynamic>(
            "SELECT id, project_id, task_id, start_ts, end_ts, duration_seconds, source FROM time_sessions WHERE start_ts LIKE @today || '%' AND end_ts IS NOT NULL",
            new { today });
        return rows.Select(MapSession).ToList();
    }

    public IEnumerable<ProjectTask> GetCompletedYesterday()
    {
        var start = DateTime.UtcNow.Date.AddDays(-1).ToString("O");
        var end = DateTime.UtcNow.Date.ToString("O");
        using var conn = new SqliteConnection(_cs);
        return conn.Query<ProjectTask>(
            "SELECT id, project_id AS ProjectId, title AS Title, state, created_at AS CreatedAt, completed_at AS CompletedAt FROM tasks WHERE state = 'completed' AND completed_at >= @start AND completed_at < @end",
            new { start, end }).ToList();
    }

    public IEnumerable<ProjectTask> GetActiveTasks()
    {
        using var conn = new SqliteConnection(_cs);
        return conn.Query<ProjectTask>(
            "SELECT id, project_id AS ProjectId, title AS Title, state, created_at AS CreatedAt FROM tasks WHERE state = 'active' ORDER BY created_at").ToList();
    }

    public IEnumerable<Blocker> GetOpenBlockers()
    {
        using var conn = new SqliteConnection(_cs);
        return conn.Query<Blocker>(
            "SELECT id, project_id AS ProjectId, task_id AS TaskId, opened_ts AS OpenedTs, text, severity, status, resolved_ts AS ResolvedTs FROM blockers WHERE status = 'open' ORDER BY severity DESC").ToList();
    }

    public string GetProjectName(int projectId)
    {
        using var conn = new SqliteConnection(_cs);
        return conn.ExecuteScalar<string>("SELECT name FROM projects WHERE id = @projectId", new { projectId }) ?? $"Project {projectId}";
    }

    public string GetTaskTitle(int taskId)
    {
        using var conn = new SqliteConnection(_cs);
        return conn.ExecuteScalar<string>("SELECT title FROM tasks WHERE id = @taskId", new { taskId }) ?? $"Task {taskId}";
    }

    private static TimeSession MapSession(dynamic r)
    {
        DateTime.TryParse((string)r.start_ts, out var start);
        return new TimeSession
        {
            Id = (int)r.id,
            ProjectId = (int)r.project_id,
            TaskId = r.task_id is null ? null : (int?)r.task_id,
            StartTs = start,
            DurationSeconds = r.duration_seconds is null ? null : (int?)r.duration_seconds,
            Source = (string)r.source
        };
    }
}
