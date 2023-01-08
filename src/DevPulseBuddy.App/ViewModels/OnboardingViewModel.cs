using System.Collections.ObjectModel;
using DevPulseBuddy.Core.Infrastructure;

namespace DevPulseBuddy.App.ViewModels;

public class OnboardingStep : ViewModelBase
{
    private bool _isComplete;

    public string Title { get; init; } = "";
    public string Description { get; init; } = "";

    public bool IsComplete
    {
        get => _isComplete;
        set => Set(ref _isComplete, value);
    }
}

public class OnboardingViewModel : ViewModelBase
{
    private readonly SettingsRepository _settingsRepo;

    public ObservableCollection<OnboardingStep> Steps { get; } = new()
    {
        new() { Title = "Create your first project",        Description = "Right-click the tray icon → Projects → Add your first project." },
        new() { Title = "Add a task",                       Description = "Open Tasks from the tray menu and add a task to your project." },
        new() { Title = "Start the timer",                  Description = "Select a project and task in the overlay and press Start." },
        new() { Title = "Try quick note capture",           Description = "Press Ctrl+Shift+Space to jot a note while staying in your work." },
        new() { Title = "Generate your first standup",      Description = "Open Standup from the tray menu and press Generate." },
        new() { Title = "Set up reminders (optional)",      Description = "Open Settings to configure standup and end-of-day reminder times." },
    };

    public string ProgressLabel
    {
        get
        {
            var done = Steps.Count(s => s.IsComplete);
            return $"{done} / {Steps.Count} complete";
        }
    }

    public OnboardingViewModel()
    {
        _settingsRepo = new SettingsRepository();
        foreach (var step in Steps)
            step.PropertyChanged += (_, _) => OnPropertyChanged(nameof(ProgressLabel));
    }

    public static bool ShouldShow()
    {
        var repo = new SettingsRepository();
        var settings = repo.Load();
        return !settings.StartOnLogin && string.IsNullOrEmpty(settings.SlackWebhookUrl);
    }

    public void MarkComplete()
    {
        var settings = _settingsRepo.Load();
        settings.StandupTime = settings.StandupTime;
        _settingsRepo.Save(settings);
    }
}
