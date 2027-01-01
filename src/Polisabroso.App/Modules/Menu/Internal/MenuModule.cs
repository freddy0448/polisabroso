using Polisabroso.Modules.Menu.Api;

namespace Polisabroso.Modules.Menu.Internal;

internal static class MenuModule
{
    internal static IServiceCollection AddMenuModule(this IServiceCollection services)
    {
        services.AddScoped<IDishCatalog, DishCatalog>();
        services.AddScoped<IFoodServiceCatalog, FoodServiceCatalog>();
        return services;
    }
}
