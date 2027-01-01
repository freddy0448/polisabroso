using Polisabroso.Modules.Menu.Api;
using Polisabroso.Modules.Menu.Domain;
using Polisabroso.Shared.UI;

namespace Polisabroso.Modules.Menu.UI;

internal sealed class DishInput
{
    internal string? Name { get; set; }
    internal SaleUnit? Unit { get; set; }
    internal string? Price { get; set; }

    internal static DishInput From(DishView? dish) => new()
    {
        Name = dish?.Name,
        Unit = dish?.Unit,
        Price = Money.ToInput(dish?.UnitPrice)
    };

    internal (SaveDishRequest Request, FieldErrors Errors) ToRequest()
    {
        var errors = new FieldErrors();
        decimal? price = null;
        if (Unit is not null && !string.IsNullOrWhiteSpace(Price))
        {
            if (Money.TryParse(Price, out var parsed))
            {
                price = parsed;
            }
            else
            {
                errors.Add(nameof(SaveDishRequest.UnitPrice), "Escribe el precio con punto, como 150.50");
            }
        }

        var request = new SaveDishRequest(Name ?? string.Empty, Unit, price);
        errors.Add(MenuRules.Validate(request));
        return (request, errors);
    }
}
