using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Core.Services;
using DevPulseBuddy.Data.Repositories;
using DevPulseBuddy.Tests.Helpers;

namespace DevPulseBuddy.Tests;

public class BlockerCarryForwardTests : IDisposable
{
    private readonly TestDatabase _db;
    private readonly BlockerRepository _repo;
    private readonly BlockerCarryForwardService _service;
    private readonly int _projectId;

    public BlockerCarryForwardTests()
    {
        _db = new TestDatabase();
        _repo = new BlockerRepository(_db.ConnectionString);
        _service = new BlockerCarryForwardService(_repo);
        _projectId = new ProjectRepository(_db.ConnectionString).Add(new Project { Name = "Work" });
    }

    [Fact]
    public void CarryForwardAll_CreatesNewCopies()
    {
        _repo.Add(new Blocker { ProjectId = _projectId, Text = "Blocker A" });
        _repo.Add(new Blocker { ProjectId = _projectId, Text = "Blocker B" });

        var count = _service.CarryForwardAll();

        Assert.Equal(2, count);
        var open = _repo.GetOpen().ToList();
        Assert.Equal(2, open.Count);
        Assert.All(open, b => Assert.Equal("open", b.Status));
    }

    [Fact]
    public void CarryForwardAll_MarksOriginalsAsCarried()
    {
        var id = _repo.Add(new Blocker { ProjectId = _projectId, Text = "Old" });
        _service.CarryForwardAll();

        var original = _repo.GetById(id)!;
        Assert.Equal("carried", original.Status);
    }

    [Fact]
    public void CarryForwardAll_PreservesTextAndSeverity()
    {
        _repo.Add(new Blocker { ProjectId = _projectId, Text = "Critical issue", Severity = "high" });
        _service.CarryForwardAll();

        var open = _repo.GetOpen().ToList();
        Assert.Single(open);
        Assert.Equal("Critical issue", open[0].Text);
        Assert.Equal("high", open[0].Severity);
    }

    [Fact]
    public void CarryForwardAll_WhenNoOpenBlockers_ReturnsZero()
    {
        Assert.Equal(0, _service.CarryForwardAll());
    }

    public void Dispose() => _db.Dispose();
}
