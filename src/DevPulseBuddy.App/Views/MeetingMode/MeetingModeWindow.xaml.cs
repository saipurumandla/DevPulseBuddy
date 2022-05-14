using System.Windows;
using System.Windows.Input;
using DevPulseBuddy.App.ViewModels;
using DevPulseBuddy.Core.Services;

namespace DevPulseBuddy.App.Views.MeetingMode;

public partial class MeetingModeWindow : Window
{
    private readonly MeetingModeViewModel _vm;

    public MeetingModeWindow(TimerService timerService)
    {
        InitializeComponent();
        _vm = new MeetingModeViewModel(timerService);
        DataContext = _vm;

        Loaded += (_, _) => NoteInput.Focus();
    }

    private void NoteInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        if (_vm.AddNoteCommand.CanExecute(null))
            _vm.AddNoteCommand.Execute(null);
        NoteInput.Clear();
        NoteScroll.ScrollToBottom();
        e.Handled = true;
    }
}
