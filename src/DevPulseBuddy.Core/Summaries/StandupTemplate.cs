using System.Text;
using DevPulseBuddy.Core.Models;

namespace DevPulseBuddy.Core.Summaries;

public enum StandupStyle { Concise, Detailed }

public static class StandupTemplate
{
    public static string Render(DailySummary summary, StandupStyle style)
    {
        return style switch
        {
            StandupStyle.Concise => RenderConcise(summary),
            StandupStyle.Detailed => RenderDetailed(summary),
            _ => RenderConcise(summary)
        };
    }

    private static string RenderConcise(DailySummary s)
    {
        var sb = new StringBuilder();
        sb.AppendLine("**Yesterday:**");
        sb.AppendLine(s.YesterdayMd);
        sb.AppendLine();
        sb.AppendLine("**Today:**");
        sb.AppendLine(s.TodayMd);
        if (s.BlockersMd != "- None" && !string.IsNullOrWhiteSpace(s.BlockersMd))
        {
            sb.AppendLine();
            sb.AppendLine("**Blockers:**");
            sb.AppendLine(s.BlockersMd);
        }
        return sb.ToString().TrimEnd();
    }

    private static string RenderDetailed(DailySummary s)
    {
        var sb = new StringBuilder();
        var dateLabel = s.Day.ToString("dddd, MMMM d");
        sb.AppendLine($"## Standup — {dateLabel}");
        sb.AppendLine();
        sb.AppendLine("### Yesterday");
        sb.AppendLine(s.YesterdayMd);
        sb.AppendLine();
        sb.AppendLine("### Today");
        sb.AppendLine(s.TodayMd);
        sb.AppendLine();
        sb.AppendLine("### Blockers");
        sb.AppendLine(s.BlockersMd);
        return sb.ToString().TrimEnd();
    }
}
