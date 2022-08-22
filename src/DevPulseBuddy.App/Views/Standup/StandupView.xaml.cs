using System.Windows;
using DevPulseBuddy.App.ViewModels;

namespace DevPulseBuddy.App.Views.Standup;

public partial class StandupView : Window
{
    public StandupView()
    {
        InitializeComponent();
        DataContext = new StandupViewModel();
    }
}
