using System.Windows;
using System.Windows.Forms;
using DevPulseBuddy.App.ViewModels;

namespace DevPulseBuddy.App.Views;

public partial class ProjectsView : Window
{
    public ProjectsView()
    {
        InitializeComponent();
        DataContext = new ProjectsViewModel();
    }

    private void ColorButton_Click(object sender, RoutedEventArgs e)
    {
        var vm = (ProjectsViewModel)DataContext;

        using var dialog = new ColorDialog { AnyColor = true, FullOpen = true };

        try
        {
            var media = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(vm.NewColor);
            dialog.Color = System.Drawing.Color.FromArgb(media.R, media.G, media.B);
        }
        catch { }

        if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            vm.NewColor = $"#{dialog.Color.R:X2}{dialog.Color.G:X2}{dialog.Color.B:X2}";
    }
}
