using DevPulseBuddy.Core.Models;
using DevPulseBuddy.Core.Summaries;

namespace DevPulseBuddy.Tests;

public class StandupTemplateTests
{
    private static DailySummary MakeSummary() => new()
    {
        Day = new DateTime(2022, 8, 15),
        YesterdayMd = "- Completed: login refactor",
        TodayMd = "- Write tests for auth module",
        BlockersMd = "- [HIGH] OAuth service down"
    };

    [Fact]
    public void Concise_IncludesAllThreeSections()
    {
        var text = StandupTemplate.Render(MakeSummary(), StandupStyle.Concise);
        Assert.Contains("Yesterday", text);
        Assert.Contains("Today", text);
        Assert.Contains("Blockers", text);
    }

    [Fact]
    public void Detailed_IncludesDateHeader()
    {
        var text = StandupTemplate.Render(MakeSummary(), StandupStyle.Detailed);
        Assert.Contains("## Standup", text);
        Assert.Contains("Monday, August 15", text);
    }

    [Fact]
    public void Concise_OmitsBlockerSection_WhenNone()
    {
        var summary = MakeSummary();
        summary.BlockersMd = "- None";
        var text = StandupTemplate.Render(summary, StandupStyle.Concise);
        Assert.DoesNotContain("Blockers", text);
    }

    [Fact]
    public void SameInput_ProducesSameOutput()
    {
        var s = MakeSummary();
        var a = StandupTemplate.Render(s, StandupStyle.Concise);
        var b = StandupTemplate.Render(s, StandupStyle.Concise);
        Assert.Equal(a, b);
    }
}
