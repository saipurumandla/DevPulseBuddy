using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Data;
using DevPulseBuddy.Data.Repositories;

namespace DevPulseBuddy.App.ViewModels;

public class TasksViewModel : ViewModelBase
{
    private readonly TaskRepository _taskRepo;
    private readonly ProjectRepository _projectRepo;
    private ObservableCollection<ProjectTask> _tasks = new();
    private ObservableCollection<Project> _projects = new();
    private ProjectTask? _selected;
    private Project? _selectedProject;
    private string _newTitle = "";

    public ObservableCollection<ProjectTask> Tasks
    {
        get => _tasks;
        private set => Set(ref _tasks, value);
    }

    public ObservableCollection<Project> Projects
    {
        get => _projects;
        private set => Set(ref _projects, value);
    }

    public ProjectTask? Selected
    {
        get => _selected;
        set { Set(ref _selected, value); OnPropertyChanged(nameof(HasSelection)); }
    }

    public Project? SelectedProject
    {
        get => _selectedProject;
        set { Set(ref _selectedProject, value); ReloadTasks(); }
    }

    public string NewTitle
    {
        get => _newTitle;
        set => Set(ref _newTitle, value);
    }

    public bool HasSelection => _selected != null;

    public ICommand AddCommand { get; }
    public ICommand CompleteCommand { get; }

    public TasksViewModel()
    {
        var cs = DatabaseBootstrap.GetConnectionString();
        _taskRepo = new TaskRepository(cs);
        _projectRepo = new ProjectRepository(cs);
        AddCommand = new RelayCommand(AddTask, () => SelectedProject != null && !string.IsNullOrWhiteSpace(NewTitle));
        CompleteCommand = new RelayCommand(CompleteSelected, () => HasSelection);
        Projects = new ObservableCollection<Project>(_projectRepo.GetAll());
    }

    public TasksViewModel(TaskRepository taskRepo, ProjectRepository projectRepo)
    {
        _taskRepo = taskRepo;
        _projectRepo = projectRepo;
        AddCommand = new RelayCommand(AddTask, () => SelectedProject != null && !string.IsNullOrWhiteSpace(NewTitle));
        CompleteCommand = new RelayCommand(CompleteSelected, () => HasSelection);
        Projects = new ObservableCollection<Project>(_projectRepo.GetAll());
    }

    private void ReloadTasks()
    {
        if (_selectedProject is null) { Tasks = new(); return; }
        Tasks = new ObservableCollection<ProjectTask>(_taskRepo.GetByProject(_selectedProject.Id));
    }

    private void AddTask()
    {
        var title = NewTitle.Trim();
        if (title.Length > 200)
        {
            MessageBox.Show("Task title must be 200 characters or less.", "Validation");
            return;
        }
        _taskRepo.Add(new ProjectTask { ProjectId = _selectedProject!.Id, Title = title });
        NewTitle = "";
        ReloadTasks();
    }

    private void CompleteSelected()
    {
        if (_selected is null) return;
        _taskRepo.Complete(_selected.Id);
        Selected = null;
        ReloadTasks();
    }
}
