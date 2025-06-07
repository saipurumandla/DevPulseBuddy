using Dapper;
using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Core.Services;
using Microsoft.Data.Sqlite;

namespace DevPulseBuddy.Data.Repositories;

public class TimeSessionRepository : ISessionRepository, IDailyTotalRepository
{
    private readonly string _connectionString;

    public TimeSessionRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public int OpenSession(TimeSession session)
    {
        session.StartTs = DateTime.UtcNow;
        using var conn = new SqliteConnection(_connectionString);
        return conn.ExecuteScalar<int>(
            @"INSERT INTO time_sessions (project_id, task_id, start_ts, source, tags)
              VALUES (@ProjectId, @TaskId, @StartTs, @Source, @Tags);
              SELECT last_insert_rowid();",
            new { session.ProjectId, session.TaskId, StartTs = session.StartTs.ToString("O"), session.Source, session.Tags });
    }

    public void CloseSession(int id, int? effectiveDurationSeconds = null)
    {
        var endTs = DateTime.UtcNow;
        using var conn = new SqliteConnection(_connectionString);

        int durationSeconds;
        if (effectiveDurationSeconds.HasValue)
        {
            durationSeconds = effectiveDurationSeconds.Value;
        }
        else
        {
            var startStr = conn.ExecuteScalar<string>(
                "SELECT start_ts FROM time_sessions WHERE id = @id", new { id });
            durationSeconds = 0;
            if (startStr is not null && DateTime.TryParse(startStr, out var startTs))
                durationSeconds = (int)(endTs - startTs).TotalSeconds;
        }

        conn.Execute(
            "UPDATE time_sessions SET end_ts = @endTs, duration_seconds = @durationSeconds WHERE id = @id",
            new { endTs = endTs.ToString("O"), durationSeconds, id });
    }

    public TimeSession? GetOpenSession()
    {
        using var conn = new SqliteConnection(_connectionString);
        var row = conn.QueryFirstOrDefault<dynamic>(
            "SELECT id, project_id, task_id, start_ts, source FROM time_sessions WHERE end_ts IS NULL LIMIT 1");
        if (row is null) return null;

        DateTime.TryParse((string)row.start_ts, out var startTs);
        return new TimeSession
        {
            Id = (int)row.id,
            ProjectId = (int)row.project_id,
            TaskId = row.task_id is null ? null : (int?)row.task_id,
            StartTs = startTs,
            Source = (string)row.source
        };
    }

    public IEnumerable<TimeSession> GetByProject(int projectId)
    {
        using var conn = new SqliteConnection(_connectionString);
        var rows = conn.Query<dynamic>(
            "SELECT id, project_id, task_id, start_ts, end_ts, duration_seconds, source FROM time_sessions WHERE project_id = @projectId ORDER BY start_ts DESC",
            new { projectId });
        return rows.Select(r =>
        {
            DateTime.TryParse((string)r.start_ts, out var start);
            DateTime? end = r.end_ts is null ? null : DateTime.TryParse((string)r.end_ts, out var e) ? e : null;
            return new TimeSession
            {
                Id = (int)r.id,
                ProjectId = (int)r.project_id,
                TaskId = r.task_id is null ? null : (int?)r.task_id,
                StartTs = start,
                EndTs = end,
                DurationSeconds = r.duration_seconds is null ? null : (int?)r.duration_seconds,
                Source = (string)r.source
            };
        });
    }

    public int GetTodayTotalSeconds()
    {
        var dayStart = DateTime.Today.ToUniversalTime();
        var dayEnd   = DateTime.Today.AddDays(1).ToUniversalTime();
        const int maxSessionSeconds = 8 * 3600; // single-session cap — guards against orphan data

        using var conn = new SqliteConnection(_connectionString);
        var rows = conn.Query<dynamic>(
            "SELECT start_ts, duration_seconds FROM time_sessions WHERE end_ts IS NOT NULL AND duration_seconds > 0");

        return rows.Sum(r =>
        {
            if (!DateTime.TryParse((string)r.start_ts, null,
                    System.Globalization.DateTimeStyles.RoundtripKind, out var dt))
                return 0;
            dt = dt.ToUniversalTime();
            if (dt < dayStart || dt >= dayEnd) return 0;
            return (int)Math.Min((long)r.duration_seconds, maxSessionSeconds);
        });
    }
}
