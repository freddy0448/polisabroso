using FluentResults;

namespace Polisabroso.Modules.Menu.Api;

/// <summary>
/// The dishes prepared for each calendar date. Menus of past dates can be read but not changed.
/// </summary>
public interface IDailyMenus
{
    /// <summary>
    /// Returns every daily menu, newest date first.
    /// </summary>
    Task<IReadOnlyList<DailyMenuSummary>> ListAsync(CancellationToken cancellationToken = default);

    Task<DailyMenuView?> FindAsync(DateOnly date, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates an empty menu, or a copy of an earlier one. Copied dishes start available, and dishes deactivated since
    /// then are left out.
    /// </summary>
    Task<Result> CreateAsync(DateOnly date, DateOnly? copyFrom = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Added dishes start available. Dishes already on the menu are left as they are.
    /// </summary>
    Task<Result> AddDishesAsync(DateOnly date, IReadOnlyCollection<Guid> dishIds,
        CancellationToken cancellationToken = default);

    Task<Result> RemoveDishAsync(DateOnly date, Guid dishId, CancellationToken cancellationToken = default);

    Task<Result> SetDishAvailableAsync(DateOnly date, Guid dishId, bool isAvailable,
        CancellationToken cancellationToken = default);
}

public sealed record DailyMenuSummary(DateOnly Date, int DishCount);

/// <summary>
/// Dishes are ordered by name.
/// </summary>
public sealed record DailyMenuView(DateOnly Date, IReadOnlyList<DailyMenuDishView> Dishes);

/// <summary>
/// A dish that is no longer active can't be sold, even when <paramref name="IsAvailable"/> is still true.
/// </summary>
public sealed record DailyMenuDishView(
    Guid Id,
    string Name,
    SaleUnit? Unit,
    decimal? UnitPrice,
    bool IsActive,
    bool IsAvailable);
