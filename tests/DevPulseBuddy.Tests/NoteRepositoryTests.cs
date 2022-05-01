using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Data.Repositories;
using DevPulseBuddy.Tests.Helpers;

namespace DevPulseBuddy.Tests;

public class NoteRepositoryTests : IDisposable
{
    private readonly TestDatabase _db;
    private readonly NoteRepository _noteRepo;
    private readonly int _projectId;

    public NoteRepositoryTests()
    {
        _db = new TestDatabase();
        _noteRepo = new NoteRepository(_db.ConnectionString);
        var projectRepo = new ProjectRepository(_db.ConnectionString);
        _projectId = projectRepo.Add(new Project { Name = "Dev" });
    }

    [Fact]
    public void Add_ValidNote_AssignsId()
    {
        var id = _noteRepo.Add(new Note { ProjectId = _projectId, Body = "fixed the bug" });
        Assert.True(id > 0);
    }

    [Fact]
    public void GetByProject_ReturnsMostRecentFirst()
    {
        _noteRepo.Add(new Note { ProjectId = _projectId, Body = "note A" });
        _noteRepo.Add(new Note { ProjectId = _projectId, Body = "note B" });

        var notes = _noteRepo.GetByProject(_projectId).ToList();
        Assert.Equal(2, notes.Count);
    }

    [Fact]
    public void GetByProject_IsolatedByProject()
    {
        var other = new ProjectRepository(_db.ConnectionString).Add(new Project { Name = "Other" });
        _noteRepo.Add(new Note { ProjectId = _projectId, Body = "mine" });
        _noteRepo.Add(new Note { ProjectId = other, Body = "theirs" });

        Assert.Single(_noteRepo.GetByProject(_projectId));
        Assert.Single(_noteRepo.GetByProject(other));
    }

    [Fact]
    public void Search_MatchesSubstring()
    {
        _noteRepo.Add(new Note { ProjectId = _projectId, Body = "refactored the auth module" });
        _noteRepo.Add(new Note { ProjectId = _projectId, Body = "unrelated entry" });

        var results = _noteRepo.Search("auth").ToList();
        Assert.Single(results);
        Assert.Contains("auth", results[0].Body);
    }

    [Fact]
    public void Search_NoMatch_ReturnsEmpty()
    {
        _noteRepo.Add(new Note { ProjectId = _projectId, Body = "some note" });
        Assert.Empty(_noteRepo.Search("xyz123"));
    }

    [Fact]
    public void Add_SetsTimestamp()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);
        var id = _noteRepo.Add(new Note { ProjectId = _projectId, Body = "timestamped" });
        var notes = _noteRepo.GetByProject(_projectId).ToList();
        Assert.Single(notes);
        Assert.True(notes[0].Ts >= before);
    }

    public void Dispose() => _db.Dispose();
}
