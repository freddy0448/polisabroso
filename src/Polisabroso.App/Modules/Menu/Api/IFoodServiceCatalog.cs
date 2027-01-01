using FluentResults;

namespace Polisabroso.Modules.Menu.Api;

public interface IFoodServiceCatalog
{
    /// <summary>
    /// Returns every food service, active or not, ordered by name.
    /// </summary>
    Task<IReadOnlyList<FoodServiceView>> ListAsync(CancellationToken cancellationToken = default);

    Task<FoodServiceView?> FindAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<Guid>> CreateAsync(SaveFoodServiceRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Replaces the service configuration. Components sent with their ID keep it; omitted ones are removed.
    /// </summary>
    Task<Result> UpdateAsync(Guid id, SaveFoodServiceRequest request, CancellationToken cancellationToken = default);

    Task<Result> SetActiveAsync(Guid id, bool isActive, CancellationToken cancellationToken = default);
}

public sealed record FoodServiceView(
    Guid Id,
    string Name,
    decimal Price,
    bool IsActive,
    IReadOnlyList<FoodServiceComponentView> Components);

/// <summary>
/// The component is optional when <paramref name="MinSelections"/> is zero.
/// </summary>
public sealed record FoodServiceComponentView(
    Guid Id,
    string Name,
    int MinSelections,
    int MaxSelections,
    IReadOnlyList<EligibleDishView> Dishes);

public sealed record EligibleDishView(Guid Id, string Name, bool IsActive);

/// <summary>
/// Components are displayed in the order they are sent.
/// </summary>
public sealed record SaveFoodServiceRequest(
    string Name,
    decimal Price,
    IReadOnlyList<SaveFoodServiceComponentRequest> Components);

public sealed record SaveFoodServiceComponentRequest(
    Guid? Id,
    string Name,
    int MinSelections,
    int MaxSelections,
    IReadOnlyList<Guid> DishIds);
