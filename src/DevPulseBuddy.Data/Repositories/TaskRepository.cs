using Dapper;
using DevPulseBuddy.Core.Models;
using Microsoft.Data.Sqlite;

namespace DevPulseBuddy.Data.Repositories;

public class TaskRepository
{
    private readonly string _connectionString;

    public TaskRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IEnumerable<ProjectTask> GetByProject(int projectId, bool includeCompleted = false)
    {
        using var conn = new SqliteConnection(_connectionString);
        var sql = includeCompleted
            ? "SELECT id, project_id AS ProjectId, title, state, created_at AS CreatedAt, completed_at AS CompletedAt FROM tasks WHERE project_id = @projectId ORDER BY created_at"
            : "SELECT id, project_id AS ProjectId, title, state, created_at AS CreatedAt, completed_at AS CompletedAt FROM tasks WHERE project_id = @projectId AND state = 'active' ORDER BY created_at";
        return conn.Query<ProjectTask>(sql, new { projectId });
    }

    public ProjectTask? GetById(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        return conn.QueryFirstOrDefault<ProjectTask>(
            "SELECT id, project_id AS ProjectId, title, state, created_at AS CreatedAt, completed_at AS CompletedAt FROM tasks WHERE id = @id",
            new { id });
    }

    public int Add(ProjectTask task)
    {
        task.CreatedAt = DateTime.UtcNow;
        task.State = "active";
        using var conn = new SqliteConnection(_connectionString);
        return conn.ExecuteScalar<int>(
            "INSERT INTO tasks (project_id, title, state, created_at) VALUES (@ProjectId, @Title, @State, @CreatedAt); SELECT last_insert_rowid();",
            task);
    }

    public void Complete(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Execute(
            "UPDATE tasks SET state = 'completed', completed_at = @now WHERE id = @id",
            new { id, now = DateTime.UtcNow.ToString("O") });
    }

    public void Cancel(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Execute("UPDATE tasks SET state = 'cancelled' WHERE id = @id", new { id });
    }
}
