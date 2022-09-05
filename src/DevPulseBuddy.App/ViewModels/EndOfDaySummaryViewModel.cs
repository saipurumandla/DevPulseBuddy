using System.Collections.ObjectModel;
using System.Windows.Input;
using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Core.Services;
using DevPulseBuddy.Data;
using DevPulseBuddy.Data.Repositories;

namespace DevPulseBuddy.App.ViewModels;

public class EndOfDaySummaryViewModel : ViewModelBase
{
    private readonly BlockerCarryForwardService _carryForward;
    private ObservableCollection<Blocker> _openBlockers = new();

    public string DateLabel => DateTime.Now.ToString("dddd, MMMM d");

    public string TodayTotal { get; }

    public ObservableCollection<Blocker> OpenBlockers
    {
        get => _openBlockers;
        private set => Set(ref _openBlockers, value);
    }

    public ICommand CarryForwardCommand { get; }

    public EndOfDaySummaryViewModel(TimerService timerService)
    {
        var cs = DatabaseBootstrap.GetConnectionString();
        var sessionRepo = new TimeSessionRepository(cs);
        var blockerRepo = new BlockerRepository(cs);
        _carryForward = new BlockerCarryForwardService(blockerRepo);

        var dailyService = new DailyTotalService(sessionRepo, timerService);
        TodayTotal = dailyService.FormatTodayTotal();

        CarryForwardCommand = new RelayCommand(RunCarryForward);

        OpenBlockers = new ObservableCollection<Blocker>(blockerRepo.GetOpen());
    }

    private void RunCarryForward()
    {
        _carryForward.CarryForwardAll();
        OpenBlockers = new ObservableCollection<Blocker>();
    }
}
