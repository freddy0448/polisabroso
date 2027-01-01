using FluentResults;
using Microsoft.EntityFrameworkCore;
using Polisabroso.Modules.Menu.Api;
using Polisabroso.Modules.Menu.Domain;
using Polisabroso.Persistence;

namespace Polisabroso.Modules.Menu.Internal;

internal sealed class FoodServiceCatalog(IDbContextFactory<AppDbContext> contextFactory) : IFoodServiceCatalog
{
    private const string DuplicateName = "Ya existe un servicio con este nombre.";
    private const string NotFound = "No se encontró el servicio.";

    public async Task<IReadOnlyList<FoodServiceView>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var services = await WithComponents(context).AsNoTracking()
            .OrderBy(service => service.Name).ToListAsync(cancellationToken);
        return [.. services.Select(ToView)];
    }

    public async Task<FoodServiceView?> FindAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var service = await WithComponents(context).AsNoTracking()
            .SingleOrDefaultAsync(service => service.Id == id, cancellationToken);
        return service is null ? null : ToView(service);
    }

    public async Task<Result<Guid>> CreateAsync(SaveFoodServiceRequest request,
        CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var service = new FoodService();
        context.Add(service);
        var saved = await ApplyAndSaveAsync(context, service, request, cancellationToken);
        return saved.ToResult(service.Id);
    }

    public async Task<Result> UpdateAsync(Guid id, SaveFoodServiceRequest request,
        CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var service = await WithComponents(context)
            .SingleOrDefaultAsync(service => service.Id == id, cancellationToken);
        return service is null
            ? Result.Fail(NotFound)
            : await ApplyAndSaveAsync(context, service, request, cancellationToken);
    }

    public async Task<Result> SetActiveAsync(Guid id, bool isActive, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var updated = await context.Set<FoodService>().Where(service => service.Id == id)
            .ExecuteUpdateAsync(set => set.SetProperty(service => service.IsActive, isActive), cancellationToken);
        return Result.OkIf(updated == 1, NotFound);
    }

    private static async Task<Result> ApplyAndSaveAsync(AppDbContext context, FoodService service,
        SaveFoodServiceRequest request, CancellationToken cancellationToken)
    {
        var validation = MenuRules.Validate(request);
        if (validation.IsFailed)
        {
            return validation;
        }

        var dishes = await ValidateStoredReferencesAsync(context, service, request, cancellationToken);
        if (dishes.IsFailed)
        {
            return dishes;
        }

        Apply(request, service);
        return await context.SaveMenuChangesAsync(DuplicateName, cancellationToken);
    }

    /// <summary>
    /// A dish that was deactivated after being assigned may stay in its component, but cannot be newly assigned.
    /// </summary>
    private static async Task<Result> ValidateStoredReferencesAsync(AppDbContext context, FoodService service,
        SaveFoodServiceRequest request, CancellationToken cancellationToken)
    {
        var requestedIds = request.Components.SelectMany(component => component.DishIds).Distinct().ToList();
        var activeIds = await context.Set<Dish>()
            .Where(dish => requestedIds.Contains(dish.Id) && dish.IsActive)
            .Select(dish => dish.Id).ToHashSetAsync(cancellationToken);

        var errors = new List<IError>();
        for (var index = 0; index < request.Components.Count; index++)
        {
            var requested = request.Components[index];
            var current = service.Components.SingleOrDefault(component => component.Id == requested.Id);
            if (requested.Id is not null && current is null)
            {
                errors.Add(MenuRules.FieldError("El componente ya no pertenece a este servicio.",
                    MenuRules.ComponentField(index, nameof(requested.Name))));
            }

            if (requested.DishIds.Any(dishId => !activeIds.Contains(dishId) &&
                                                current?.Dishes.Any(eligible => eligible.DishId == dishId) != true))
            {
                errors.Add(MenuRules.FieldError("Uno de los platos elegidos ya no está activo.",
                    MenuRules.ComponentField(index, nameof(requested.DishIds))));
            }
        }

        return errors.Count == 0 ? Result.Ok() : Result.Fail(errors);
    }

    private static void Apply(SaveFoodServiceRequest request, FoodService service)
    {
        service.Name = request.Name.Trim();
        service.Price = request.Price;

        var keptIds = request.Components.Select(component => component.Id).ToHashSet();
        service.Components.RemoveAll(component => !keptIds.Contains(component.Id));

        for (var index = 0; index < request.Components.Count; index++)
        {
            var requested = request.Components[index];
            var component = service.Components.SingleOrDefault(component => component.Id == requested.Id);
            if (component is null)
            {
                component = new FoodServiceComponent();
                service.Components.Add(component);
            }

            component.Name = requested.Name.Trim();
            component.DisplayOrder = index;
            component.MinSelections = requested.MinSelections;
            component.MaxSelections = requested.MaxSelections;

            component.Dishes.RemoveAll(eligible => !requested.DishIds.Contains(eligible.DishId));
            component.Dishes.AddRange(requested.DishIds.Distinct()
                .Where(dishId => component.Dishes.All(eligible => eligible.DishId != dishId))
                .Select(dishId => new ComponentDish { DishId = dishId })
                .ToList());
        }
    }

    private static IQueryable<FoodService> WithComponents(AppDbContext context) =>
        context.Set<FoodService>()
            .Include(service => service.Components)
            .ThenInclude(component => component.Dishes)
            .ThenInclude(eligible => eligible.Dish)
            .AsSplitQuery();

    private static FoodServiceView ToView(FoodService service) =>
        new(service.Id, service.Name, service.Price, service.IsActive,
        [
            .. service.Components.OrderBy(component => component.DisplayOrder).Select(component =>
                new FoodServiceComponentView(component.Id, component.Name, component.MinSelections,
                    component.MaxSelections,
                    [
                        .. component.Dishes.Select(eligible => eligible.Dish)
                            .OrderBy(dish => dish.Name, StringComparer.CurrentCultureIgnoreCase)
                            .Select(dish => new EligibleDishView(dish.Id, dish.Name, dish.IsActive))
                    ]))
        ]);
}
