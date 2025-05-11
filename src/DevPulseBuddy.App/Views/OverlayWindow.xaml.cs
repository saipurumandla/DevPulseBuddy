using System.Windows;
using System.Windows.Input;
using DevPulseBuddy.App.ViewModels;
using DevPulseBuddy.Core.Services;

namespace DevPulseBuddy.App.Views;

public partial class OverlayWindow : Window
{
    public OverlayViewModel ViewModel { get; }

    public OverlayWindow(TimerService timerService)
    {
        InitializeComponent();
        ViewModel = new OverlayViewModel(timerService);
        DataContext = ViewModel;

        Left = SystemParameters.WorkArea.Right - Width - 20;
        Top = SystemParameters.WorkArea.Bottom - Height - 20;

        Activated += (_, _) => ViewModel.RefreshProjects();
    }

    private void DragBar_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
            DragMove();
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e) => Hide();
    private void CloseButton_Click(object sender, RoutedEventArgs e) => Hide();
}
