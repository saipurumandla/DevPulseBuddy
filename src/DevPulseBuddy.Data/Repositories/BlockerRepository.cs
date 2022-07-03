using Dapper;
using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Core.Services;
using Microsoft.Data.Sqlite;

namespace DevPulseBuddy.Data.Repositories;

public class BlockerRepository : IBlockerCarryRepository
{
    private readonly string _connectionString;

    public BlockerRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public int Add(Blocker blocker)
    {
        blocker.OpenedTs = DateTime.UtcNow;
        blocker.Status = "open";
        using var conn = new SqliteConnection(_connectionString);
        return conn.ExecuteScalar<int>(
            @"INSERT INTO blockers (project_id, task_id, opened_ts, text, severity, status)
              VALUES (@ProjectId, @TaskId, @OpenedTs, @Text, @Severity, @Status);
              SELECT last_insert_rowid();",
            new { blocker.ProjectId, blocker.TaskId, OpenedTs = blocker.OpenedTs.ToString("O"), blocker.Text, blocker.Severity, blocker.Status });
    }

    public IEnumerable<Blocker> GetOpen()
    {
        using var conn = new SqliteConnection(_connectionString);
        return conn.Query<Blocker>(
            "SELECT id, project_id AS ProjectId, task_id AS TaskId, opened_ts AS OpenedTs, text, severity, status, resolved_ts AS ResolvedTs FROM blockers WHERE status = 'open' ORDER BY opened_ts DESC");
    }

    public IEnumerable<Blocker> GetByProject(int projectId)
    {
        using var conn = new SqliteConnection(_connectionString);
        return conn.Query<Blocker>(
            "SELECT id, project_id AS ProjectId, task_id AS TaskId, opened_ts AS OpenedTs, text, severity, status, resolved_ts AS ResolvedTs FROM blockers WHERE project_id = @projectId ORDER BY opened_ts DESC",
            new { projectId });
    }

    public Blocker? GetById(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        return conn.QueryFirstOrDefault<Blocker>(
            "SELECT id, project_id AS ProjectId, task_id AS TaskId, opened_ts AS OpenedTs, text, severity, status, resolved_ts AS ResolvedTs FROM blockers WHERE id = @id",
            new { id });
    }

    public void MarkCarried(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Execute("UPDATE blockers SET status = 'carried' WHERE id = @id", new { id });
    }

    public void Resolve(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        var affected = conn.Execute(
            "UPDATE blockers SET status = 'resolved', resolved_ts = @resolvedTs WHERE id = @id AND status = 'open'",
            new { id, resolvedTs = DateTime.UtcNow.ToString("O") });

        if (affected == 0)
            throw new InvalidOperationException($"Blocker {id} is not open or does not exist.");
    }
}
