using System.Windows;
using DevPulseBuddy.App.ViewModels;

namespace DevPulseBuddy.App.Views;

public partial class BlockerListView : Window
{
    public BlockerListView()
    {
        InitializeComponent();
        DataContext = new BlockerListViewModel();
    }
}
