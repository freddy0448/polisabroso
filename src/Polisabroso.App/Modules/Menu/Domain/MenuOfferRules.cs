using Polisabroso.Modules.Menu.Api;

namespace Polisabroso.Modules.Menu.Domain;

internal static class MenuOfferRules
{
    /// <summary>
    /// Eligibility comes from the food service and availability from the daily menu; a dish needs both to be offered.
    /// </summary>
    internal static MenuOfferView Build(DailyMenu menu, IEnumerable<FoodService> foodServices)
    {
        var available = menu.Dishes.Where(entry => entry.IsAvailable && entry.Dish.IsActive)
            .Select(entry => entry.Dish)
            .OrderBy(dish => dish.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        return new MenuOfferView(menu.Date,
            [
                .. foodServices.Where(service => service.IsActive)
                    .OrderBy(service => service.Name, StringComparer.CurrentCultureIgnoreCase)
                    .Select(service => new OfferedFoodServiceView(service.Id, service.Name, service.Price,
                        [
                            .. service.Components.OrderBy(component => component.DisplayOrder)
                                .Select(component => Narrow(component, available))
                        ]))
            ],
            [
                .. available.Where(dish => dish is { Unit: not null, UnitPrice: not null })
                    .Select(dish => new OfferedLooseDishView(dish.Id, dish.Name, dish.Unit!.Value,
                        dish.UnitPrice!.Value))
            ]);
    }

    private static OfferedComponentView Narrow(FoodServiceComponent component, IEnumerable<Dish> available)
    {
        var eligibleIds = component.Dishes.Select(eligible => eligible.DishId).ToHashSet();
        return new OfferedComponentView(component.Id, component.Name, component.MinSelections, component.MaxSelections,
            [
                .. available.Where(dish => eligibleIds.Contains(dish.Id))
                    .Select(dish => new OfferedDishView(dish.Id, dish.Name))
            ]);
    }
}
