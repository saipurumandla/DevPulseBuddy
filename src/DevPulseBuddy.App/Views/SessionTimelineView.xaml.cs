using System.Windows;
using DevPulseBuddy.App.ViewModels;

namespace DevPulseBuddy.App.Views;

public partial class SessionTimelineView : Window
{
    public SessionTimelineView()
    {
        InitializeComponent();
        DataContext = new SessionTimelineViewModel();
    }
}
