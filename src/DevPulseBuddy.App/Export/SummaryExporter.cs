using System.IO;
using Microsoft.Win32;

namespace DevPulseBuddy.App.Export;

public static class SummaryExporter
{
    public static void ExportWithDialog(string text, DateTime day)
    {
        var dlg = new SaveFileDialog
        {
            FileName = $"standup-{day:yyyy-MM-dd}",
            DefaultExt = ".md",
            Filter = "Markdown (*.md)|*.md|Text (*.txt)|*.txt"
        };

        if (dlg.ShowDialog() != true)
            return;

        File.WriteAllText(dlg.FileName, text, System.Text.Encoding.UTF8);
    }
}
