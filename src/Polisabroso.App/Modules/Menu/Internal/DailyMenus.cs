using FluentResults;
using Microsoft.EntityFrameworkCore;
using Polisabroso.Modules.Menu.Api;
using Polisabroso.Modules.Menu.Domain;
using Polisabroso.Persistence;
using Polisabroso.Shared.Time;

namespace Polisabroso.Modules.Menu.Internal;

internal sealed class DailyMenus(IDbContextFactory<AppDbContext> contextFactory, BusinessClock clock) : IDailyMenus
{
    private const string AlreadyExists = "Ya hay un menú para esta fecha.";
    private const string DishAlreadyAdded = "Otra persona acaba de agregar uno de estos platos. Vuelve a abrir el menú.";
    private const string DishNotOnMenu = "El plato ya no está en este menú.";
    private const string NotFound = "No hay un menú para esta fecha.";
    private const string PastDate = "Los menús de días anteriores no se pueden cambiar.";

    public async Task<IReadOnlyList<DailyMenuSummary>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Set<DailyMenu>()
            .OrderByDescending(menu => menu.Date)
            .Select(menu => new DailyMenuSummary(menu.Date, menu.Dishes.Count))
            .ToListAsync(cancellationToken);
    }

    public async Task<DailyMenuView?> FindAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Set<DailyMenu>()
            .Where(menu => menu.Date == date)
            .Select(menu => new DailyMenuView(menu.Date, menu.Dishes
                .OrderBy(entry => entry.Dish.Name)
                .Select(entry => new DailyMenuDishView(entry.DishId, entry.Dish.Name, entry.Dish.Unit,
                    entry.Dish.UnitPrice, entry.Dish.IsActive, entry.IsAvailable))
                .ToList()))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<Result> CreateAsync(DateOnly date, DateOnly? copyFrom = null,
        CancellationToken cancellationToken = default)
    {
        if (date < clock.Today)
        {
            return Result.Fail(MenuRules.FieldError("No se puede crear un menú para un día que ya pasó.", nameof(date)));
        }

        if (copyFrom >= date)
        {
            return Result.Fail(MenuRules.FieldError("Solo se puede copiar un menú anterior.", nameof(copyFrom)));
        }

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var menu = new DailyMenu { Date = date };
        if (copyFrom is not null)
        {
            var source = await context.Set<DailyMenu>().AsNoTracking()
                .Include(source => source.Dishes.Where(entry => entry.Dish.IsActive))
                .SingleOrDefaultAsync(source => source.Date == copyFrom, cancellationToken);
            if (source is null)
            {
                return Result.Fail(MenuRules.FieldError("El menú que quieres copiar no existe.", nameof(copyFrom)));
            }

            menu.Dishes.AddRange(source.Dishes.Select(entry => new DailyMenuDish { DishId = entry.DishId }));
        }

        context.Add(menu);
        return await context.SaveMenuChangesAsync(AlreadyExists, cancellationToken, nameof(date));
    }

    public async Task<Result> AddDishesAsync(DateOnly date, IReadOnlyCollection<Guid> dishIds,
        CancellationToken cancellationToken = default)
    {
        if (date < clock.Today)
        {
            return Result.Fail(PastDate);
        }

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var menu = await context.Set<DailyMenu>().Include(menu => menu.Dishes)
            .SingleOrDefaultAsync(menu => menu.Date == date, cancellationToken);
        if (menu is null)
        {
            return Result.Fail(NotFound);
        }

        var addedIds = dishIds.Except(menu.Dishes.Select(entry => entry.DishId)).ToList();
        var activeCount = await context.Set<Dish>()
            .CountAsync(dish => addedIds.Contains(dish.Id) && dish.IsActive, cancellationToken);
        if (activeCount != addedIds.Count)
        {
            return Result.Fail(MenuRules.FieldError("Uno de los platos elegidos ya no está activo.", nameof(dishIds)));
        }

        menu.Dishes.AddRange(addedIds.Select(dishId => new DailyMenuDish { DishId = dishId }));
        return await context.SaveMenuChangesAsync(DishAlreadyAdded, cancellationToken, nameof(dishIds));
    }

    public async Task<Result> RemoveDishAsync(DateOnly date, Guid dishId, CancellationToken cancellationToken = default)
    {
        if (date < clock.Today)
        {
            return Result.Fail(PastDate);
        }

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var removed = await Entry(context, date, dishId).ExecuteDeleteAsync(cancellationToken);
        return Result.OkIf(removed == 1, DishNotOnMenu);
    }

    public async Task<Result> SetDishAvailableAsync(DateOnly date, Guid dishId, bool isAvailable,
        CancellationToken cancellationToken = default)
    {
        if (date < clock.Today)
        {
            return Result.Fail(PastDate);
        }

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var updated = await Entry(context, date, dishId)
            .ExecuteUpdateAsync(set => set.SetProperty(entry => entry.IsAvailable, isAvailable), cancellationToken);
        return Result.OkIf(updated == 1, DishNotOnMenu);
    }

    private static IQueryable<DailyMenuDish> Entry(AppDbContext context, DateOnly date, Guid dishId) =>
        context.Set<DailyMenuDish>().Where(entry => entry.Date == date && entry.DishId == dishId);
}
