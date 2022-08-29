using System.Windows;
using System.Windows.Input;
using DevPulseBuddy.App.Export;
using DevPulseBuddy.Core.Summaries;
using DevPulseBuddy.Data;
using DevPulseBuddy.Data.Repositories;

namespace DevPulseBuddy.App.ViewModels;

public class StandupViewModel : ViewModelBase
{
    private readonly DailySummaryRepository _summaryRepo;
    private readonly StandupGenerator _generator;
    private string _standupText = "";
    private string _selectedStyle = "Concise";
    private string _lastGenerated = "Not yet generated";

    public string StandupText
    {
        get => _standupText;
        set => Set(ref _standupText, value);
    }

    public string SelectedStyle
    {
        get => _selectedStyle;
        set => Set(ref _selectedStyle, value);
    }

    public string LastGenerated
    {
        get => _lastGenerated;
        private set => Set(ref _lastGenerated, value);
    }

    public IReadOnlyList<string> StyleOptions { get; } = new[] { "Concise", "Detailed" };

    public ICommand GenerateCommand { get; }
    public ICommand CopyCommand { get; }
    public ICommand ExportCommand { get; }

    public StandupViewModel()
    {
        var cs = DatabaseBootstrap.GetConnectionString();
        _summaryRepo = new DailySummaryRepository(cs);
        _generator = new StandupGenerator(new DbStandupDataSource(cs));

        GenerateCommand = new RelayCommand(GenerateStandup);
        CopyCommand = new RelayCommand(CopyToClipboard, () => !string.IsNullOrWhiteSpace(StandupText));
        ExportCommand = new RelayCommand(Export, () => !string.IsNullOrWhiteSpace(StandupText));
    }

    private void GenerateStandup()
    {
        var summary = _generator.Generate(DateTime.Today);
        _summaryRepo.Upsert(summary);

        var style = _selectedStyle == "Detailed" ? StandupStyle.Detailed : StandupStyle.Concise;
        StandupText = StandupTemplate.Render(summary, style);
        LastGenerated = $"Generated at {DateTime.Now:HH:mm}";
    }

    private void CopyToClipboard()
    {
        Clipboard.SetText(StandupText);
    }

    private void Export()
    {
        SummaryExporter.ExportWithDialog(StandupText, DateTime.Today);
    }
}
