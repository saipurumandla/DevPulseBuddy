using Microsoft.Data.Sqlite;

namespace DevPulseBuddy.Data;

public static class DatabaseBootstrap
{
    private static string? _connectionString;

    public static string GetConnectionString()
    {
        if (_connectionString is not null)
            return _connectionString;

        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var dir = Path.Combine(appData, "DevPulseBuddy");
        Directory.CreateDirectory(dir);
        var dbPath = Path.Combine(dir, "devpulse.db");
        _connectionString = $"Data Source={dbPath}";
        return _connectionString;
    }

    public static void Initialize()
    {
        Dapper.SqlMapper.AddTypeHandler(DateTimeTypeHandler.Instance);

        using var conn = new SqliteConnection(GetConnectionString());
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = Schema;
        cmd.ExecuteNonQuery();

        CloseOrphanedSessions(conn);
    }

    private static void CloseOrphanedSessions(SqliteConnection conn)
    {
        // Sessions left open when the app was killed accumulate wall-clock idle time.
        // Close any that have been open for more than 12 hours with duration = 0.
        var cutoff = DateTime.UtcNow.AddHours(-12).ToString("O");
        using var cmd = conn.CreateCommand();
        cmd.CommandText =
            "UPDATE time_sessions SET end_ts = start_ts, duration_seconds = 0 " +
            "WHERE end_ts IS NULL AND start_ts < @cutoff";
        cmd.Parameters.AddWithValue("@cutoff", cutoff);
        cmd.ExecuteNonQuery();
    }

    private const string Schema = @"
        CREATE TABLE IF NOT EXISTS projects (
            id          INTEGER PRIMARY KEY AUTOINCREMENT,
            name        TEXT    NOT NULL,
            color       TEXT    NOT NULL DEFAULT '#4A90E2',
            is_archived INTEGER NOT NULL DEFAULT 0,
            created_at  TEXT    NOT NULL
        );

        CREATE TABLE IF NOT EXISTS tasks (
            id           INTEGER PRIMARY KEY AUTOINCREMENT,
            project_id   INTEGER NOT NULL REFERENCES projects(id),
            title        TEXT    NOT NULL,
            state        TEXT    NOT NULL DEFAULT 'active',
            created_at   TEXT    NOT NULL,
            completed_at TEXT
        );

        CREATE TABLE IF NOT EXISTS time_sessions (
            id               INTEGER PRIMARY KEY AUTOINCREMENT,
            project_id       INTEGER NOT NULL REFERENCES projects(id),
            task_id          INTEGER REFERENCES tasks(id),
            start_ts         TEXT    NOT NULL,
            end_ts           TEXT,
            duration_seconds INTEGER,
            source           TEXT    NOT NULL DEFAULT 'manual',
            tags             TEXT
        );

        CREATE TABLE IF NOT EXISTS daily_goals (
            id         INTEGER PRIMARY KEY AUTOINCREMENT,
            day        TEXT    NOT NULL UNIQUE,
            goal_hours REAL    NOT NULL DEFAULT 8.0,
            notes      TEXT,
            created_at TEXT    NOT NULL
        );

        CREATE TABLE IF NOT EXISTS meeting_notes (
            id          INTEGER PRIMARY KEY AUTOINCREMENT,
            project_id  INTEGER NOT NULL REFERENCES projects(id),
            task_id     INTEGER REFERENCES tasks(id),
            session_id  INTEGER REFERENCES time_sessions(id),
            ts          TEXT    NOT NULL,
            body        TEXT    NOT NULL,
            meeting_tag TEXT
        );

        CREATE TABLE IF NOT EXISTS blockers (
            id          INTEGER PRIMARY KEY AUTOINCREMENT,
            project_id  INTEGER NOT NULL REFERENCES projects(id),
            task_id     INTEGER REFERENCES tasks(id),
            opened_ts   TEXT    NOT NULL,
            text        TEXT    NOT NULL,
            severity    TEXT    NOT NULL DEFAULT 'medium',
            status      TEXT    NOT NULL DEFAULT 'open',
            resolved_ts TEXT
        );

        CREATE TABLE IF NOT EXISTS daily_summaries (
            id            INTEGER PRIMARY KEY AUTOINCREMENT,
            day           TEXT    NOT NULL UNIQUE,
            yesterday_md  TEXT    NOT NULL DEFAULT '',
            today_md      TEXT    NOT NULL DEFAULT '',
            blockers_md   TEXT    NOT NULL DEFAULT '',
            generated_ts  TEXT    NOT NULL
        );
    ";
}
