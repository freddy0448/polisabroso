namespace Polisabroso.Modules.Menu.Domain;

/// <summary>
/// The date identifies the menu, so a day can never have two.
/// </summary>
internal sealed class DailyMenu
{
    public DateOnly Date { get; init; }
    public List<DailyMenuDish> Dishes { get; } = [];
}

internal sealed class DailyMenuDish
{
    public DateOnly Date { get; init; }
    public Guid DishId { get; init; }
    public Dish Dish { get; init; } = null!;
    public bool IsAvailable { get; set; } = true;
}
