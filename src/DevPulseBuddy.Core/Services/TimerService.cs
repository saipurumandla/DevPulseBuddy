using DevPulseBuddy.Core.Models;

namespace DevPulseBuddy.Core.Services;

public interface ISessionRepository
{
    int OpenSession(TimeSession session);
    void CloseSession(int id);
    TimeSession? GetOpenSession();
}

public class TimerService
{
    private readonly ISessionRepository _sessionRepo;
    private TimeSession? _activeSession;

    public bool IsRunning => _activeSession is not null;
    public TimeSession? ActiveSession => _activeSession;

    public TimerService(ISessionRepository sessionRepo)
    {
        _sessionRepo = sessionRepo;
        _activeSession = _sessionRepo.GetOpenSession();
    }

    public void Start(int projectId, int? taskId = null, string source = "manual")
    {
        if (_activeSession is not null)
            throw new InvalidOperationException("A session is already running. Stop the current session before starting a new one.");

        var session = new TimeSession
        {
            ProjectId = projectId,
            TaskId = taskId,
            Source = source
        };
        var id = _sessionRepo.OpenSession(session);
        session.Id = id;
        _activeSession = session;
    }

    public void Stop()
    {
        if (_activeSession is null)
            throw new InvalidOperationException("No active session to stop.");

        _sessionRepo.CloseSession(_activeSession.Id);
        _activeSession = null;
    }

    public TimeSpan GetElapsed()
    {
        return _activeSession is null ? TimeSpan.Zero : DateTime.UtcNow - _activeSession.StartTs;
    }
}
