using System.Windows;
using DevPulseBuddy.App.ViewModels;

namespace DevPulseBuddy.App.Views;

public partial class TasksView : Window
{
    public TasksView()
    {
        InitializeComponent();
        DataContext = new TasksViewModel();
    }
}
