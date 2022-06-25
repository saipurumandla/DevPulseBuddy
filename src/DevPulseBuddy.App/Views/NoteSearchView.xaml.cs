using System.Windows;
using DevPulseBuddy.App.ViewModels;

namespace DevPulseBuddy.App.Views;

public partial class NoteSearchView : Window
{
    public NoteSearchView()
    {
        InitializeComponent();
        DataContext = new NoteSearchViewModel();
    }
}
