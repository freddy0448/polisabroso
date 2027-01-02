using FluentResults;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Polisabroso.Modules.Menu.Api;
using Polisabroso.Shared.Time;

namespace Polisabroso.Modules.Menu.UI;

[Authorize]
public sealed partial class DailyMenuEditor : ComponentBase, IDisposable
{
    /// <summary>
    /// Saves one change at a time. Otherwise two quick clicks on a switch could be stored in the wrong order.
    /// </summary>
    private readonly SemaphoreSlim _changes = new(1, 1);

    private IReadOnlyList<DailyMenuSummary> _menus = [];
    private IReadOnlyList<DishView>? _catalog;
    private DailyMenuView? _menu;
    private MenuOfferView? _offer;
    private DailyMenuDishView? _removedDish;
    private DateOnly? _date;
    private ElementReference _addButton;
    private ElementReference _summary;
    private FocusTarget _focusTarget;
    private string _search = string.Empty;
    private string? _error;
    private string? _notice;
    private bool _isLoading;
    private bool _loadFailed;
    private int _loadVersion;
    private int _pendingChanges;

    private enum FocusTarget
    {
        None,
        AddButton,
        Summary
    }

    [Inject] private IDailyMenus DailyMenus { get; set; } = default!;
    [Inject] private IDishCatalog Catalog { get; set; } = default!;
    [Inject] private IMenuOffer MenuOffer { get; set; } = default!;
    [Inject] private BusinessClock Clock { get; set; } = default!;
    [Inject] private NavigationManager Navigation { get; set; } = default!;
    [Inject] private ILogger<DailyMenuEditor> Logger { get; set; } = default!;

    /// <summary>
    /// The date as yyyy-MM-dd. Without one the page shows today.
    /// </summary>
    [Parameter] public string? DateText { get; set; }

    private DateOnly Today => Clock.Today;

    private bool CanEdit => _menu is not null && !_loadFailed && _date >= Today;

    /// <summary>
    /// The picker is open while the catalog is loaded.
    /// </summary>
    private IReadOnlyList<DishView> AddableDishes =>
        [.. _catalog!.Where(dish => dish.IsActive && _menu!.Dishes.All(onMenu => onMenu.Id != dish.Id))];

    private IEnumerable<DailyMenuDishView> VisibleDishes =>
        _menu!.Dishes.Where(dish => CatalogSearch.Matches(dish.Name, _search));

    private IReadOnlyList<OfferedFoodServiceView> BlockedServices =>
        _offer?.FoodServices.Where(service => !service.CanBeSold).ToList() ?? [];

    private string BlockedText => BlockedServices.Count == 1
        ? $"No se puede vender {BlockedServices[0].Name}"
        : $"{BlockedServices.Count} servicios no se pueden vender";

    private string Summary
    {
        get
        {
            var soldOut = _menu!.Dishes.Count(dish => !dish.IsAvailable);
            var total = MenuText.Dishes(_menu.Dishes.Count);
            return soldOut == 0 ? total : $"{total}, {soldOut} {(soldOut == 1 ? "agotado" : "agotados")}";
        }
    }

    /// <summary>
    /// A bare "#offer" would lead to the home page, because links start at the site's root.
    /// </summary>
    private string OfferLink => $"menu/daily/{MenuDates.ToRoute(_date!.Value)}#offer";

    private EventCallback UndoCallback =>
        _removedDish is null ? default : EventCallback.Factory.Create(this, UndoRemoveAsync);

    protected override async Task OnParametersSetAsync()
    {
        var date = DateText is null ? Today : MenuDates.Parse(DateText);
        if (date == _date)
        {
            return;
        }

        _date = date;
        _menu = null;
        _offer = null;
        _catalog = null;
        _error = null;
        _search = string.Empty;
        ShowNotice(null);
        if (date is not null)
        {
            _isLoading = true;
            await LoadAsync();
        }
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        var target = _focusTarget;
        _focusTarget = FocusTarget.None;
        if (!CanEdit)
        {
            return;
        }

        switch (target)
        {
            case FocusTarget.Summary when _menu!.Dishes.Count > 0:
                await _summary.FocusAsync(preventScroll: true);
                break;
            case FocusTarget.Summary or FocusTarget.AddButton:
                await _addButton.FocusAsync();
                break;
        }
    }

