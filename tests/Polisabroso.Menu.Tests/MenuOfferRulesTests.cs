using Polisabroso.Modules.Menu.Api;
using Polisabroso.Modules.Menu.Domain;

namespace Polisabroso.Menu.Tests;

public class MenuOfferRulesTests
{
    private readonly Dish _chicken = new() { Name = "Pollo guisado", Unit = SaleUnit.Pound, UnitPrice = 210 };
    private readonly Dish _pork = new() { Name = "Cerdo asado" };
    private readonly Dish _salad = new() { Name = "Ensalada verde", Unit = SaleUnit.Ration, UnitPrice = 50 };

    [Fact]
    public void Component_OffersOnlyEligibleDishesThatAreAvailable()
    {
        var offer = Offer([Component("Carne", 1, 1, _pork, _chicken)], On(_chicken), Off(_pork), On(_salad));

        Assert.Equal(new OfferedDishView(_chicken.Id, "Pollo guisado"), Assert.Single(offer.Components[0].Dishes));
        Assert.True(offer.CanBeSold);
    }

    [Fact]
    public void RequiredComponent_WithoutAvailableDishes_BlocksTheService()
    {
        var offer = Offer([Component("Carne", 1, 1, _chicken), Component("Ensalada", 1, 1, _salad)],
            On(_chicken), Off(_salad));

        Assert.False(offer.CanBeSold);
        Assert.Equal([false, true], offer.Components.Select(component => component.IsMissingDishes));
    }

    [Fact]
    public void OptionalComponent_WithoutAvailableDishes_DoesNotBlockTheService()
    {
        var offer = Offer([Component("Carne", 1, 1, _chicken), Component("Ensalada", 0, 2, _salad)], On(_chicken));

        Assert.True(offer.CanBeSold);
        Assert.Empty(offer.Components[1].Dishes);
    }

    [Fact]
    public void RequiredComponent_OneAvailableDish_ReachesAnyMinimum()
    {
        Assert.True(Offer([Component("Carnes", 3, 3, _chicken, _pork)], On(_chicken)).CanBeSold);
    }

    [Fact]
    public void InactiveDish_IsNotOfferedEvenWhenSwitchedOn()
    {
        _chicken.IsActive = false;
        var menu = Menu(On(_chicken));

        var offer = MenuOfferRules.Build(menu, [Service(Component("Carne", 1, 1, _chicken))]);

        Assert.False(Assert.Single(offer.FoodServices).CanBeSold);
        Assert.Empty(offer.LooseDishes);
    }

    [Fact]
    public void InactiveService_IsNotOffered()
    {
        var service = Service(Component("Carne", 1, 1, _chicken));
        service.IsActive = false;

        Assert.Empty(MenuOfferRules.Build(Menu(On(_chicken)), [service]).FoodServices);
    }

    [Fact]
    public void LooseDishes_NeedUnitPriceAndAvailability()
    {
        var offer = MenuOfferRules.Build(Menu(On(_chicken), On(_pork), Off(_salad)), []);

        Assert.Equal(new OfferedLooseDishView(_chicken.Id, "Pollo guisado", SaleUnit.Pound, 210),
            Assert.Single(offer.LooseDishes));
    }

    private static OfferedFoodServiceView Offer(FoodServiceComponent[] components, params DailyMenuDish[] dishes) =>
        Assert.Single(MenuOfferRules.Build(Menu(dishes), [Service(components)]).FoodServices);

    private static DailyMenu Menu(params DailyMenuDish[] dishes)
    {
        var menu = new DailyMenu { Date = new DateOnly(2027, 1, 2) };
        menu.Dishes.AddRange(dishes);
        return menu;
    }

    private static FoodService Service(params FoodServiceComponent[] components)
    {
        var service = new FoodService { Name = "Comida del día", Price = 250 };
        service.Components.AddRange(components);
        return service;
    }

    private static FoodServiceComponent Component(string name, int min, int max, params Dish[] eligible)
    {
        var component = new FoodServiceComponent { Name = name, MinSelections = min, MaxSelections = max };
        component.Dishes.AddRange(eligible.Select(dish => new ComponentDish { DishId = dish.Id, Dish = dish }));
        return component;
    }

    private static DailyMenuDish On(Dish dish) => new() { DishId = dish.Id, Dish = dish };

    private static DailyMenuDish Off(Dish dish) => new() { DishId = dish.Id, Dish = dish, IsAvailable = false };
}
