using Microsoft.AspNetCore.Components;
using Polisabroso.Modules.Menu.Api;

namespace Polisabroso.Modules.Menu.UI.Components;

/// <summary>
/// Shows which food services today's dishes allow, and what the others are missing.
/// </summary>
public partial class MenuOfferTicket : ComponentBase
{
    [Parameter, EditorRequired] public MenuOfferView Offer { get; set; } = default!;

    private string LooseDishesText => Offer.LooseDishes.Count switch
    {
        0 => "Ningún plato se puede vender suelto",
        1 => "1 plato se puede vender suelto",
        var count => $"{count} platos se pueden vender sueltos"
    };
}