    /// <summary>
    /// Only the latest load is shown, so a slow answer can't bring back another day or an older switch.
    /// </summary>
    private async Task LoadAsync()
    {
        var version = ++_loadVersion;
        var date = _date!.Value;
        try
        {
            var menus = await DailyMenus.ListAsync();
            var menu = await DailyMenus.FindAsync(date);
            var offer = menu is null || date < Today ? null : await MenuOffer.FindAsync(date);
            if (version == _loadVersion)
            {
                (_menus, _menu, _offer) = (menus, menu, offer);
                (_isLoading, _loadFailed) = (false, false);
            }
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Unable to load the daily menu.");
            if (version == _loadVersion)
            {
                (_isLoading, _loadFailed) = (false, true);
            }
        }
    }

    private async Task CreateAsync(DateOnly? copyFrom)
    {
        var date = _date!.Value;
        if (await TryAsync(() => DailyMenus.CreateAsync(date, copyFrom)) && date == _date)
        {
            if (_menu?.Dishes.Count == 0)
            {
                await OpenPickerAsync();
            }
            else
            {
                _focusTarget = FocusTarget.Summary;
            }
        }
    }

    private async Task ToggleAsync(Guid dishId)
    {
        var date = _date!.Value;
        if (_menu?.Dishes.FirstOrDefault(dish => dish.Id == dishId) is not { } dish)
        {
            return;
        }

        // Shown before it is saved, so the switch answers at once and a second tap starts from the new state.
        var changed = dish with { IsAvailable = !dish.IsAvailable };
        _menu = _menu with { Dishes = [.. _menu.Dishes.Select(onMenu => onMenu == dish ? changed : onMenu)] };
        await TryAsync(() => DailyMenus.SetDishAvailableAsync(date, dishId, changed.IsAvailable));
    }

    private async Task RemoveAsync(DailyMenuDishView dish)
    {
        var date = _date!.Value;
        ShowNotice(null);
        if (await TryAsync(() => DailyMenus.RemoveDishAsync(date, dish.Id)) && date == _date)
        {
            ShowNotice($"{dish.Name} salió del menú", dish);
            _focusTarget = FocusTarget.Summary;
        }
    }

    private async Task UndoRemoveAsync()
    {
        if (_removedDish is not { } dish)
        {
            return;
        }

        var date = _date!.Value;
        ShowNotice(null);
        var restored = await TryAsync(async () =>
        {
            var added = await DailyMenus.AddDishesAsync(date, [dish.Id]);
            return added.IsFailed || dish.IsAvailable
                ? added
                : await DailyMenus.SetDishAvailableAsync(date, dish.Id, false);
        });
        if (date == _date)
        {
            ShowNotice(restored ? $"{dish.Name} volvió al menú" : $"{dish.Name} sigue fuera del menú",
                restored ? null : dish);
            _focusTarget = FocusTarget.Summary;
        }
    }

    private async Task OpenPickerAsync()
    {
        ShowNotice(null);
        try
        {
            _catalog = await Catalog.ListAsync();
            _error = null;
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Unable to load the dishes to add.");
            _error = "No se pudieron cargar los platos. Inténtalo de nuevo.";
        }
    }

    private async Task AddAsync(IReadOnlyList<DishView> dishes)
    {
        var date = _date!.Value;
        if (await TryAsync(() => DailyMenus.AddDishesAsync(date, [.. dishes.Select(dish => dish.Id)])) && date == _date)
        {
            ClosePicker();
            ShowNotice(dishes.Count == 1 ? $"Se agregó {dishes[0].Name}" : $"Se agregaron {dishes.Count} platos");
        }
    }

    private void ClosePicker()
    {
        _catalog = null;
        _focusTarget = FocusTarget.AddButton;
    }

    /// <summary>
    /// Saves a change and shows the stored menu again, whether or not the change was accepted.
    /// </summary>
    private async Task<bool> TryAsync(Func<Task<Result>> operation)
    {
        _error = null;
        _pendingChanges++;
        // Discards loads that started before this change.
        _loadVersion++;
        string? error = null;
        await _changes.WaitAsync();
        try
        {
            var result = await operation();
            error = result.IsFailed ? result.Errors[0].Message : null;
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Unable to change the daily menu.");
            error = "No se pudo guardar el cambio. Inténtalo de nuevo.";
        }
        finally
        {
            _changes.Release();
            _pendingChanges--;
        }

        _error = error ?? _error;
        // The last change reloads. Doing it sooner would put back switches that are still waiting to be saved.
        if (_pendingChanges == 0)
        {
            await LoadAsync();
        }

        return error is null;
    }

    public void Dispose() => _changes.Dispose();

    private void ShowNotice(string? message, DailyMenuDishView? removedDish = null)
    {
        _notice = message;
        _removedDish = removedDish;
    }

    private string DescribeDate(DateOnly date) => MenuDates.Relative(date, Today) switch
    {
        null or "hoy" => MenuDates.Long(date),
        var relative => $"{MenuDates.Long(date)}, {relative}"
    };
}
