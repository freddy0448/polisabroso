using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Polisabroso.Modules.Menu.Api;

namespace Polisabroso.Modules.Menu.UI;

[Authorize]
public partial class Dishes : ComponentBase
{
    private IReadOnlyList<DishView>? _dishes;
    private DishView? _editedDish;
    private object _formKey = new();
    private ElementReference _newButton;
    private string _search = string.Empty;
    private string _status = string.Empty;
    private bool _isFormOpen;
    private bool _loadFailed;
    private bool _showInactive;

    [Inject] private IDishCatalog Catalog { get; set; } = default!;
    [Inject] private ILogger<Dishes> Logger { get; set; } = default!;

    private IEnumerable<DishView> VisibleDishes => _dishes?.Where(dish =>
        (_showInactive || dish.IsActive) && CatalogSearch.Matches(dish.Name, _search)) ?? [];

    protected override Task OnInitializedAsync() => LoadAsync();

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
    }

    private async Task HandleSavedAsync(string message)
    {
        _status = message;
        await LoadAsync();
        await CloseFormAsync();
    }

    private async Task CloseFormAsync()
    {
        _isFormOpen = false;
        await _newButton.FocusAsync();
    }

    private static string UnitLabel(SaleUnit? unit) => unit switch
    {
        SaleUnit.Pound => "Por libra",
        SaleUnit.Ration => "Por ración",
        _ => "Solo en servicios"
    };
}
