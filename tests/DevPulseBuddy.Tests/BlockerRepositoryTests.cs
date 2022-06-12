using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Data.Repositories;
using DevPulseBuddy.Tests.Helpers;

namespace DevPulseBuddy.Tests;

public class BlockerRepositoryTests : IDisposable
{
    private readonly TestDatabase _db;
    private readonly BlockerRepository _blockerRepo;
    private readonly int _projectId;

    public BlockerRepositoryTests()
    {
        _db = new TestDatabase();
        _blockerRepo = new BlockerRepository(_db.ConnectionString);
        _projectId = new ProjectRepository(_db.ConnectionString).Add(new Project { Name = "Work" });
    }

    [Fact]
    public void Add_ValidBlocker_AssignsId()
    {
        var id = _blockerRepo.Add(new Blocker { ProjectId = _projectId, Text = "API down" });
        Assert.True(id > 0);
    }

    [Fact]
    public void GetOpen_ReturnsOnlyOpenBlockers()
    {
        _blockerRepo.Add(new Blocker { ProjectId = _projectId, Text = "Open blocker" });
        var all = _blockerRepo.GetOpen().ToList();
        Assert.True(all.Count >= 1);
        Assert.All(all, b => Assert.Equal("open", b.Status));
    }

    [Fact]
    public void GetByProject_IsolatedByProject()
    {
        var other = new ProjectRepository(_db.ConnectionString).Add(new Project { Name = "Other" });
        _blockerRepo.Add(new Blocker { ProjectId = _projectId, Text = "Mine" });
        _blockerRepo.Add(new Blocker { ProjectId = other, Text = "Theirs" });

        Assert.Single(_blockerRepo.GetByProject(_projectId));
        Assert.Single(_blockerRepo.GetByProject(other));
    }

    [Fact]
    public void Add_SetsOpenedTsAndDefaultStatus()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);
        var id = _blockerRepo.Add(new Blocker { ProjectId = _projectId, Text = "Fresh blocker" });

        var blocker = _blockerRepo.GetById(id)!;
        Assert.Equal("open", blocker.Status);
        Assert.Equal("medium", blocker.Severity);
        Assert.True(blocker.OpenedTs >= before);
        Assert.Null(blocker.ResolvedTs);
    }

    [Fact]
    public void Resolve_SetsStatusAndTimestamp()
    {
        var id = _blockerRepo.Add(new Blocker { ProjectId = _projectId, Text = "Needs resolving" });
        _blockerRepo.Resolve(id);

        var blocker = _blockerRepo.GetById(id)!;
        Assert.Equal("resolved", blocker.Status);
        Assert.NotNull(blocker.ResolvedTs);
    }

    [Fact]
    public void Resolve_AlreadyResolved_Throws()
    {
        var id = _blockerRepo.Add(new Blocker { ProjectId = _projectId, Text = "Already done" });
        _blockerRepo.Resolve(id);
        Assert.Throws<InvalidOperationException>(() => _blockerRepo.Resolve(id));
    }

    [Fact]
    public void GetOpen_ExcludesResolved()
    {
        var id1 = _blockerRepo.Add(new Blocker { ProjectId = _projectId, Text = "Open" });
        var id2 = _blockerRepo.Add(new Blocker { ProjectId = _projectId, Text = "Resolved" });
        _blockerRepo.Resolve(id2);

        var open = _blockerRepo.GetOpen().ToList();
        Assert.Contains(open, b => b.Id == id1);
        Assert.DoesNotContain(open, b => b.Id == id2);
    }

    public void Dispose() => _db.Dispose();
}
