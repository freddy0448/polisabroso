using Microsoft.AspNetCore.Components;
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
        await AssertWiredAsync<DailyMenuEditor>([]);
        await AssertWiredAsync<SearchField>([]);
        await AssertWiredAsync<DishPicker>(new Dictionary<string, object?>
        {
            [nameof(DishPicker.Dishes)] = new[] { new DishView(Guid.NewGuid(), "Moro", null, null, true) }
        });
        await AssertWiredAsync<DailyMenuDishes>(new Dictionary<string, object?>
        {
            [nameof(DailyMenuDishes.Dishes)] =
                new[] { new DailyMenuDishView(Guid.NewGuid(), "Moro", SaleUnit.Ration, 60, true, true) }
        });
        await AssertWiredAsync<DailyMenuStart>(new Dictionary<string, object?>
        {
            [nameof(DailyMenuStart.Date)] = new DateOnly(2027, 1, 3),
            [nameof(DailyMenuStart.Menus)] = new[] { new DailyMenuSummary(new DateOnly(2027, 1, 2), 3) }
        });
    }

    private static async Task AssertWiredAsync<TComponent>(Dictionary<string, object?> parameters)
        where TComponent : IComponent
    {
        var html = await ComponentRenderer.RenderAsync<TComponent>(parameters);

        Assert.NotEmpty(html);
        Assert.DoesNotContain("@on", html);
        Assert.DoesNotContain("@bind", html);
    }
}
