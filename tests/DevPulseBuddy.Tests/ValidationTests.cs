using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Core.Services;
using DevPulseBuddy.Data.Repositories;
using DevPulseBuddy.Tests.Helpers;

namespace DevPulseBuddy.Tests;

public class ValidationTests : IDisposable
{
    private readonly TestDatabase _db;
    private readonly ProjectRepository _projectRepo;
    private readonly TaskRepository _taskRepo;
    private readonly BlockerRepository _blockerRepo;

    public ValidationTests()
    {
        _db = new TestDatabase();
        _projectRepo = new ProjectRepository(_db.ConnectionString);
        _taskRepo = new TaskRepository(_db.ConnectionString);
        _blockerRepo = new BlockerRepository(_db.ConnectionString);
    }

    [Fact]
    public void ProjectName_DuplicateCaseInsensitive_Detected()
    {
        _projectRepo.Add(new Project { Name = "Alpha" });
        Assert.True(_projectRepo.NameExists("alpha"));
        Assert.True(_projectRepo.NameExists("ALPHA"));
        Assert.True(_projectRepo.NameExists("Alpha"));
    }

    [Fact]
    public void ProjectName_ArchivedDuplicate_NotBlocked()
    {
        var id = _projectRepo.Add(new Project { Name = "Beta" });
        _projectRepo.Archive(id);
        Assert.False(_projectRepo.NameExists("Beta"));
    }

    [Fact]
    public void Task_StateTransition_CompletedSetsTimestamp()
    {
        var projectId = _projectRepo.Add(new Project { Name = "Proj" });
        var taskId = _taskRepo.Add(new ProjectTask { ProjectId = projectId, Title = "Do thing" });
        _taskRepo.Complete(taskId);

        var task = _taskRepo.GetById(taskId)!;
        Assert.Equal("completed", task.State);
        Assert.NotNull(task.CompletedAt);
    }

    [Fact]
    public void Blocker_Severity_MustBeValidValue()
    {
        var projectId = _projectRepo.Add(new Project { Name = "Proj" });
        var id = _blockerRepo.Add(new Blocker { ProjectId = projectId, Text = "Test", Severity = "medium" });
        var blocker = _blockerRepo.GetById(id)!;
        Assert.Contains(blocker.Severity, new[] { "low", "medium", "high" });
    }

    [Fact]
    public void Timer_DuplicateOpenSession_Blocked()
    {
        var sessionRepo = new TimeSessionRepository(_db.ConnectionString);
        var timer = new TimerService(sessionRepo);
        var projectId = _projectRepo.Add(new Project { Name = "Work" });

        timer.Start(projectId);
        Assert.Throws<InvalidOperationException>(() => timer.Start(projectId));
    }

    [Fact]
    public void Blocker_DoubleResolve_Blocked()
    {
        var projectId = _projectRepo.Add(new Project { Name = "Work" });
        var id = _blockerRepo.Add(new Blocker { ProjectId = projectId, Text = "Bug" });
        _blockerRepo.Resolve(id);
        Assert.Throws<InvalidOperationException>(() => _blockerRepo.Resolve(id));
    }

    public void Dispose() => _db.Dispose();
}
