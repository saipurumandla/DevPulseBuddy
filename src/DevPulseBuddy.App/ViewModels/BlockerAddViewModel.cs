using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Core.Services;
using DevPulseBuddy.Data;
using DevPulseBuddy.Data.Repositories;

namespace DevPulseBuddy.App.ViewModels;

public class BlockerAddViewModel : ViewModelBase
{
    private readonly BlockerRepository _blockerRepo;
    private readonly TaskRepository _taskRepo;
    private readonly TimerService _timerService;
    private ObservableCollection<Project> _projects = new();
    private ObservableCollection<ProjectTask> _tasks = new();
    private Project? _selectedProject;
    private ProjectTask? _selectedTask;
    private string _blockerText = "";
    private string _selectedSeverity = "medium";

    public IReadOnlyList<string> SeverityOptions { get; } = new[] { "low", "medium", "high" };

    public string SelectedSeverity
    {
        get => _selectedSeverity;
        set => Set(ref _selectedSeverity, value);
    }

    public ObservableCollection<Project> Projects
    {
        get => _projects;
        private set => Set(ref _projects, value);
    }

    public ObservableCollection<ProjectTask> Tasks
    {
        get => _tasks;
        private set => Set(ref _tasks, value);
    }

    public Project? SelectedProject
    {
        get => _selectedProject;
        set { Set(ref _selectedProject, value); LoadTasks(); }
    }

    public ProjectTask? SelectedTask
    {
        get => _selectedTask;
        set => Set(ref _selectedTask, value);
    }

    public string BlockerText
    {
        get => _blockerText;
        set => Set(ref _blockerText, value);
    }

    public ICommand AddCommand { get; }

    public BlockerAddViewModel(TimerService timerService)
    {
        _timerService = timerService;
        var cs = DatabaseBootstrap.GetConnectionString();
        _blockerRepo = new BlockerRepository(cs);
        _taskRepo = new TaskRepository(cs);

        AddCommand = new RelayCommand(AddBlocker, () => SelectedProject != null && !string.IsNullOrWhiteSpace(BlockerText));

        var projectRepo = new ProjectRepository(cs);
        Projects = new ObservableCollection<Project>(projectRepo.GetAll());

        var session = _timerService.ActiveSession;
        if (session is not null)
            SelectedProject = Projects.FirstOrDefault(p => p.Id == session.ProjectId);
    }

    private void LoadTasks()
    {
        Tasks = _selectedProject is null
            ? new ObservableCollection<ProjectTask>()
            : new ObservableCollection<ProjectTask>(_taskRepo.GetByProject(_selectedProject.Id));
    }

    private void AddBlocker()
    {
        var text = BlockerText.Trim();
        if (text.Length > 500)
        {
            MessageBox.Show("Blocker text must be 500 characters or less.", "Validation");
            return;
        }

        var severity = _selectedSeverity;
        if (severity != "low" && severity != "medium" && severity != "high")
            severity = "medium";

        _blockerRepo.Add(new Blocker
        {
            ProjectId = _selectedProject!.Id,
            TaskId = _selectedTask?.Id,
            Text = text,
            Severity = severity
        });
        BlockerText = "";
        MessageBox.Show("Blocker added.", "DevPulse Buddy");
    }
}
