using System.Windows;
using DevPulseBuddy.App.ViewModels;
using DevPulseBuddy.Core.Services;

namespace DevPulseBuddy.App.Views.Standup;

public partial class EndOfDaySummaryView : Window
{
    public EndOfDaySummaryView(TimerService timerService)
    {
        InitializeComponent();
        DataContext = new EndOfDaySummaryViewModel(timerService);
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
}
