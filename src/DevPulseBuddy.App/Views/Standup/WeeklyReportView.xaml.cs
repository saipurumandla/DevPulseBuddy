using System.Windows;
using DevPulseBuddy.App.ViewModels;

namespace DevPulseBuddy.App.Views.Standup;

public partial class WeeklyReportView : Window
{
    public WeeklyReportView()
    {
        InitializeComponent();
        DataContext = new WeeklyReportViewModel();
    }
}
