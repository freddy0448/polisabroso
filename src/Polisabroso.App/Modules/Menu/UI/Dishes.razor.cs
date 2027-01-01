using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Polisabroso.Modules.Menu.Api;

namespace Polisabroso.Modules.Menu.UI;

[Authorize]
public partial class Dishes : ComponentBase
{
    private readonly Dictionary<Guid, ElementReference> _editButtons = [];
    private IReadOnlyList<DishView>? _dishes;
    private DishView? _editedDish;
    private DishView? _toggledDish;
    private object _formKey = new();
    private ElementReference _newButton;
    private string _search = string.Empty;
    private string? _notice;
    private bool _isFormOpen;
    private bool _loadFailed;
    private bool _restoreFocus;
    private bool _showInactive;

    [Inject] private IDishCatalog Catalog { get; set; } = default!;
    [Inject] private ILogger<Dishes> Logger { get; set; } = default!;

    private IEnumerable<DishView> VisibleDishes => _dishes?.Where(dish =>
        (_showInactive || dish.IsActive) && CatalogSearch.Matches(dish.Name, _search)) ?? [];

    private EventCallback UndoCallback =>
        _toggledDish is null ? default : EventCallback.Factory.Create(this, UndoToggleAsync);

    protected override Task OnInitializedAsync() => LoadAsync();

    /// <summary>
    /// After the form closes, returns to the row that was being edited so a keyboard user keeps their place.
    /// Runs after rendering because saving can add that row to the list or take it out.
    /// </summary>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!_restoreFocus)
        {
            return;
        }

        _restoreFocus = false;
        var isListed = !_loadFailed && VisibleDishes.Any(dish => dish.Id == _editedDish?.Id);
        await (isListed ? _editButtons[_editedDish!.Id] : _newButton).FocusAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            _dishes = await Catalog.ListAsync();
            _loadFailed = false;
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Unable to load the dishes.");
            _loadFailed = true;
        }
    }

    private void OpenForm(DishView? dish)
    {
        _editedDish = dish;
        _formKey = new object();
        _isFormOpen = true;
        ShowNotice(null);
    }

    private async Task HandleSavedAsync(string message)
    {
        ShowNotice(message);
        await LoadAsync();
        CloseForm();
    }

    private async Task HandleActiveChangedAsync(DishView dish)
    {
        ShowNotice($"{dish.Name} quedó {(dish.IsActive ? "activo" : "inactivo")}", dish);
        await LoadAsync();
        CloseForm();
    }

    private async Task UndoToggleAsync()
    {
        if (_toggledDish is not { } dish)
        {
            return;
        }

        try
        {
            var result = await Catalog.SetActiveAsync(dish.Id, !dish.IsActive);
            ShowNotice(result.IsSuccess
                ? $"{dish.Name} volvió a estar {(dish.IsActive ? "inactivo" : "activo")}"
                : result.Errors[0].Message);
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Unable to undo the dish change.");
            ShowNotice("No se pudo deshacer. Inténtalo de nuevo.", dish);
        }

        await LoadAsync();
    }

    private void ShowNotice(string? message, DishView? toggledDish = null)
    {
        _notice = message;
        _toggledDish = toggledDish;
    }

    private void CloseForm()
    {
        _isFormOpen = false;
        _restoreFocus = true;
    }

    private static string UnitLabel(SaleUnit? unit) => unit switch
    {
        SaleUnit.Pound => "Por libra",
        SaleUnit.Ration => "Por ración",
        _ => "Solo en servicios"
    };
}
