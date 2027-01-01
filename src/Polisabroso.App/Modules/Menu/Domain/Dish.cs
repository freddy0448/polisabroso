using Polisabroso.Modules.Menu.Api;

namespace Polisabroso.Modules.Menu.Domain;

internal sealed class Dish
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public string Name { get; set; } = string.Empty;
    public SaleUnit? Unit { get; set; }
    public decimal? UnitPrice { get; set; }
    public bool IsActive { get; set; } = true;
}
