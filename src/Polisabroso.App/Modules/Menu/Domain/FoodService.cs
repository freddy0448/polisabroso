namespace Polisabroso.Modules.Menu.Domain;

internal sealed class FoodService
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
    public List<FoodServiceComponent> Components { get; } = [];
}

internal sealed class FoodServiceComponent
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public Guid FoodServiceId { get; init; }
    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public int MinSelections { get; set; }
    public int MaxSelections { get; set; }
    public List<ComponentDish> Dishes { get; } = [];
}

/// <summary>
/// Makes a dish eligible for a component. Being eligible does not make it available on a given day.
/// </summary>
internal sealed class ComponentDish
{
    public Guid ComponentId { get; init; }
    public Guid DishId { get; init; }
    public Dish Dish { get; init; } = null!;
}
