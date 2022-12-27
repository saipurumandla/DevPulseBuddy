using System.Collections.ObjectModel;
using DevPulseBuddy.Core.Summaries;
using DevPulseBuddy.Data;
using DevPulseBuddy.Data.Repositories;

namespace DevPulseBuddy.App.ViewModels;

public class ChartRow
{
    public string Label { get; init; } = "";
    public string ValueLabel { get; init; } = "";
    public double BarWidth { get; init; }
}

public class AnalyticsViewModel : ViewModelBase
{
    public ObservableCollection<ChartRow> FocusTimeRows { get; } = new();
    public ObservableCollection<ChartRow> BlockerRows { get; } = new();

    public AnalyticsViewModel()
    {
        var cs = DatabaseBootstrap.GetConnectionString();
        LoadFocusTime(cs);
        LoadBlockerTrend(cs);
    }

    private void LoadFocusTime(string cs)
    {
        var weekStart = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1);
        var service = new WeeklyReportService(new DbWeeklyReportDataSource(cs));
        var report = service.BuildReport(weekStart);
        if (report.Count == 0) return;

        var maxSeconds = report.Max(r => r.TotalSeconds);
        const double maxBarWidth = 280.0;

        foreach (var row in report)
        {
            FocusTimeRows.Add(new ChartRow
            {
                Label = row.ProjectName,
                ValueLabel = row.TotalLabel,
                BarWidth = maxSeconds > 0 ? (row.TotalSeconds / (double)maxSeconds) * maxBarWidth : 0
            });
        }
    }

    private void LoadBlockerTrend(string cs)
    {
        var blockerRepo = new BlockerRepository(cs);
        var allBlockers = blockerRepo.GetOpen().ToList();

        var days = Enumerable.Range(0, 7)
            .Select(i => DateTime.Today.AddDays(-i))
            .Reverse()
            .ToList();

        const double maxBarWidth = 280.0;
        var maxCount = 1;

        var counts = days.Select(d => (
            day: d,
            count: allBlockers.Count(b => b.OpenedTs.Date <= d.Date && (b.ResolvedTs is null || b.ResolvedTs.Value.Date > d.Date))
        )).ToList();

        if (counts.Any()) maxCount = Math.Max(1, counts.Max(c => c.count));

        foreach (var (day, count) in counts)
        {
            BlockerRows.Add(new ChartRow
            {
                Label = day.ToString("ddd M/d"),
                ValueLabel = count.ToString(),
                BarWidth = (count / (double)maxCount) * maxBarWidth
            });
        }
    }
}
