using System.Windows;
using System.Windows.Input;
using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Core.Services;
using DevPulseBuddy.Data;
using DevPulseBuddy.Data.Repositories;

namespace DevPulseBuddy.App.Views;

public partial class QuickCaptureWindow : Window
{
    private readonly NoteRepository _noteRepo;
    private readonly TimerService _timerService;

    public QuickCaptureWindow(TimerService timerService)
    {
        InitializeComponent();
        _noteRepo = new NoteRepository(DatabaseBootstrap.GetConnectionString());
        _timerService = timerService;

        var session = _timerService.ActiveSession;
        ContextLabel.Text = session is not null
            ? $"Project #{session.ProjectId}  ·  Task #{session.TaskId?.ToString() ?? "none"}"
            : "No active session";

        Loaded += (_, _) => NoteInput.Focus();
    }

    private void NoteInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            SaveNote();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            Close();
        }
    }

    private void SaveNote()
    {
        var body = NoteInput.Text.Trim();
        if (body.Length == 0) { Close(); return; }
        if (body.Length > 2000) body = body[..2000];

        var session = _timerService.ActiveSession;
        _noteRepo.Add(new Note
        {
            ProjectId = session?.ProjectId ?? 0,
            TaskId = session?.TaskId,
            SessionId = session?.Id,
            Body = body
        });
        Close();
    }
}
