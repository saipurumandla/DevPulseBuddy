using Dapper;
using DevPulseBuddy.Core.Models;
using Microsoft.Data.Sqlite;

namespace DevPulseBuddy.Data.Repositories;

public class DailyGoalRepository(string connectionString)
{
    public DailyGoal? GetByDay(DateTime day)
    {
        var key = day.Date.ToString("yyyy-MM-dd");
        using var conn = new SqliteConnection(connectionString);
        return conn.QueryFirstOrDefault<DailyGoal>(
            "SELECT id, day AS Day, goal_hours AS GoalHours, notes AS Notes, created_at AS CreatedAt FROM daily_goals WHERE day = @key",
            new { key });
    }

    public void Upsert(DailyGoal goal)
    {
        goal.CreatedAt = DateTime.UtcNow;
        var key = goal.Day.Date.ToString("yyyy-MM-dd");
        using var conn = new SqliteConnection(connectionString);
        conn.Execute(
            @"INSERT INTO daily_goals (day, goal_hours, notes, created_at)
              VALUES (@key, @GoalHours, @Notes, @CreatedAt)
              ON CONFLICT(day) DO UPDATE SET
                goal_hours = excluded.goal_hours,
                notes = excluded.notes",
            new { key, goal.GoalHours, goal.Notes, CreatedAt = goal.CreatedAt.ToString("O") });
    }
}
