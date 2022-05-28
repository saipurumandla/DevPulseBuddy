using System.Windows;
using DevPulseBuddy.App.ViewModels;
using DevPulseBuddy.Core.Services;

namespace DevPulseBuddy.App.Views;

public partial class BlockerAddView : Window
{
    public BlockerAddView(TimerService timerService)
    {
        InitializeComponent();
        DataContext = new BlockerAddViewModel(timerService);
    }
}
