using System.Collections.ObjectModel;
using System.Windows.Input;
using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Core.Services;
using DevPulseBuddy.Data;
using DevPulseBuddy.Data.Repositories;

namespace DevPulseBuddy.App.ViewModels;

public class MeetingModeViewModel : ViewModelBase
{
    private readonly NoteRepository _noteRepo;
    private readonly TimerService _timerService;
    private ObservableCollection<Note> _notes = new();
    private string _meetingTag = "";
    private string _noteText = "";

    public ObservableCollection<Note> Notes
    {
        get => _notes;
        private set => Set(ref _notes, value);
    }

    public string MeetingTag
    {
        get => _meetingTag;
        set => Set(ref _meetingTag, value);
    }

    public string NoteText
    {
        get => _noteText;
        set => Set(ref _noteText, value);
    }

    public string ContextInfo
    {
        get
        {
            var session = _timerService.ActiveSession;
            return session is not null
                ? $"Project #{session.ProjectId} · Session #{session.Id}"
                : "No active session — notes will be unlinked";
        }
    }

    public ICommand AddNoteCommand { get; }

    public MeetingModeViewModel(TimerService timerService)
    {
        _timerService = timerService;
        _noteRepo = new NoteRepository(DatabaseBootstrap.GetConnectionString());
        AddNoteCommand = new RelayCommand(AddNote, () => !string.IsNullOrWhiteSpace(NoteText));
    }

    private void AddNote()
    {
        var body = NoteText.Trim();
        if (body.Length == 0) return;

        var session = _timerService.ActiveSession;
        var note = new Note
        {
            ProjectId = session?.ProjectId ?? 0,
            TaskId = session?.TaskId,
            SessionId = session?.Id,
            Body = body,
            MeetingTag = string.IsNullOrWhiteSpace(MeetingTag) ? null : MeetingTag.Trim()
        };

        var id = _noteRepo.Add(note);
        note.Id = id;
        Notes.Add(note);
        NoteText = "";
    }
}
