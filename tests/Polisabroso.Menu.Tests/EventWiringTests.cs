using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Polisabroso.Modules.Menu.Api;
using Polisabroso.Modules.Menu.UI;
using Polisabroso.Modules.Menu.UI.Components;
using Polisabroso.Shared.UI.Components;
using Polisabroso.Shared.UI.Layout;

namespace Polisabroso.Menu.Tests;

/// <summary>
/// Without the Components.Web import, Razor prints <c>@onclick</c> as a plain attribute and the control does nothing.
/// The build does not warn about it.
/// </summary>
public class EventWiringTests
{
    [Fact]
    public async Task Components_RenderEventsAsHandlersInsteadOfText()
    {
        await AssertWiredAsync<DishForm>([]);
        await AssertWiredAsync<CatalogToolbar>([]);
        await AssertWiredAsync<PriceField>([]);
        await AssertWiredAsync<PasswordField>([]);
        await AssertWiredAsync<NavMenu>([]);
        await AssertWiredAsync<Notice>(new Dictionary<string, object?>
        {
            [nameof(Notice.Message)] = "Tostones quedó inactivo",
            [nameof(Notice.OnUndo)] = EventCallback.Factory.Create(this, () => { })
        });
        await AssertWiredAsync<FoodServiceComponentFields>(new Dictionary<string, object?>
        {
            [nameof(FoodServiceComponentFields.Component)] = new FoodServiceComponentInput
            {
                Dishes = [new EligibleDishView(Guid.NewGuid(), "Arroz", true)]
            },
            [nameof(FoodServiceComponentFields.Errors)] = new FieldErrors(),
            [nameof(FoodServiceComponentFields.ActiveDishes)] =
                new[] { new EligibleDishView(Guid.NewGuid(), "Moro", true) }
        });
    }

    private static async Task AssertWiredAsync<TComponent>(Dictionary<string, object?> parameters)
        where TComponent : IComponent
    {
        await using var services = new ServiceCollection().AddLogging()
            .AddSingleton(Mock.Of<IDishCatalog>())
            .AddSingleton<NavigationManager, FixedNavigationManager>().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        var html = await renderer.Dispatcher.InvokeAsync(async () =>
            (await renderer.RenderComponentAsync<TComponent>(ParameterView.FromDictionary(parameters))).ToHtmlString());

        Assert.NotEmpty(html);
        Assert.DoesNotContain("@on", html);
        Assert.DoesNotContain("@bind", html);
    }

    private sealed class FixedNavigationManager : NavigationManager
    {
        public FixedNavigationManager() => Initialize("http://localhost/", "http://localhost/");
    }
}
