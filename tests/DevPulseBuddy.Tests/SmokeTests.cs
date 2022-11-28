using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Data;
using DevPulseBuddy.Data.Repositories;
using DevPulseBuddy.Tests.Helpers;

namespace DevPulseBuddy.Tests;

public class SmokeTests : IDisposable
{
    private readonly TestDatabase _db;

    public SmokeTests()
    {
        _db = new TestDatabase();
    }

    [Fact]
    public void DatabaseBootstrap_Initialize_CreatesAllTables()
    {
        var projectRepo = new ProjectRepository(_db.ConnectionString);
        var taskRepo = new TaskRepository(_db.ConnectionString);
        var sessionRepo = new TimeSessionRepository(_db.ConnectionString);
        var noteRepo = new NoteRepository(_db.ConnectionString);
        var blockerRepo = new BlockerRepository(_db.ConnectionString);

        Assert.Empty(projectRepo.GetAll());
        Assert.Empty(sessionRepo.GetByProject(1));
        Assert.Empty(blockerRepo.GetOpen());
    }

    [Fact]
    public void FullWorkflow_CreateProjectAndTask_StartTimer()
    {
        var projectRepo = new ProjectRepository(_db.ConnectionString);
        var taskRepo = new TaskRepository(_db.ConnectionString);
        var sessionRepo = new TimeSessionRepository(_db.ConnectionString);

        var projectId = projectRepo.Add(new Project { Name = "Smoke Test Project", Color = "#AABBCC" });
        Assert.True(projectId > 0);

        var taskId = taskRepo.Add(new ProjectTask { ProjectId = projectId, Title = "Smoke test task" });
        Assert.True(taskId > 0);

        var session = new Core.Models.TimeSession { ProjectId = projectId, TaskId = taskId, Source = "smoke" };
        var sessionId = sessionRepo.OpenSession(session);
        Assert.True(sessionId > 0);

        var open = sessionRepo.GetOpenSession();
        Assert.NotNull(open);
        Assert.Equal(projectId, open!.ProjectId);

        sessionRepo.CloseSession(sessionId);

        Assert.Null(sessionRepo.GetOpenSession());
        Assert.True(sessionRepo.GetTodayTotalSeconds() >= 0);
    }

    [Fact]
    public void DbInit_ConnectionString_IsNotEmpty()
    {
        Assert.False(string.IsNullOrEmpty(_db.ConnectionString));
        Assert.StartsWith("Data Source=", _db.ConnectionString);
    }

    public void Dispose() => _db.Dispose();
}
