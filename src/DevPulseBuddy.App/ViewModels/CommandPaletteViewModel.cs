using System.Collections.ObjectModel;
using System.Windows;
using DevPulseBuddy.App.Views;
using DevPulseBuddy.App.Views.MeetingMode;
using DevPulseBuddy.App.Views.Standup;
using DevPulseBuddy.Core.Services;

namespace DevPulseBuddy.App.ViewModels;

public class PaletteCommand
{
    public string Label { get; init; } = "";
    public string Shortcut { get; init; } = "";
    public Action Action { get; init; } = () => { };
}

public class CommandPaletteViewModel : ViewModelBase
{
    private readonly Window _window;
    private ObservableCollection<PaletteCommand> _filteredCommands;
    private PaletteCommand? _selectedCommand;
    private string _searchText = "";
    private readonly List<PaletteCommand> _allCommands;

    public ObservableCollection<PaletteCommand> FilteredCommands
    {
        get => _filteredCommands;
        private set => Set(ref _filteredCommands, value);
    }

    public PaletteCommand? SelectedCommand
    {
        get => _selectedCommand;
        set => Set(ref _selectedCommand, value);
    }

    public string SearchText
    {
        get => _searchText;
        set { Set(ref _searchText, value); ApplyFilter(); }
    }

    public CommandPaletteViewModel(TimerService timerService, Window window)
    {
        _window = window;
        _allCommands = new List<PaletteCommand>
        {
            new() { Label = "Open standup generator",    Shortcut = "",               Action = () => new StandupView().Show() },
            new() { Label = "Start meeting mode",        Shortcut = "",               Action = () => new MeetingModeWindow(timerService).Show() },
            new() { Label = "Open note search",          Shortcut = "",               Action = () => new NoteSearchView().Show() },
            new() { Label = "View blockers",             Shortcut = "",               Action = () => new BlockerListView().Show() },
            new() { Label = "Add blocker",               Shortcut = "",               Action = () => new BlockerAddView(timerService).ShowDialog() },
            new() { Label = "Weekly report",             Shortcut = "",               Action = () => new WeeklyReportView().Show() },
            new() { Label = "Open settings",             Shortcut = "Tray → Settings", Action = () => new Settings.SettingsView().ShowDialog() },
        };
        _filteredCommands = new ObservableCollection<PaletteCommand>(_allCommands);
    }

    private void ApplyFilter()
    {
        var q = _searchText.Trim().ToLowerInvariant();
        var filtered = string.IsNullOrEmpty(q)
            ? _allCommands
            : _allCommands.Where(c => c.Label.ToLowerInvariant().Contains(q)).ToList();
        FilteredCommands = new ObservableCollection<PaletteCommand>(filtered);
        SelectedCommand = FilteredCommands.FirstOrDefault();
    }

    public void ExecuteSelected()
    {
        (_selectedCommand ?? FilteredCommands.FirstOrDefault())?.Action();
        _window.Close();
    }
}
