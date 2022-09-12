using System.Collections.ObjectModel;
using System.Windows.Input;
using DevPulseBuddy.Core.Summaries;
using DevPulseBuddy.Data;
using DevPulseBuddy.Data.Repositories;

namespace DevPulseBuddy.App.ViewModels;

public class WeeklyReportViewModel : ViewModelBase
{
    private readonly WeeklyReportService _service;
    private ObservableCollection<WeeklyProjectSummary> _projects = new();
    private string _weekLabel = "";

    public ObservableCollection<WeeklyProjectSummary> Projects
    {
        get => _projects;
        private set => Set(ref _projects, value);
    }

    public string WeekLabel
    {
        get => _weekLabel;
        private set => Set(ref _weekLabel, value);
    }

    public ICommand ThisWeekCommand { get; }
    public ICommand LastWeekCommand { get; }

    public WeeklyReportViewModel()
    {
        var cs = DatabaseBootstrap.GetConnectionString();
        _service = new WeeklyReportService(new DbWeeklyReportDataSource(cs));
        ThisWeekCommand = new RelayCommand(() => Load(ThisWeekStart()));
        LastWeekCommand = new RelayCommand(() => Load(ThisWeekStart().AddDays(-7)));
        Load(ThisWeekStart());
    }

    private void Load(DateTime weekStart)
    {
        var report = _service.BuildReport(weekStart);
        Projects = new ObservableCollection<WeeklyProjectSummary>(report);
        WeekLabel = $"{weekStart:MMM d} – {weekStart.AddDays(6):MMM d}";
    }

    private static DateTime ThisWeekStart()
    {
        var today = DateTime.Today;
        var diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
        return today.AddDays(-diff);
    }
}
