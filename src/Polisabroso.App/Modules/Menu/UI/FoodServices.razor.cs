using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Polisabroso.Modules.Menu.Api;

namespace Polisabroso.Modules.Menu.UI;

[Authorize]
public partial class FoodServices : ComponentBase
{
    private IReadOnlyList<FoodServiceView>? _services;
    private string _search = string.Empty;
    private bool _loadFailed;
    private bool _showInactive;

    [Inject] private IFoodServiceCatalog Catalog { get; set; } = default!;
    [Inject] private ILogger<FoodServices> Logger { get; set; } = default!;

    private IEnumerable<FoodServiceView> VisibleServices => _services?.Where(service =>
        (_showInactive || service.IsActive) && CatalogSearch.Matches(service.Name, _search)) ?? [];

    protected override async Task OnInitializedAsync()
    {
        try
        {
            _services = await Catalog.ListAsync();
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Unable to load the food services.");
            _loadFailed = true;
        }
    }

    /// <summary>
    /// A required component without active dishes makes the service impossible to sell on any day.
    /// </summary>
    private static IEnumerable<string> ComponentsWithoutDishes(FoodServiceView service) =>
        service.Components.Where(component => component.MinSelections > 0 && component.Dishes.All(dish => !dish.IsActive))
            .Select(component => component.Name);
}
