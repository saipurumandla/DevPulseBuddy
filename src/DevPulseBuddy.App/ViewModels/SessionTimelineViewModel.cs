using System.Collections.ObjectModel;
using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Data;
using DevPulseBuddy.Data.Repositories;

namespace DevPulseBuddy.App.ViewModels;

public class SessionGroup
{
    public TimeSession Session { get; }
    public IReadOnlyList<Note> Notes { get; }

    public DateTime StartTs => Session.StartTs;

    public string DurationLabel
    {
        get
        {
            if (Session.DurationSeconds is null) return "running";
            var t = TimeSpan.FromSeconds(Session.DurationSeconds.Value);
            return t.TotalHours >= 1 ? $"{(int)t.TotalHours}h {t.Minutes}m" : $"{t.Minutes}m";
        }
    }

    public SessionGroup(TimeSession session, IReadOnlyList<Note> notes)
    {
        Session = session;
        Notes = notes;
    }
}

public class SessionTimelineViewModel : ViewModelBase
{
    private readonly NoteRepository _noteRepo;
    private readonly TimeSessionRepository _sessionRepo;
    private readonly ProjectRepository _projectRepo;
    private ObservableCollection<Project> _projects = new();
    private ObservableCollection<SessionGroup> _sessionGroups = new();
    private Project? _selectedProject;

    public ObservableCollection<Project> Projects
    {
        get => _projects;
        private set => Set(ref _projects, value);
    }

    public ObservableCollection<SessionGroup> SessionGroups
    {
        get => _sessionGroups;
        private set => Set(ref _sessionGroups, value);
    }

    public Project? SelectedProject
    {
        get => _selectedProject;
        set { Set(ref _selectedProject, value); Reload(); }
    }

    public SessionTimelineViewModel()
    {
        var cs = DatabaseBootstrap.GetConnectionString();
        _noteRepo = new NoteRepository(cs);
        _sessionRepo = new TimeSessionRepository(cs);
        _projectRepo = new ProjectRepository(cs);
        Projects = new ObservableCollection<Project>(_projectRepo.GetAll());
    }

    private void Reload()
    {
        if (_selectedProject is null) { SessionGroups = new(); return; }

        var sessions = _sessionRepo.GetByProject(_selectedProject.Id);
        var groups = new ObservableCollection<SessionGroup>();
        foreach (var session in sessions)
        {
            var notes = _noteRepo.GetBySession(session.Id).ToList();
            groups.Add(new SessionGroup(session, notes));
        }
        SessionGroups = groups;
    }
}
