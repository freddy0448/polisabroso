using Microsoft.AspNetCore.Components;

namespace Polisabroso.Modules.Menu.UI.Components;

/// <summary>
/// Previews a food service the way the cashier will ask for it.
/// </summary>
public partial class FoodServiceTicket : ComponentBase
{
    [Parameter, EditorRequired] public FoodServiceInput Service { get; set; } = default!;
}
