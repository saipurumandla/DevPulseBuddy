using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Core.Services;
using DevPulseBuddy.Data.Repositories;
using DevPulseBuddy.Tests.Helpers;

namespace DevPulseBuddy.Tests;

public class TaskSwitchServiceTests : IDisposable
{
    private readonly TestDatabase _db;
    private readonly TimeSessionRepository _sessionRepo;
    private readonly TimerService _timerService;
    private readonly TaskSwitchService _switchService;
    private readonly int _projectA;
    private readonly int _projectB;

    public TaskSwitchServiceTests()
    {
        _db = new TestDatabase();
        _sessionRepo = new TimeSessionRepository(_db.ConnectionString);
        _timerService = new TimerService(_sessionRepo);
        _switchService = new TaskSwitchService(_timerService);

        var projectRepo = new ProjectRepository(_db.ConnectionString);
        _projectA = projectRepo.Add(new Project { Name = "ProjectA" });
        _projectB = projectRepo.Add(new Project { Name = "ProjectB" });
    }

    [Fact]
    public void SwitchTo_WhenIdle_StartsNewSession()
    {
        _switchService.SwitchTo(_projectA);
        Assert.True(_timerService.IsRunning);
        Assert.Equal(_projectA, _timerService.ActiveSession!.ProjectId);
    }

    [Fact]
    public void SwitchTo_WhenRunning_StopsOldAndStartsNew()
    {
        _timerService.Start(_projectA);
        var firstId = _timerService.ActiveSession!.Id;

        _switchService.SwitchTo(_projectB);

        Assert.True(_timerService.IsRunning);
        Assert.NotEqual(firstId, _timerService.ActiveSession!.Id);
        Assert.Equal(_projectB, _timerService.ActiveSession!.ProjectId);
    }

    [Fact]
    public void SwitchTo_SetsSourceToSwitch()
    {
        _timerService.Start(_projectA);
        _switchService.SwitchTo(_projectB);
        Assert.Equal("switch", _timerService.ActiveSession!.Source);
    }

    [Fact]
    public void SwitchTo_PreviousSession_IsClosedInDb()
    {
        _timerService.Start(_projectA);
        var firstId = _timerService.ActiveSession!.Id;

        _switchService.SwitchTo(_projectB);

        var openSession = _sessionRepo.GetOpenSession();
        Assert.NotNull(openSession);
        Assert.NotEqual(firstId, openSession!.Id);
    }

    public void Dispose() => _db.Dispose();
}
