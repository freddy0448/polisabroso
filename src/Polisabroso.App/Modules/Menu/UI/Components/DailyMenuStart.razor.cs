using Microsoft.AspNetCore.Components;
using Polisabroso.Modules.Menu.Api;

namespace Polisabroso.Modules.Menu.UI.Components;

/// <summary>
/// Starts the menu of a date that has none, empty or from an earlier one. Set <c>@key</c> to the date.
/// </summary>
public partial class DailyMenuStart : ComponentBase
{
    private const int MaxSources = 30;

    private IReadOnlyList<DailyMenuDishView>? _copiedDishes;
    private DateOnly? _source;
    private bool _isCopy;
    private bool _isCreating;

    [Inject] private IDailyMenus DailyMenus { get; set; } = default!;
    [Inject] private ILogger<DailyMenuStart> Logger { get; set; } = default!;

    [Parameter, EditorRequired] public DateOnly Date { get; set; }
    [Parameter, EditorRequired] public DateOnly Today { get; set; }

    /// <summary>
    /// Every daily menu, newest first. Only earlier ones with dishes are offered.
    /// </summary>
    [Parameter, EditorRequired] public IReadOnlyList<DailyMenuSummary> Menus { get; set; } = [];

    /// <summary>
    /// Receives the date of the menu to copy, or null to start empty.
    /// </summary>
    [Parameter] public EventCallback<DateOnly?> OnCreate { get; set; }

    private IReadOnlyList<DailyMenuSummary> Sources =>
        [.. Menus.Where(menu => menu.Date < Date && menu.DishCount > 0).Take(MaxSources)];

    private string SourceDate
    {
        get => _source is { } source ? MenuDates.ToRoute(source) : string.Empty;
        set => _source = MenuDates.Parse(value);
    }

    private string PreviewCaption
    {
        get
        {
            var inactive = _copiedDishes!.Count(dish => !dish.IsActive);
            var copied = _copiedDishes!.Count - inactive;
            var caption = copied == 1 ? "Se copiará 1 plato" : $"Se copiarán {copied} platos";
            return inactive switch
            {
                0 => caption,
                1 => $"{caption}, sin 1 que ya no está activo",
                _ => $"{caption}, sin {inactive} que ya no están activos"
            };
        }
    }

    protected override async Task OnInitializedAsync()
    {
        _source = Sources.FirstOrDefault()?.Date;
        _isCopy = _source is not null;
        if (_isCopy)
        {
            await LoadSourceAsync();
        }
    }

    private async Task LoadSourceAsync()
    {
        if (_source is not { } source)
        {
            return;
        }

        try
        {
            var menu = await DailyMenus.FindAsync(source);
            if (source == _source)
            {
                _copiedDishes = menu?.Dishes;
            }
        }
        catch (Exception exception)
        {
            // The preview is optional: the menu can still be created without it.
            Logger.LogError(exception, "Unable to preview the menu to copy.");
            _copiedDishes = null;
        }
    }

    private async Task CreateAsync()
    {
        _isCreating = true;
        try
        {
            await OnCreate.InvokeAsync(_isCopy ? _source : null);
        }
        finally
        {
            _isCreating = false;
        }
    }

    private string DescribeSource(DailyMenuSummary source)
    {
        var day = MenuDates.DayAndMonth(source.Date);
        var label = MenuDates.Relative(source.Date, Today) is { } relative ? $"{relative}, {day}" : day;
        return $"{MenuDates.Capitalize(label)} ({MenuText.Dishes(source.DishCount)})";
    }
}
