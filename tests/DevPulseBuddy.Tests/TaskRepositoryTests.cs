using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Data.Repositories;
using DevPulseBuddy.Tests.Helpers;

namespace DevPulseBuddy.Tests;

public class TaskRepositoryTests : IDisposable
{
    private readonly TestDatabase _db;
    private readonly ProjectRepository _projectRepo;
    private readonly TaskRepository _taskRepo;
    private readonly int _projectId;

    public TaskRepositoryTests()
    {
        _db = new TestDatabase();
        _projectRepo = new ProjectRepository(_db.ConnectionString);
        _taskRepo = new TaskRepository(_db.ConnectionString);
        _projectId = _projectRepo.Add(new Project { Name = "Test Project" });
    }

    [Fact]
    public void Add_ValidTask_AssignsId()
    {
        var id = _taskRepo.Add(new ProjectTask { ProjectId = _projectId, Title = "Write tests" });
        Assert.True(id > 0);
    }

    [Fact]
    public void GetByProject_ReturnsActiveTasksOnly()
    {
        _taskRepo.Add(new ProjectTask { ProjectId = _projectId, Title = "Active" });
        var id2 = _taskRepo.Add(new ProjectTask { ProjectId = _projectId, Title = "Done" });
        _taskRepo.Complete(id2);

        var tasks = _taskRepo.GetByProject(_projectId).ToList();
        Assert.Single(tasks);
        Assert.Equal("Active", tasks[0].Title);
    }

    [Fact]
    public void GetByProject_IncludeCompleted_ReturnsBoth()
    {
        _taskRepo.Add(new ProjectTask { ProjectId = _projectId, Title = "Active" });
        var id2 = _taskRepo.Add(new ProjectTask { ProjectId = _projectId, Title = "Done" });
        _taskRepo.Complete(id2);

        var all = _taskRepo.GetByProject(_projectId, includeCompleted: true).ToList();
        Assert.Equal(2, all.Count);
    }

    [Fact]
    public void Complete_SetsStateAndTimestamp()
    {
        var id = _taskRepo.Add(new ProjectTask { ProjectId = _projectId, Title = "Finish me" });
        _taskRepo.Complete(id);

        var task = _taskRepo.GetById(id)!;
        Assert.Equal("completed", task.State);
        Assert.NotNull(task.CompletedAt);
    }

    [Fact]
    public void GetById_UnknownId_ReturnsNull()
    {
        Assert.Null(_taskRepo.GetById(9999));
    }

    [Fact]
    public void Tasks_AreIsolatedByProject()
    {
        var otherId = _projectRepo.Add(new Project { Name = "Other" });
        _taskRepo.Add(new ProjectTask { ProjectId = _projectId, Title = "Mine" });
        _taskRepo.Add(new ProjectTask { ProjectId = otherId, Title = "Theirs" });

        Assert.Single(_taskRepo.GetByProject(_projectId));
        Assert.Single(_taskRepo.GetByProject(otherId));
    }

    public void Dispose() => _db.Dispose();
}
