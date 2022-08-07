using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Core.Summaries;

namespace DevPulseBuddy.Tests;

internal sealed class FakeDataSource : IStandupDataSource
{
    public List<TimeSession> YesterdaySessions { get; } = new();
    public List<TimeSession> TodaySessions { get; } = new();
    public List<ProjectTask> CompletedYesterday { get; } = new();
    public List<ProjectTask> ActiveTasks { get; } = new();
    public List<Blocker> OpenBlockers { get; } = new();

    public IEnumerable<TimeSession> GetYesterdaySessions() => YesterdaySessions;
    public IEnumerable<TimeSession> GetTodaySessions() => TodaySessions;
    public IEnumerable<ProjectTask> GetCompletedYesterday() => CompletedYesterday;
    public IEnumerable<ProjectTask> GetActiveTasks() => ActiveTasks;
    public IEnumerable<Blocker> GetOpenBlockers() => OpenBlockers;
    public string GetProjectName(int id) => $"Project{id}";
    public string GetTaskTitle(int id) => $"Task{id}";
}

public class StandupGeneratorTests
{
    private readonly FakeDataSource _src = new();
    private readonly StandupGenerator _gen;
    private readonly DateTime _day = new DateTime(2022, 8, 8);

    public StandupGeneratorTests() => _gen = new StandupGenerator(_src);

    [Fact]
    public void Generate_NoActivity_ShowsNothingLogged()
    {
        var summary = _gen.Generate(_day);
        Assert.Contains("Nothing logged", summary.YesterdayMd);
    }

    [Fact]
    public void Generate_CompletedTask_AppearsInYesterday()
    {
        _src.CompletedYesterday.Add(new ProjectTask { Id = 1, Title = "Fixed login bug" });
        var summary = _gen.Generate(_day);
        Assert.Contains("Fixed login bug", summary.YesterdayMd);
    }

    [Fact]
    public void Generate_ActiveTasks_AppearInToday()
    {
        _src.ActiveTasks.Add(new ProjectTask { Id = 2, Title = "Write unit tests" });
        var summary = _gen.Generate(_day);
        Assert.Contains("Write unit tests", summary.TodayMd);
    }

    [Fact]
    public void Generate_NoActiveTask_ShowsNonePlanned()
    {
        var summary = _gen.Generate(_day);
        Assert.Contains("No tasks planned", summary.TodayMd);
    }

    [Fact]
    public void Generate_OpenBlocker_AppearsWithSeverity()
    {
        _src.OpenBlockers.Add(new Blocker { Text = "DB migration failing", Severity = "high" });
        var summary = _gen.Generate(_day);
        Assert.Contains("[HIGH]", summary.BlockersMd);
        Assert.Contains("DB migration failing", summary.BlockersMd);
    }

    [Fact]
    public void Generate_NoBlockers_ShowsNone()
    {
        var summary = _gen.Generate(_day);
        Assert.Contains("None", summary.BlockersMd);
    }

    [Fact]
    public void Generate_SetsDay()
    {
        var summary = _gen.Generate(_day);
        Assert.Equal(_day.Date, summary.Day);
    }
}
