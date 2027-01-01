using FluentResults;
using Microsoft.EntityFrameworkCore;
using Polisabroso.Modules.Menu.Api;
using Polisabroso.Modules.Menu.Domain;
using Polisabroso.Persistence;

namespace Polisabroso.Modules.Menu.Internal;

internal sealed class DishCatalog(IDbContextFactory<AppDbContext> contextFactory) : IDishCatalog
{
    private const string DuplicateName = "Ya existe un plato con este nombre.";
    private const string NotFound = "No se encontró el plato.";

    public async Task<IReadOnlyList<DishView>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Set<Dish>()
            .OrderBy(dish => dish.Name)
            .Select(dish => new DishView(dish.Id, dish.Name, dish.Unit, dish.UnitPrice, dish.IsActive))
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<Guid>> CreateAsync(SaveDishRequest request, CancellationToken cancellationToken = default)
    {
        var validation = MenuRules.Validate(request);
        if (validation.IsFailed)
        {
            return validation;
        }

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var dish = new Dish();
        Apply(request, dish);
        context.Add(dish);
        var saved = await context.SaveMenuChangesAsync(DuplicateName, cancellationToken);
        return saved.ToResult(dish.Id);
    }

    public async Task<Result> UpdateAsync(Guid id, SaveDishRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = MenuRules.Validate(request);
        if (validation.IsFailed)
        {
            return validation;
        }

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var dish = await context.Set<Dish>().SingleOrDefaultAsync(dish => dish.Id == id, cancellationToken);
        if (dish is null)
        {
            return Result.Fail(NotFound);
        }

        Apply(request, dish);
        return await context.SaveMenuChangesAsync(DuplicateName, cancellationToken);
    }

    public async Task<Result> SetActiveAsync(Guid id, bool isActive, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var updated = await context.Set<Dish>().Where(dish => dish.Id == id)
            .ExecuteUpdateAsync(set => set.SetProperty(dish => dish.IsActive, isActive), cancellationToken);
        return Result.OkIf(updated == 1, NotFound);
    }

    private static void Apply(SaveDishRequest request, Dish dish)
    {
        dish.Name = request.Name.Trim();
        dish.Unit = request.Unit;
        dish.UnitPrice = request.UnitPrice;
    }
}
