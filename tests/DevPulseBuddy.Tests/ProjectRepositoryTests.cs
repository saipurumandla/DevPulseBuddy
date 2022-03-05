using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Data.Repositories;
using DevPulseBuddy.Tests.Helpers;

namespace DevPulseBuddy.Tests;

public class ProjectRepositoryTests : IDisposable
{
    private readonly TestDatabase _db;
    private readonly ProjectRepository _repo;

    public ProjectRepositoryTests()
    {
        _db = new TestDatabase();
        _repo = new ProjectRepository(_db.ConnectionString);
    }

    [Fact]
    public void Add_ValidProject_AssignsId()
    {
        var id = _repo.Add(new Project { Name = "Alpha", Color = "#FF0000" });
        Assert.True(id > 0);
    }

    [Fact]
    public void GetAll_ReturnsOnlyActive()
    {
        _repo.Add(new Project { Name = "Active" });
        var id = _repo.Add(new Project { Name = "Archived" });
        _repo.Archive(id);

        var projects = _repo.GetAll().ToList();
        Assert.Single(projects);
        Assert.Equal("Active", projects[0].Name);
    }

    [Fact]
    public void GetById_ExistingId_ReturnsProject()
    {
        var id = _repo.Add(new Project { Name = "Beta", Color = "#00FF00" });
        var project = _repo.GetById(id);

        Assert.NotNull(project);
        Assert.Equal("Beta", project!.Name);
        Assert.Equal("#00FF00", project.Color);
    }

    [Fact]
    public void GetById_MissingId_ReturnsNull()
    {
        var result = _repo.GetById(9999);
        Assert.Null(result);
    }

    [Fact]
    public void Update_ChangesNameAndColor()
    {
        var id = _repo.Add(new Project { Name = "Old Name", Color = "#111111" });
        _repo.Update(new Project { Id = id, Name = "New Name", Color = "#222222" });

        var updated = _repo.GetById(id)!;
        Assert.Equal("New Name", updated.Name);
        Assert.Equal("#222222", updated.Color);
    }

    [Fact]
    public void Archive_HidesFromDefault()
    {
        var id = _repo.Add(new Project { Name = "ToArchive" });
        _repo.Archive(id);

        Assert.Empty(_repo.GetAll());
        Assert.Single(_repo.GetAll(includeArchived: true));
    }

    [Fact]
    public void NameExists_CaseInsensitive_DetectsDuplicate()
    {
        _repo.Add(new Project { Name = "MyProject" });
        Assert.True(_repo.NameExists("myproject"));
        Assert.True(_repo.NameExists("MYPROJECT"));
    }

    [Fact]
    public void NameExists_ExcludeId_AllowsSelfUpdate()
    {
        var id = _repo.Add(new Project { Name = "Existing" });
        Assert.False(_repo.NameExists("Existing", excludeId: id));
    }

    public void Dispose() => _db.Dispose();
}
