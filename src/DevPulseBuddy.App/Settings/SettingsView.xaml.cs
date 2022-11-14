using System.Windows;
using DevPulseBuddy.App.ViewModels;

namespace DevPulseBuddy.App.Settings;

public partial class SettingsView : Window
{
    public SettingsView()
    {
        InitializeComponent();
        DataContext = new SettingsViewModel();
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
}
