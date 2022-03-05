using Dapper;
using DevPulseBuddy.Core.Models;
using Microsoft.Data.Sqlite;

namespace DevPulseBuddy.Data.Repositories;

public class ProjectRepository
{
    private readonly string _connectionString;

    public ProjectRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IEnumerable<Project> GetAll(bool includeArchived = false)
    {
        using var conn = new SqliteConnection(_connectionString);
        var sql = includeArchived
            ? "SELECT id, name, color, is_archived AS IsArchived, created_at AS CreatedAt FROM projects ORDER BY name"
            : "SELECT id, name, color, is_archived AS IsArchived, created_at AS CreatedAt FROM projects WHERE is_archived = 0 ORDER BY name";
        return conn.Query<Project>(sql);
    }

    public Project? GetById(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        return conn.QueryFirstOrDefault<Project>(
            "SELECT id, name, color, is_archived AS IsArchived, created_at AS CreatedAt FROM projects WHERE id = @id",
            new { id });
    }

    public int Add(Project project)
    {
        project.CreatedAt = DateTime.UtcNow;
        using var conn = new SqliteConnection(_connectionString);
        return conn.ExecuteScalar<int>(
            "INSERT INTO projects (name, color, is_archived, created_at) VALUES (@Name, @Color, @IsArchived, @CreatedAt); SELECT last_insert_rowid();",
            project);
    }

    public void Update(Project project)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Execute("UPDATE projects SET name = @Name, color = @Color WHERE id = @Id", project);
    }

    public void Archive(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Execute("UPDATE projects SET is_archived = 1 WHERE id = @id", new { id });
    }

    public bool NameExists(string name, int? excludeId = null)
    {
        using var conn = new SqliteConnection(_connectionString);
        if (excludeId.HasValue)
            return conn.ExecuteScalar<int>(
                "SELECT COUNT(*) FROM projects WHERE LOWER(name) = LOWER(@name) AND is_archived = 0 AND id != @excludeId",
                new { name, excludeId }) > 0;
        return conn.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM projects WHERE LOWER(name) = LOWER(@name) AND is_archived = 0",
            new { name }) > 0;
    }
}
