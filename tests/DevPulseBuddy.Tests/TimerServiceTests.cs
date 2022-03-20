using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Core.Services;
using DevPulseBuddy.Data.Repositories;
using DevPulseBuddy.Tests.Helpers;

namespace DevPulseBuddy.Tests;

public class TimerServiceTests : IDisposable
{
    private readonly TestDatabase _db;
    private readonly TimeSessionRepository _sessionRepo;
    private readonly TimerService _timer;
    private readonly int _projectId;

    public TimerServiceTests()
    {
        _db = new TestDatabase();
        _sessionRepo = new TimeSessionRepository(_db.ConnectionString);

        var projectRepo = new ProjectRepository(_db.ConnectionString);
        _projectId = projectRepo.Add(new Project { Name = "Work" });

        _timer = new TimerService(_sessionRepo);
    }

    [Fact]
    public void Start_WithNoActiveSession_CreatesSession()
    {
        _timer.Start(_projectId);
        Assert.True(_timer.IsRunning);
        Assert.NotNull(_timer.ActiveSession);
        Assert.Equal(_projectId, _timer.ActiveSession!.ProjectId);
    }

    [Fact]
    public void Start_WhenAlreadyRunning_Throws()
    {
        _timer.Start(_projectId);
        Assert.Throws<InvalidOperationException>(() => _timer.Start(_projectId));
    }

    [Fact]
    public void Stop_AfterStart_ClosesSession()
    {
        _timer.Start(_projectId);
        _timer.Stop();
        Assert.False(_timer.IsRunning);
        Assert.Null(_timer.ActiveSession);
    }

    [Fact]
    public void Stop_WithNoSession_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => _timer.Stop());
    }

    [Fact]
    public void GetElapsed_AfterStart_IsPositive()
    {
        _timer.Start(_projectId);
        var elapsed = _timer.GetElapsed();
        Assert.True(elapsed >= TimeSpan.Zero);
    }

    [Fact]
    public void GetElapsed_WithNoSession_ReturnsZero()
    {
        Assert.Equal(TimeSpan.Zero, _timer.GetElapsed());
    }

    [Fact]
    public void Restart_AfterStop_StartsNewSession()
    {
        _timer.Start(_projectId);
        var firstId = _timer.ActiveSession!.Id;
        _timer.Stop();

        _timer.Start(_projectId);
        Assert.NotEqual(firstId, _timer.ActiveSession!.Id);
    }

    [Fact]
    public void NewTimerService_ResumesPreviousOpenSession()
    {
        _timer.Start(_projectId);
        var existingId = _timer.ActiveSession!.Id;

        var timer2 = new TimerService(_sessionRepo);
        Assert.True(timer2.IsRunning);
        Assert.Equal(existingId, timer2.ActiveSession!.Id);
    }

    public void Dispose() => _db.Dispose();
}
