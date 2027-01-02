namespace Polisabroso.Modules.Menu.Api;

/// <summary>
/// What can be sold on a date: the configured dishes and food services narrowed down to that day's available dishes.
/// </summary>
public interface IMenuOffer
{
    /// <summary>
    /// Returns null when the date has no daily menu.
    /// </summary>
    Task<MenuOfferView?> FindAsync(DateOnly date, CancellationToken cancellationToken = default);
}

/// <summary>
/// Includes active food services that can't be sold, so a screen can explain what they are missing.
/// </summary>
public sealed record MenuOfferView(
    DateOnly Date,
    IReadOnlyList<OfferedFoodServiceView> FoodServices,
    IReadOnlyList<OfferedLooseDishView> LooseDishes);

public sealed record OfferedFoodServiceView(
    Guid Id,
    string Name,
    decimal Price,
    IReadOnlyList<OfferedComponentView> Components)
{
    public bool CanBeSold => Components.All(component => !component.IsMissingDishes);
}

/// <summary>
/// <paramref name="Dishes"/> holds only the dishes that are both eligible for the component and available that day.
/// </summary>
public sealed record OfferedComponentView(
    Guid Id,
    string Name,
    int MinSelections,
    int MaxSelections,
    IReadOnlyList<OfferedDishView> Dishes)
{
    /// <summary>
    /// A dish can be chosen more than once, so a single available dish reaches any minimum.
    /// </summary>
    public bool IsMissingDishes => MinSelections > 0 && Dishes.Count == 0;
}

public sealed record OfferedDishView(Guid Id, string Name);

public sealed record OfferedLooseDishView(Guid Id, string Name, SaleUnit Unit, decimal UnitPrice);
