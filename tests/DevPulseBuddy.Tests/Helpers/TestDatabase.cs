using Microsoft.Data.Sqlite;

namespace DevPulseBuddy.Tests.Helpers;

public sealed class TestDatabase : IDisposable
{
    private readonly string _dbPath;
    public string ConnectionString { get; }

    public TestDatabase()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"devpulse_test_{Guid.NewGuid():N}.db");
        ConnectionString = $"Data Source={_dbPath}";
        Dapper.SqlMapper.AddTypeHandler(DevPulseBuddy.Data.DateTimeTypeHandler.Instance);
        InitializeSchema();
    }

    private void InitializeSchema()
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS projects (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                color TEXT NOT NULL DEFAULT '#4A90E2',
                is_archived INTEGER NOT NULL DEFAULT 0,
                created_at TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS tasks (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                project_id INTEGER NOT NULL,
                title TEXT NOT NULL,
                state TEXT NOT NULL DEFAULT 'active',
                created_at TEXT NOT NULL,
                completed_at TEXT
            );
            CREATE TABLE IF NOT EXISTS time_sessions (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                project_id INTEGER NOT NULL,
                task_id INTEGER,
                start_ts TEXT NOT NULL,
                end_ts TEXT,
                duration_seconds INTEGER,
                source TEXT NOT NULL DEFAULT 'manual',
                tags TEXT
            );
            CREATE TABLE IF NOT EXISTS daily_goals (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                day TEXT NOT NULL UNIQUE,
                goal_hours REAL NOT NULL DEFAULT 8.0,
                notes TEXT,
                created_at TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS meeting_notes (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                project_id INTEGER NOT NULL,
                task_id INTEGER,
                session_id INTEGER,
                ts TEXT NOT NULL,
                body TEXT NOT NULL,
                meeting_tag TEXT
            );
            CREATE TABLE IF NOT EXISTS blockers (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                project_id INTEGER NOT NULL,
                task_id INTEGER,
                opened_ts TEXT NOT NULL,
                text TEXT NOT NULL,
                severity TEXT NOT NULL DEFAULT 'medium',
                status TEXT NOT NULL DEFAULT 'open',
                resolved_ts TEXT
            );
            CREATE TABLE IF NOT EXISTS daily_summaries (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                day TEXT NOT NULL UNIQUE,
                yesterday_md TEXT NOT NULL DEFAULT '',
                today_md TEXT NOT NULL DEFAULT '',
                blockers_md TEXT NOT NULL DEFAULT '',
                generated_ts TEXT NOT NULL
            );
        ";
        cmd.ExecuteNonQuery();
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath))
            File.Delete(_dbPath);
    }
}
