using System.Windows;
using System.Windows.Input;
using DevPulseBuddy.App.ViewModels;
using DevPulseBuddy.Core.Services;

namespace DevPulseBuddy.App.Views;

public partial class CommandPaletteWindow : Window
{
    private readonly CommandPaletteViewModel _vm;

    public CommandPaletteWindow(TimerService timerService)
    {
        InitializeComponent();
        _vm = new CommandPaletteViewModel(timerService, this);
        DataContext = _vm;
        Loaded += (_, _) => SearchBox.Focus();
    }

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Down)
        {
            CommandList.Focus();
            if (CommandList.Items.Count > 0)
                CommandList.SelectedIndex = 0;
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            Close();
            e.Handled = true;
        }
        else if (e.Key == Key.Enter)
        {
            _vm.ExecuteSelected();
            e.Handled = true;
        }
    }

    private void CommandList_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { _vm.ExecuteSelected(); e.Handled = true; }
        if (e.Key == Key.Escape) { Close(); e.Handled = true; }
    }
}
