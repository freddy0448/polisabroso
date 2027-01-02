using Microsoft.EntityFrameworkCore;
using Polisabroso.Modules.Menu.Api;
using Polisabroso.Modules.Menu.Domain;
using Polisabroso.Modules.Menu.Internal;
using Polisabroso.Shared.Time;

namespace Polisabroso.Menu.Tests;

/// <summary>
/// The tests share one database, so each one works on its own dates.
/// </summary>
public class DailyMenusTests(TestDatabase database) : IClassFixture<TestDatabase>
{
    private static readonly DateOnly Today = new(2027, 1, 2);

    private readonly FixedTimeProvider _time = new(new DateTimeOffset(2027, 1, 2, 9, 0, 0, TimeSpan.FromHours(-4)));
    private readonly DishCatalog _dishes = new(database);

    private DailyMenus Menus => new(database, new BusinessClock(_time));

    [Fact]
    public async Task Create_Empty_IsListedWithoutDishes()
    {
        Assert.True((await Menus.CreateAsync(Today)).IsSuccess);

        Assert.Empty((await Menus.FindAsync(Today))!.Dishes);
        Assert.Contains(new DailyMenuSummary(Today, 0), await Menus.ListAsync());
    }

    [Fact]
    public async Task Create_SameDateTwice_IsRejected()
    {
        var date = Today.AddDays(1);
        var created = await Task.WhenAll(Menus.CreateAsync(date), Menus.CreateAsync(date));

        ResultAssert.FailsOn("date", Assert.Single(created, result => result.IsFailed));
        Assert.Single(await Menus.ListAsync(), menu => menu.Date == date);
    }

    [Fact]
    public async Task Create_PastDate_IsRejected()
    {
        ResultAssert.FailsOn("date", await Menus.CreateAsync(Today.AddDays(-1)));
    }

    [Fact]
    public async Task Create_Copy_StartsAvailableAndLeavesOutInactiveDishes()
    {
        var (source, target) = (Today.AddDays(10), Today.AddDays(12));
        var soldOut = await CreateDishAsync("Pollo horneado");
        var inactive = await CreateDishAsync("Mondongo");
        await Menus.CreateAsync(source);
        await Menus.AddDishesAsync(source, [soldOut, inactive]);
        await Menus.SetDishAvailableAsync(source, soldOut, false);
        await _dishes.SetActiveAsync(inactive, false);

        Assert.True((await Menus.CreateAsync(target, source)).IsSuccess);

        var copied = Assert.Single((await Menus.FindAsync(target))!.Dishes);
        Assert.Equal((soldOut, true), (copied.Id, copied.IsAvailable));
        // The copy is independent: the source keeps its own dishes and switches.
        Assert.False((await Menus.FindAsync(source))!.Dishes.Single(dish => dish.Id == soldOut).IsAvailable);
    }

    [Fact]
    public async Task Create_CopyFromMissingOrLaterMenu_IsRejectedWithoutSaving()
    {
        var date = Today.AddDays(20);
        await Menus.CreateAsync(date.AddDays(1));

        ResultAssert.FailsOn("copyFrom", await Menus.CreateAsync(date, date.AddDays(1)));
        ResultAssert.FailsOn("copyFrom", await Menus.CreateAsync(date, date.AddDays(-1)));
        Assert.Null(await Menus.FindAsync(date));
    }

    [Fact]
    public async Task AddDishes_AlreadyOnMenu_KeepsItsSwitch()
    {
        var date = Today.AddDays(30);
        var first = await CreateDishAsync("Yuca hervida");
        var second = await CreateDishAsync("Aguacate");
        await Menus.CreateAsync(date);
        await Menus.AddDishesAsync(date, [first]);
        await Menus.SetDishAvailableAsync(date, first, false);

        Assert.True((await Menus.AddDishesAsync(date, [first, second, second])).IsSuccess);

        Assert.Equal([("Aguacate", true), ("Yuca hervida", false)],
            (await Menus.FindAsync(date))!.Dishes.Select(dish => (dish.Name, dish.IsAvailable)));
    }

