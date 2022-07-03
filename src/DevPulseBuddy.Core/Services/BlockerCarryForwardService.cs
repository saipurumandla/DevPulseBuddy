using DevPulseBuddy.Core.Models;

namespace DevPulseBuddy.Core.Services;

public interface IBlockerCarryRepository
{
    IEnumerable<Blocker> GetOpen();
    void MarkCarried(int id);
    int Add(Blocker blocker);
}

public class BlockerCarryForwardService
{
    private readonly IBlockerCarryRepository _repo;

    public BlockerCarryForwardService(IBlockerCarryRepository repo)
    {
        _repo = repo;
    }

    public int CarryForwardAll()
    {
        var open = _repo.GetOpen().ToList();
        foreach (var blocker in open)
        {
            _repo.MarkCarried(blocker.Id);
            _repo.Add(new Blocker
            {
                ProjectId = blocker.ProjectId,
                TaskId = blocker.TaskId,
                Text = blocker.Text,
                Severity = blocker.Severity,
                Status = "open"
            });
        }
        return open.Count;
    }
}
