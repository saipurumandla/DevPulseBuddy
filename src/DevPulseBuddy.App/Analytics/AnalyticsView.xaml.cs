using System.Windows;
using DevPulseBuddy.App.ViewModels;

namespace DevPulseBuddy.App.Analytics;

public partial class AnalyticsView : Window
{
    public AnalyticsView()
    {
        InitializeComponent();
        DataContext = new AnalyticsViewModel();
    }
}
