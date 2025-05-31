using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Core.Services;
using DevPulseBuddy.Data;
using DevPulseBuddy.Data.Repositories;

namespace DevPulseBuddy.App.ViewModels;

public class OverlayViewModel : ViewModelBase
{
    private readonly TimerService _timerService;
    private readonly TaskSwitchService _switchService;
    private readonly DailyTotalService _dailyTotalService;
    private readonly ProjectRepository _projectRepo;
    private readonly TaskRepository _taskRepo;
    private readonly DispatcherTimer _ticker;

    private ObservableCollection<Project> _projects = new();
    private ObservableCollection<ProjectTask> _tasks = new();
    private Project? _selectedProject;
    private ProjectTask? _selectedTask;
    private string _elapsedTime = "00:00:00";
    private bool _isTimerRunning;
    private bool _isPaused;
    private string _dailyTotal = "0m 0s";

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

    public string ElapsedTime
    {
        get => _elapsedTime;
        private set => Set(ref _elapsedTime, value);
    }

    public bool IsTimerRunning
    {
        get => _isTimerRunning;
        private set { Set(ref _isTimerRunning, value); OnPropertyChanged(nameof(StatusText)); }
    }

    public bool IsPaused
    {
        get => _isPaused;
        private set { Set(ref _isPaused, value); OnPropertyChanged(nameof(StatusText)); OnPropertyChanged(nameof(StartResumeLabel)); }
    }

    public string StartResumeLabel => _isPaused ? "▶  Resume" : "▶  Start";

    public string DailyTotal
    {
        get => _dailyTotal;
        private set => Set(ref _dailyTotal, value);
    }

    public string StatusText => _isPaused
        ? $"Paused  ·  Today: {_dailyTotal}"
        : _isTimerRunning
            ? $"Running  ·  Today: {_dailyTotal}"
            : $"Ready  ·  Today: {_dailyTotal}";

    public ICommand StartCommand { get; }
    public ICommand PauseCommand { get; }
    public ICommand StopCommand { get; }
    public ICommand SwitchCommand { get; }

    public OverlayViewModel(TimerService timerService)
    {
        var cs = DatabaseBootstrap.GetConnectionString();
        _projectRepo = new ProjectRepository(cs);
        _taskRepo = new TaskRepository(cs);
        var sessionRepo = new TimeSessionRepository(cs);
        _timerService = timerService;
        _switchService = new TaskSwitchService(_timerService);
        _dailyTotalService = new DailyTotalService(sessionRepo, _timerService);

        StartCommand = new RelayCommand(StartOrResume,
            () => (!IsTimerRunning || IsPaused) && SelectedProject != null);
        PauseCommand  = new RelayCommand(PauseTimer,  () => IsTimerRunning && !IsPaused);
        StopCommand   = new RelayCommand(StopTimer,   () => IsTimerRunning || IsPaused);
        SwitchCommand = new RelayCommand(SwitchTask,  () => (IsTimerRunning || IsPaused) && SelectedProject != null);

        _ticker = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _ticker.Tick += (_, _) => UpdateElapsed();

        Projects = new ObservableCollection<Project>(_projectRepo.GetAll());
        DailyTotal = _dailyTotalService.FormatTodayTotal();

        if (_timerService.IsRunning)
        {
            IsTimerRunning = true;
            _ticker.Start();
            RestoreActiveContext();
        }
    }

    public void RefreshProjects()
    {
        var currentId = _selectedProject?.Id;
        Projects = new ObservableCollection<Project>(_projectRepo.GetAll());
        if (currentId.HasValue)
            SelectedProject = Projects.FirstOrDefault(p => p.Id == currentId);
    }

    private void LoadTasks()
    {
        Tasks = _selectedProject is null
            ? new ObservableCollection<ProjectTask>()
            : new ObservableCollection<ProjectTask>(_taskRepo.GetByProject(_selectedProject.Id));
    }

    private void StartOrResume()
    {
        if (_isPaused)
        {
            _timerService.Resume();
            IsPaused = false;
            return;
        }

        if (_selectedProject is null) return;
        try
        {
            _timerService.Start(_selectedProject.Id, _selectedTask?.Id);
            IsTimerRunning = true;
            _ticker.Start();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Timer");
        }
    }

    private void PauseTimer()
    {
        _timerService.Pause();
        IsPaused = true;
        // ticker keeps firing; GetElapsed() returns frozen value while paused
    }

    private void StopTimer()
    {
        try
        {
            _timerService.Stop();
            IsTimerRunning = false;
            IsPaused = false;
            _ticker.Stop();
            // keep ElapsedTime showing the last session duration — don't reset to 00
            DailyTotal = _dailyTotalService.FormatTodayTotal();
            OnPropertyChanged(nameof(StatusText));
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Timer");
        }
    }

    private void SwitchTask()
    {
        if (_selectedProject is null) return;
        try
        {
            if (_isPaused) { _timerService.Resume(); IsPaused = false; }
            _switchService.SwitchTo(_selectedProject.Id, _selectedTask?.Id);
            IsTimerRunning = true;
            if (!_ticker.IsEnabled) _ticker.Start();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Switch");
        }
    }

    private void UpdateElapsed()
    {
        var elapsed = _timerService.GetElapsed();
        ElapsedTime = elapsed.ToString(@"hh\:mm\:ss");
        DailyTotal = _dailyTotalService.FormatTodayTotal();
        OnPropertyChanged(nameof(StatusText));
    }

    private void RestoreActiveContext()
    {
        var session = _timerService.ActiveSession;
        if (session is null) return;

        SelectedProject = Projects.FirstOrDefault(p => p.Id == session.ProjectId);
        if (SelectedProject != null)
        {
            LoadTasks();
            SelectedTask = Tasks.FirstOrDefault(t => t.Id == session.TaskId);
        }
        UpdateElapsed();
    }
}
