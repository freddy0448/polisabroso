using Microsoft.AspNetCore.Components;
using Polisabroso.Modules.Menu.Api;

namespace Polisabroso.Modules.Menu.UI.Components;

/// <summary>
/// Moves between daily menus. Every day is a link, so the browser's back button works.
/// </summary>
public partial class DayPicker : ComponentBase
{
    private const int DaysShown = 7;

    [Inject] private NavigationManager Navigation { get; set; } = default!;

    [Parameter, EditorRequired] public DateOnly Date { get; set; }
    [Parameter, EditorRequired] public DateOnly Today { get; set; }
    [Parameter, EditorRequired] public IReadOnlyList<DailyMenuSummary> Menus { get; set; } = [];

    /// <summary>
    /// The days move in blocks of seven with today in the middle of the first one, so tomorrow is always in view.
    /// </summary>
    private DateOnly FirstDay
    {
        get
        {
            var firstOfTodaysBlock = Today.AddDays(-DaysShown / 2);
            var blocks = Math.Floor((Date.DayNumber - firstOfTodaysBlock.DayNumber) / (double)DaysShown);
            return firstOfTodaysBlock.AddDays((int)blocks * DaysShown);
        }
    }

    private DateOnly LastDay => FirstDay.AddDays(DaysShown - 1);

    private string CurrentDay => MenuDates.Relative(Date, Today) is { } relative
        ? $"{MenuDates.Capitalize(relative)}, {MenuDates.DayAndMonth(Date)}"
        : MenuDates.Capitalize(MenuDates.DayAndMonth(Date));

    private static string Link(DateOnly date) => $"menu/daily/{MenuDates.ToRoute(date)}";

    private string Describe(DateOnly day) =>
        $"{MenuDates.DayAndMonth(day)}{(day == Today ? ", hoy" : null)}, {DishesOn(day).ToLowerInvariant()}";

    private string DishesOn(DateOnly day) => Menus.FirstOrDefault(menu => menu.Date == day) switch
    {
        null => "Sin menú",
        { DishCount: 0 } => "Vacío",
        var menu => MenuText.Dishes(menu.DishCount)
    };

    private void GoToDate(ChangeEventArgs args)
    {
        if (MenuDates.Parse(args.Value as string) is { } date)
        {
            Navigation.NavigateTo(Link(date));
        }
    }
}
