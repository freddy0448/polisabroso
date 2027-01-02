using Microsoft.AspNetCore.Components;
using Polisabroso.Modules.Menu.Api;

namespace Polisabroso.Modules.Menu.UI.Components;

public partial class DailyMenuDishes : ComponentBase
{
    [Parameter, EditorRequired] public IEnumerable<DailyMenuDishView> Dishes { get; set; } = [];

    /// <summary>
    /// Past menus leave out prices: the catalog only knows the current ones.
    /// </summary>
    [Parameter] public bool IsReadOnly { get; set; }

    /// <summary>
    /// Receives the ID of the dish to switch on or off.
    /// </summary>
    [Parameter] public EventCallback<Guid> OnToggle { get; set; }

    [Parameter] public EventCallback<DailyMenuDishView> OnRemove { get; set; }

    private static string StateOf(bool isAvailable) => isAvailable ? "Disponible" : "Agotado";

    private static string UnitOf(DailyMenuDishView dish)
    {
        var unit = MenuText.LooseSale(dish.Unit);
        return dish.UnitPrice is null ? unit : unit.ToLowerInvariant();
    }
}
