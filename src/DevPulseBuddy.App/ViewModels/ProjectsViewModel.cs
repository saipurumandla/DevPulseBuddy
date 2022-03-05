using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Data;
using DevPulseBuddy.Data.Repositories;

namespace DevPulseBuddy.App.ViewModels;

public class ProjectsViewModel : ViewModelBase
{
    private readonly ProjectRepository _repo;
    private ObservableCollection<Project> _projects = new();
    private Project? _selected;
    private string _newName = "";
    private string _newColor = "#4A90E2";

    public ObservableCollection<Project> Projects
    {
        get => _projects;
        private set => Set(ref _projects, value);
    }

    public Project? Selected
    {
        get => _selected;
        set { Set(ref _selected, value); OnPropertyChanged(nameof(HasSelection)); }
    }

    public string NewName
    {
        get => _newName;
        set => Set(ref _newName, value);
    }

    public string NewColor
    {
        get => _newColor;
        set => Set(ref _newColor, value);
    }

    public bool HasSelection => _selected != null;

    public ICommand AddCommand { get; }
    public ICommand ArchiveCommand { get; }

    public ProjectsViewModel()
    {
        _repo = new ProjectRepository(DatabaseBootstrap.GetConnectionString());
        AddCommand = new RelayCommand(AddProject, CanAdd);
        ArchiveCommand = new RelayCommand(ArchiveSelected, () => HasSelection);
        Reload();
    }

    public ProjectsViewModel(ProjectRepository repo)
    {
        _repo = repo;
        AddCommand = new RelayCommand(AddProject, CanAdd);
        ArchiveCommand = new RelayCommand(ArchiveSelected, () => HasSelection);
        Reload();
    }

    public void Reload()
    {
        Projects = new ObservableCollection<Project>(_repo.GetAll());
    }

    private bool CanAdd() => !string.IsNullOrWhiteSpace(NewName);

    private void AddProject()
    {
        var name = NewName.Trim();

        if (name.Length > 100)
        {
            MessageBox.Show("Project name must be 100 characters or less.", "Validation");
            return;
        }

        if (_repo.NameExists(name))
        {
            MessageBox.Show($"A project named '{name}' already exists.", "Validation");
            return;
        }

        _repo.Add(new Project { Name = name, Color = NewColor });
        NewName = "";
        Reload();
    }

    private void ArchiveSelected()
    {
        if (_selected is null) return;
        _repo.Archive(_selected.Id);
        Selected = null;
        Reload();
    }
}
