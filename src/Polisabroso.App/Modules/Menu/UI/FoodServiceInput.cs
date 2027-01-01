using Polisabroso.Modules.Menu.Api;
using Polisabroso.Modules.Menu.Domain;
using Polisabroso.Shared.UI;

namespace Polisabroso.Modules.Menu.UI;

public sealed class FoodServiceInput
{
    public string? Name { get; set; }
    public string? Price { get; set; }
    public List<FoodServiceComponentInput> Components { get; } = [];

    public static FoodServiceInput From(FoodServiceView service)
    {
        var input = new FoodServiceInput { Name = service.Name, Price = Money.ToInput(service.Price) };
        input.Components.AddRange(service.Components.Select(component => new FoodServiceComponentInput
        {
            Id = component.Id,
            Name = component.Name,
            MinSelections = component.MinSelections,
            MaxSelections = component.MaxSelections,
            Dishes = [.. component.Dishes]
        }));
        return input;
    }

    public void Move(FoodServiceComponentInput component, int offset)
    {
        var index = Components.IndexOf(component);
        var target = index + offset;
        if (index < 0 || target < 0 || target >= Components.Count)
        {
            return;
        }

        (Components[index], Components[target]) = (Components[target], Components[index]);
    }

    public (SaveFoodServiceRequest Request, FieldErrors Errors) ToRequest()
    {
        var errors = new FieldErrors();
        if (!Money.TryParse(Price, out var price))
        {
            errors.Add(nameof(SaveFoodServiceRequest.Price), string.IsNullOrWhiteSpace(Price)
                ? "Ingresa el precio del servicio."
                : "Escribe el precio con punto, como 150.50");
        }

        for (var index = 0; index < Components.Count; index++)
        {
            if (Components[index].MinSelections is null)
            {
                errors.Add(MenuRules.ComponentField(index, nameof(SaveFoodServiceComponentRequest.MinSelections)),
                    "Ingresa el mínimo.");
            }

            if (Components[index].MaxSelections is null)
            {
                errors.Add(MenuRules.ComponentField(index, nameof(SaveFoodServiceComponentRequest.MaxSelections)),
                    "Ingresa el máximo.");
            }
        }

        var request = new SaveFoodServiceRequest(Name ?? string.Empty, price,
        [
            .. Components.Select(component => new SaveFoodServiceComponentRequest(component.Id,
                component.Name ?? string.Empty, component.MinSelections ?? 0, component.MaxSelections ?? 0,
                [.. component.Dishes.Select(dish => dish.Id)]))
        ]);
        errors.Add(MenuRules.Validate(request));
        return (request, errors);
    }
}

public sealed class FoodServiceComponentInput
{
    /// <summary>
    /// Identifies the component on the page, including before it is saved.
    /// </summary>
    public string Key { get; } = Guid.NewGuid().ToString("N");

    public Guid? Id { get; init; }
    public string? Name { get; set; }
    public int? MinSelections { get; set; } = 1;
    public int? MaxSelections { get; set; } = 1;
    public List<EligibleDishView> Dishes { get; init; } = [];

    /// <summary>
    /// Tells the cashier how many dishes to choose.
    /// </summary>
    public string SelectionSummary => (MinSelections ?? 0, MaxSelections ?? 0) switch
    {
        (0, var max) => $"opcional, hasta {max}",
        var (min, max) when min == max => $"elige {min}",
        var (min, max) => $"elige de {min} a {max}"
    };
}
