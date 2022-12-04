using System.Windows;
using System.Windows.Input;
using DevPulseBuddy.App.Export;
using DevPulseBuddy.App.Integrations;
using DevPulseBuddy.Core.Infrastructure;
using DevPulseBuddy.Core.Summaries;
using DevPulseBuddy.Data;
using DevPulseBuddy.Data.Repositories;

namespace DevPulseBuddy.App.ViewModels;

public class StandupViewModel : ViewModelBase
{
    private readonly DailySummaryRepository _summaryRepo;
    private readonly StandupGenerator _generator;
    private readonly SlackWebhookPublisher _slack;
    private readonly SettingsRepository _settingsRepo;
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
    public ICommand PostToSlackCommand { get; }

    public StandupViewModel()
    {
        var cs = DatabaseBootstrap.GetConnectionString();
        _summaryRepo = new DailySummaryRepository(cs);
        _generator = new StandupGenerator(new DbStandupDataSource(cs));
        _slack = new SlackWebhookPublisher();
        _settingsRepo = new SettingsRepository();

        GenerateCommand = new RelayCommand(GenerateStandup);
        CopyCommand = new RelayCommand(CopyToClipboard, () => !string.IsNullOrWhiteSpace(StandupText));
        ExportCommand = new RelayCommand(Export, () => !string.IsNullOrWhiteSpace(StandupText));
        PostToSlackCommand = new RelayCommand(PostToSlack, () => !string.IsNullOrWhiteSpace(StandupText));
    }

    private void GenerateStandup()
    {
        var summary = _generator.Generate(DateTime.Today);
        _summaryRepo.Upsert(summary);

        var style = _selectedStyle == "Detailed" ? StandupStyle.Detailed : StandupStyle.Concise;
        StandupText = StandupTemplate.Render(summary, style);
        LastGenerated = $"Generated at {DateTime.Now:HH:mm}";
    }

    private void CopyToClipboard() => Clipboard.SetText(StandupText);

    private void Export() => SummaryExporter.ExportWithDialog(StandupText, DateTime.Today);

    private async void PostToSlack()
    {
        var settings = _settingsRepo.Load();
        if (string.IsNullOrWhiteSpace(settings.SlackWebhookUrl))
        {
            MessageBox.Show("No Slack webhook URL configured. Add one in Settings.", "DevPulse Buddy");
            return;
        }

        var ok = await _slack.PostAsync(settings.SlackWebhookUrl, StandupText);
        MessageBox.Show(ok ? "Posted to Slack." : "Failed to post to Slack. Check the log.", "DevPulse Buddy");
    }
}
