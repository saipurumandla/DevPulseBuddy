using Dapper;
using DevPulseBuddy.Core.Models;
using Microsoft.Data.Sqlite;

namespace DevPulseBuddy.Data.Repositories;

public class DailySummaryRepository
{
    private readonly string _connectionString;

    public DailySummaryRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DailySummary? GetByDay(DateTime day)
    {
        var key = day.Date.ToString("yyyy-MM-dd");
        using var conn = new SqliteConnection(_connectionString);
        return conn.QueryFirstOrDefault<DailySummary>(
            "SELECT id, day AS Day, yesterday_md AS YesterdayMd, today_md AS TodayMd, blockers_md AS BlockersMd, generated_ts AS GeneratedTs FROM daily_summaries WHERE day = @key",
            new { key });
    }

    public void Upsert(DailySummary summary)
    {
        summary.GeneratedTs = DateTime.UtcNow;
        var key = summary.Day.Date.ToString("yyyy-MM-dd");
        using var conn = new SqliteConnection(_connectionString);
        conn.Execute(
            @"INSERT INTO daily_summaries (day, yesterday_md, today_md, blockers_md, generated_ts)
              VALUES (@key, @YesterdayMd, @TodayMd, @BlockersMd, @GeneratedTs)
              ON CONFLICT(day) DO UPDATE SET
                yesterday_md = excluded.yesterday_md,
                today_md = excluded.today_md,
                blockers_md = excluded.blockers_md,
                generated_ts = excluded.generated_ts",
            new { key, summary.YesterdayMd, summary.TodayMd, summary.BlockersMd, GeneratedTs = summary.GeneratedTs.ToString("O") });
    }

    public IEnumerable<DailySummary> GetRecent(int days = 7)
    {
        using var conn = new SqliteConnection(_connectionString);
        return conn.Query<DailySummary>(
            "SELECT id, day AS Day, yesterday_md AS YesterdayMd, today_md AS TodayMd, blockers_md AS BlockersMd, generated_ts AS GeneratedTs FROM daily_summaries ORDER BY day DESC LIMIT @days",
            new { days });
    }
}
