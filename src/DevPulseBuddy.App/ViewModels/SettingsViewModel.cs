using System.Windows;
using System.Windows.Input;
using DevPulseBuddy.Core.Infrastructure;

namespace DevPulseBuddy.App.ViewModels;

public class SettingsViewModel : ViewModelBase
{
    private readonly SettingsRepository _repo;
    private AppSettings _settings;

    public bool StartOnLogin
    {
        get => _settings.StartOnLogin;
        set
        {
            _settings.StartOnLogin = value;
            if (value) StartupManager.Enable();
            else StartupManager.Disable();
            OnPropertyChanged();
        }
    }

    public bool MinimizeToTrayOnClose
    {
        get => _settings.MinimizeToTrayOnClose;
        set { _settings.MinimizeToTrayOnClose = value; OnPropertyChanged(); }
    }

    public string StandupTime
    {
        get => _settings.StandupTime;
        set { _settings.StandupTime = value; OnPropertyChanged(); }
    }

    public string EodTime
    {
        get => _settings.EodTime;
        set { _settings.EodTime = value; OnPropertyChanged(); }
    }

    public string DefaultStandupStyle
    {
        get => _settings.DefaultStandupStyle;
        set { _settings.DefaultStandupStyle = value; OnPropertyChanged(); }
    }

    public IReadOnlyList<string> StandupStyles { get; } = new[] { "Concise", "Detailed" };

    public ICommand SaveCommand { get; }

    public SettingsViewModel()
    {
        _repo = new SettingsRepository();
        _settings = _repo.Load();
        _settings.StartOnLogin = StartupManager.IsStartupEnabled();
        SaveCommand = new RelayCommand(Save);
    }

    private void Save()
    {
        _repo.Save(_settings);
        MessageBox.Show("Settings saved.", "DevPulse Buddy");
    }
}
