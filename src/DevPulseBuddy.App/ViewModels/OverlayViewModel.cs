namespace DevPulseBuddy.App.ViewModels;

public class OverlayViewModel : ViewModelBase
{
    private string _activeProjectName = "No project";
    private string _activeTaskName = "No task";
    private string _elapsedTime = "00:00:00";
    private bool _isTimerRunning;

    public string ActiveProjectName
    {
        get => _activeProjectName;
        set => Set(ref _activeProjectName, value);
    }

    public string ActiveTaskName
    {
        get => _activeTaskName;
        set => Set(ref _activeTaskName, value);
    }

    public string ElapsedTime
    {
        get => _elapsedTime;
        set => Set(ref _elapsedTime, value);
    }

    public bool IsTimerRunning
    {
        get => _isTimerRunning;
        set => Set(ref _isTimerRunning, value);
    }
}
