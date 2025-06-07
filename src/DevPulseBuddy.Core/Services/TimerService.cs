using DevPulseBuddy.Core.Models;

namespace DevPulseBuddy.Core.Services;

public interface ISessionRepository
{
    int OpenSession(TimeSession session);
    void CloseSession(int id, int? effectiveDurationSeconds = null);
    TimeSession? GetOpenSession();
}

public class TimerService
{
    private readonly ISessionRepository _sessionRepo;
    private TimeSession? _activeSession;
    private TimeSpan _pausedElapsed = TimeSpan.Zero;
    private DateTime? _pauseStart;

    public bool IsRunning => _activeSession is not null;
    public bool IsPaused { get; private set; }
    public TimeSession? ActiveSession => _activeSession;

    public TimerService(ISessionRepository sessionRepo)
    {
        _sessionRepo = sessionRepo;
        var session = _sessionRepo.GetOpenSession();
        if (session is not null)
        {
            var startUtc = session.StartTs.Kind == DateTimeKind.Utc
                ? session.StartTs
                : session.StartTs.ToUniversalTime();
            var age = DateTime.UtcNow - startUtc;

            if (age > TimeSpan.FromHours(4))
            {
                // Orphaned from a previous app instance — close without counting idle time
                _sessionRepo.CloseSession(session.Id, 0);
            }
            else
            {
                _activeSession = session;
            }
        }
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
        _pausedElapsed = TimeSpan.Zero;
        _pauseStart = null;
        IsPaused = false;
    }

    public void Pause()
    {
        if (_activeSession is null || IsPaused) return;
        _pauseStart = DateTime.UtcNow;
        IsPaused = true;
    }

    public void Resume()
    {
        if (_activeSession is null || !IsPaused) return;
        if (_pauseStart.HasValue)
            _pausedElapsed += DateTime.UtcNow - _pauseStart.Value;
        _pauseStart = null;
        IsPaused = false;
    }

    public void Stop()
    {
        if (_activeSession is null)
            throw new InvalidOperationException("No active session to stop.");

        if (IsPaused && _pauseStart.HasValue)
            _pausedElapsed += DateTime.UtcNow - _pauseStart.Value;

        var effective = (int)GetElapsed().TotalSeconds;
        _sessionRepo.CloseSession(_activeSession.Id, effective);

        _activeSession = null;
        IsPaused = false;
        _pausedElapsed = TimeSpan.Zero;
        _pauseStart = null;
    }

    public TimeSpan GetElapsed()
    {
        if (_activeSession is null) return TimeSpan.Zero;
        var now = IsPaused && _pauseStart.HasValue ? _pauseStart.Value : DateTime.UtcNow;
        return now - _activeSession.StartTs - _pausedElapsed;
    }
}
