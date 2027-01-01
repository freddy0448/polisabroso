using Polisabroso.Modules.Menu.Api;
using Polisabroso.Modules.Menu.Domain;

namespace Polisabroso.Menu.Tests;

public class MenuRulesTests
{
    private static readonly Guid DishId = Guid.NewGuid();

    [Theory]
    [InlineData(SaleUnit.Ration)]
    [InlineData(SaleUnit.Pound)]
    public void Dish_WithUnitAndPrice_IsValid(SaleUnit unit)
    {
        Assert.True(MenuRules.Validate(new SaveDishRequest("Arroz blanco", unit, 75.50m)).IsSuccess);
    }

    [Fact]
    public void Dish_WithoutUnitAndPrice_IsValidForServicesOnly()
    {
        Assert.True(MenuRules.Validate(new SaveDishRequest("Ensalada verde", null, null)).IsSuccess);
    }

    [Fact]
    public void Dish_WithOnlyUnitOrOnlyPrice_IsRejected()
    {
        ResultAssert.FailsOn("UnitPrice", MenuRules.Validate(new SaveDishRequest("Arroz", SaleUnit.Ration, null)));
        ResultAssert.FailsOn("Unit", MenuRules.Validate(new SaveDishRequest("Arroz", null, 50)));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("10.005")]
    [InlineData("1000000")]
    public void Price_OutOfRangeOrTooPrecise_IsRejected(string value)
    {
        var price = decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture);

        ResultAssert.FailsOn("UnitPrice", MenuRules.Validate(new SaveDishRequest("Arroz", SaleUnit.Pound, price)));
        ResultAssert.FailsOn("Price", MenuRules.Validate(Service([Component()], price)));
    }

    [Fact]
    public void Name_BlankOrTooLong_IsRejected()
    {
        ResultAssert.FailsOn("Name", MenuRules.Validate(new SaveDishRequest("  ", null, null)));
        ResultAssert.FailsOn("Name", MenuRules.Validate(new SaveDishRequest(new string('a', 101), null, null)));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(0, 2)]
    public void Component_WithValidSelectionRange_IsAccepted(int min, int max)
    {
        Assert.True(MenuRules.Validate(Service([Component(min: min, max: max)])).IsSuccess);
    }

    [Theory]
    [InlineData(-1, 1, "MinSelections")]
    [InlineData(0, 0, "MaxSelections")]
    [InlineData(2, 1, "MaxSelections")]
    public void Component_WithInvalidSelectionRange_IsRejected(int min, int max, string field)
    {
        ResultAssert.FailsOn($"Components[1].{field}",
            MenuRules.Validate(Service([Component(), Component("Ensalada", min, max)])));
    }

    [Fact]
    public void Service_WithoutComponents_IsRejected()
    {
        ResultAssert.FailsOn("Components", MenuRules.Validate(Service([])));
    }

    [Fact]
    public void Component_WithoutDishes_IsRejected()
    {
        ResultAssert.FailsOn("Components[0].DishIds",
            MenuRules.Validate(Service([Component() with { DishIds = [] }])));
    }

    [Fact]
    public void Components_WithSameName_AreRejected()
    {
        ResultAssert.FailsOn("Components[1].Name",
            MenuRules.Validate(Service([Component("Carne"), Component(" carne ")])));
    }

    private static SaveFoodServiceRequest Service(IReadOnlyList<SaveFoodServiceComponentRequest> components,
        decimal price = 250) => new("Comida del día", price, components);

    private static SaveFoodServiceComponentRequest Component(string name = "Carne", int min = 1, int max = 1) =>
        new(null, name, min, max, [DishId]);
}
