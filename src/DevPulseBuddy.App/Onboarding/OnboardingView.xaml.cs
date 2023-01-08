using System.Windows;
using DevPulseBuddy.App.ViewModels;

namespace DevPulseBuddy.App.Onboarding;

public partial class OnboardingView : Window
{
    public OnboardingView()
    {
        InitializeComponent();
        DataContext = new OnboardingViewModel();
    }

    private void DoneButton_Click(object sender, RoutedEventArgs e)
    {
        ((OnboardingViewModel)DataContext).MarkComplete();
        Close();
    }
}
