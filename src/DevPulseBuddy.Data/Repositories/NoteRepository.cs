using Dapper;
using DevPulseBuddy.Core.Models;
using Microsoft.Data.Sqlite;

namespace DevPulseBuddy.Data.Repositories;

public class NoteRepository
{
    private readonly string _connectionString;

    public NoteRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public int Add(Note note)
    {
        note.Ts = DateTime.UtcNow;
        using var conn = new SqliteConnection(_connectionString);
        return conn.ExecuteScalar<int>(
            @"INSERT INTO meeting_notes (project_id, task_id, session_id, ts, body, meeting_tag)
              VALUES (@ProjectId, @TaskId, @SessionId, @Ts, @Body, @MeetingTag);
              SELECT last_insert_rowid();",
            new { note.ProjectId, note.TaskId, note.SessionId, Ts = note.Ts.ToString("O"), note.Body, note.MeetingTag });
    }

    public IEnumerable<Note> GetByProject(int projectId, DateTime? from = null, DateTime? to = null)
    {
        using var conn = new SqliteConnection(_connectionString);
        var sql = "SELECT id, project_id AS ProjectId, task_id AS TaskId, session_id AS SessionId, ts AS Ts, body AS Body, meeting_tag AS MeetingTag FROM meeting_notes WHERE project_id = @projectId";
        if (from.HasValue) sql += " AND ts >= @from";
        if (to.HasValue) sql += " AND ts <= @to";
        sql += " ORDER BY ts DESC";
        return conn.Query<Note>(sql, new { projectId, from = from?.ToString("O"), to = to?.ToString("O") });
    }

    public IEnumerable<Note> GetAll(DateTime? from = null, DateTime? to = null)
    {
        using var conn = new SqliteConnection(_connectionString);
        var sql = "SELECT id, project_id AS ProjectId, task_id AS TaskId, session_id AS SessionId, ts AS Ts, body AS Body, meeting_tag AS MeetingTag FROM meeting_notes WHERE 1=1";
        if (from.HasValue) sql += " AND ts >= @from";
        if (to.HasValue) sql += " AND ts <= @to";
        sql += " ORDER BY ts DESC";
        return conn.Query<Note>(sql, new { from = from?.ToString("O"), to = to?.ToString("O") });
    }

    public IEnumerable<Note> GetBySession(int sessionId)
    {
        using var conn = new SqliteConnection(_connectionString);
        return conn.Query<Note>(
            "SELECT id, project_id AS ProjectId, task_id AS TaskId, session_id AS SessionId, ts AS Ts, body AS Body, meeting_tag AS MeetingTag FROM meeting_notes WHERE session_id = @sessionId ORDER BY ts",
            new { sessionId });
    }

    public IEnumerable<Note> Search(string keyword, DateTime? from = null, DateTime? to = null)
    {
        using var conn = new SqliteConnection(_connectionString);
        var sql = "SELECT id, project_id AS ProjectId, task_id AS TaskId, session_id AS SessionId, ts AS Ts, body AS Body, meeting_tag AS MeetingTag FROM meeting_notes WHERE body LIKE @pattern";
        if (from.HasValue) sql += " AND ts >= @from";
        if (to.HasValue) sql += " AND ts <= @to";
        sql += " ORDER BY ts DESC";
        return conn.Query<Note>(sql, new { pattern = $"%{keyword}%", from = from?.ToString("O"), to = to?.ToString("O") });
    }
}
