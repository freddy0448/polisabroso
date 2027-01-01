using FluentResults;

namespace Polisabroso.Modules.Menu.Api;

public interface IDishCatalog
{
    /// <summary>
    /// Returns every dish, active or not, ordered by name.
    /// </summary>
    Task<IReadOnlyList<DishView>> ListAsync(CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateAsync(SaveDishRequest request, CancellationToken cancellationToken = default);

    Task<Result> UpdateAsync(Guid id, SaveDishRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Dishes are deactivated instead of deleted so the services that use them stay intact.
    /// </summary>
    Task<Result> SetActiveAsync(Guid id, bool isActive, CancellationToken cancellationToken = default);
}

/// <summary>
/// A dish without unit and price is only sold inside food services.
/// </summary>
public sealed record DishView(Guid Id, string Name, SaleUnit? Unit, decimal? UnitPrice, bool IsActive);

public sealed record SaveDishRequest(string Name, SaleUnit? Unit, decimal? UnitPrice);
