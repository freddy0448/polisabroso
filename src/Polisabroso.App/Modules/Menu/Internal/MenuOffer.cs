using Microsoft.EntityFrameworkCore;
using Polisabroso.Modules.Menu.Api;
using Polisabroso.Modules.Menu.Domain;
using Polisabroso.Persistence;

namespace Polisabroso.Modules.Menu.Internal;

internal sealed class MenuOffer(IDbContextFactory<AppDbContext> contextFactory) : IMenuOffer
{
    public async Task<MenuOfferView?> FindAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var menu = await context.Set<DailyMenu>().AsNoTracking()
            .Include(menu => menu.Dishes).ThenInclude(entry => entry.Dish)
            .SingleOrDefaultAsync(menu => menu.Date == date, cancellationToken);
        if (menu is null)
        {
            return null;
        }

        var foodServices = await context.Set<FoodService>().AsNoTracking()
            .Where(service => service.IsActive)
            .Include(service => service.Components).ThenInclude(component => component.Dishes)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
        return MenuOfferRules.Build(menu, foodServices);
    }
}
