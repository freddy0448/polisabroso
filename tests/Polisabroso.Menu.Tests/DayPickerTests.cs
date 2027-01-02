using System.Text.RegularExpressions;
using Polisabroso.Modules.Menu.Api;
using Polisabroso.Modules.Menu.UI.Components;

namespace Polisabroso.Menu.Tests;

public partial class DayPickerTests
{
    private static readonly DateOnly Today = new(2027, 1, 2);

    [Theory]
    [InlineData(0, "2026-12-30")]
    [InlineData(3, "2026-12-30")]
    [InlineData(-3, "2026-12-30")]
    [InlineData(4, "2027-01-06")]
    [InlineData(-4, "2026-12-23")]
    [InlineData(-11, "2026-12-16")]
    public async Task Strip_MovesInBlocksOfSevenAroundToday(int daysFromToday, string firstDay)
    {
        var days = DayLink().Matches(await RenderAsync(Today.AddDays(daysFromToday)))
            .Select(match => DateOnly.Parse(match.Groups[1].Value)).ToList();

        var first = DateOnly.Parse(firstDay);
        Assert.Equal(Enumerable.Range(0, 7).Select(first.AddDays), days);
    }

    [Fact]
    public async Task Strip_SaysWhichDaysHaveAMenu()
    {
        var html = await RenderAsync(Today);

        Assert.Contains("aria-label=\"viernes 1 de enero, sin menú\"", html);
        Assert.Contains("aria-label=\"sábado 2 de enero, hoy, 10 platos\"", html);
        Assert.Contains("aria-label=\"domingo 3 de enero, vacío\"", html);
    }

    [Fact]
    public async Task TodayButton_AppearsOnlyWhenTodayIsOutOfView()
    {
        Assert.DoesNotContain("href=\"menu/daily\"", await RenderAsync(Today.AddDays(3)));
        Assert.Contains("href=\"menu/daily\"", await RenderAsync(Today.AddDays(4)));
    }

    private static Task<string> RenderAsync(DateOnly date) =>
        ComponentRenderer.RenderAsync<DayPicker>(new Dictionary<string, object?>
        {
            [nameof(DayPicker.Date)] = date,
            [nameof(DayPicker.Today)] = Today,
            [nameof(DayPicker.Menus)] = new DailyMenuSummary[] { new(Today.AddDays(1), 0), new(Today, 10) }
        });

    [GeneratedRegex("class=\"day [^\"]*\" href=\"menu/daily/([^\"]+)\"")]
    private static partial Regex DayLink();
}