    [Fact]
    public async Task AddDishes_InactiveUnknownOrWithoutMenu_IsRejectedWithoutSaving()
    {
        var date = Today.AddDays(40);
        var active = await CreateDishAsync("Espaguetis");
        var inactive = await CreateDishAsync("Pescado frito");
        await _dishes.SetActiveAsync(inactive, false);
        Assert.True((await Menus.AddDishesAsync(date, [active])).IsFailed);
        await Menus.CreateAsync(date);

        ResultAssert.FailsOn("dishIds", await Menus.AddDishesAsync(date, [active, inactive]));
        ResultAssert.FailsOn("dishIds", await Menus.AddDishesAsync(date, [active, Guid.NewGuid()]));

        Assert.Empty((await Menus.FindAsync(date))!.Dishes);
    }

    [Fact]
    public async Task RemoveDish_TakesItOffThatMenuOnly()
    {
        var (first, second) = (Today.AddDays(50), Today.AddDays(51));
        var dish = await CreateDishAsync("Batata frita");
        await Menus.CreateAsync(first);
        await Menus.AddDishesAsync(first, [dish]);
        await Menus.CreateAsync(second, first);

        Assert.True((await Menus.RemoveDishAsync(second, dish)).IsSuccess);

        Assert.Empty((await Menus.FindAsync(second))!.Dishes);
        Assert.Single((await Menus.FindAsync(first))!.Dishes);
        Assert.True((await Menus.RemoveDishAsync(second, dish)).IsFailed);
        Assert.True((await Menus.SetDishAvailableAsync(second, dish, true)).IsFailed);
    }

    [Fact]
    public async Task Menu_AfterMidnight_CanOnlyBeRead()
    {
        var date = Today.AddDays(60);
        var dish = await CreateDishAsync("Chenchén");
        var other = await CreateDishAsync("Guineítos");
        await Menus.CreateAsync(date);
        await Menus.AddDishesAsync(date, [dish]);

        _time.Now = new DateTimeOffset(date.AddDays(1), TimeOnly.MinValue, TimeSpan.FromHours(-4));

        Assert.True((await Menus.AddDishesAsync(date, [other])).IsFailed);
        Assert.True((await Menus.RemoveDishAsync(date, dish)).IsFailed);
        Assert.True((await Menus.SetDishAvailableAsync(date, dish, false)).IsFailed);
        Assert.True(Assert.Single((await Menus.FindAsync(date))!.Dishes).IsAvailable);
        Assert.True((await Menus.CreateAsync(date.AddDays(1), date)).IsSuccess);
    }

    [Fact]
    public async Task Offer_ReflectsStoredMenuAndServices()
    {
        var date = Today.AddDays(70);
        var offer = new MenuOffer(database);
        var services = new FoodServiceCatalog(database);
        var meat = (await _dishes.CreateAsync(new SaveDishRequest("Costilla", SaleUnit.Pound, 300))).Value;
        var rice = await CreateDishAsync("Concón");
        var service = (await services.CreateAsync(new SaveFoodServiceRequest("Bandera", 250,
            [new(null, "Carne", 1, 1, [meat]), new(null, "Arroz", 1, 1, [rice])]))).Value;
        Assert.Null(await offer.FindAsync(date));
        await Menus.CreateAsync(date);
        await Menus.AddDishesAsync(date, [meat, rice]);

        var open = (await offer.FindAsync(date))!;
        Assert.True(open.FoodServices.Single(offered => offered.Id == service).CanBeSold);
        Assert.Equal(new OfferedLooseDishView(meat, "Costilla", SaleUnit.Pound, 300), Assert.Single(open.LooseDishes));

        await Menus.SetDishAvailableAsync(date, rice, false);
        var shortOfRice = (await offer.FindAsync(date))!.FoodServices.Single(offered => offered.Id == service);
        Assert.False(shortOfRice.CanBeSold);
        Assert.Equal("Arroz", Assert.Single(shortOfRice.Components, component => component.IsMissingDishes).Name);
    }

    [Fact]
    public async Task Dish_OnAMenu_CannotBeDeletedFromTheDatabase()
    {
        var date = Today.AddDays(80);
        var dish = await CreateDishAsync("Berenjena");
        await Menus.CreateAsync(date);
        await Menus.AddDishesAsync(date, [dish]);

        await using var context = database.CreateDbContext();
        await Assert.ThrowsAnyAsync<Exception>(() =>
            context.Set<Dish>().Where(stored => stored.Id == dish).ExecuteDeleteAsync());
    }

    private async Task<Guid> CreateDishAsync(string name) =>
        (await _dishes.CreateAsync(new SaveDishRequest(name, null, null))).Value;
}
