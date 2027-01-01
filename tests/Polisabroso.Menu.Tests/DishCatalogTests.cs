using Polisabroso.Modules.Menu.Api;
using Polisabroso.Modules.Menu.Internal;

namespace Polisabroso.Menu.Tests;

public class DishCatalogTests(TestDatabase database) : IClassFixture<TestDatabase>
{
    private readonly DishCatalog _dishes = new(database);

    [Fact]
    public async Task Create_ValidDish_IsListedActiveWithTrimmedName()
    {
        var created = await _dishes.CreateAsync(new SaveDishRequest(" Cerdo asado ", SaleUnit.Pound, 325.50m));

        var dish = Assert.Single(await _dishes.ListAsync(), dish => dish.Id == created.Value);
        Assert.Equal(new DishView(created.Value, "Cerdo asado", SaleUnit.Pound, 325.50m, true), dish);
    }

    [Fact]
    public async Task Save_NameAlreadyUsed_IsRejected()
    {
        await _dishes.CreateAsync(new SaveDishRequest("Moro", null, null));
        var other = await _dishes.CreateAsync(new SaveDishRequest("Locrio", null, null));

        ResultAssert.FailsOn("Name", await _dishes.CreateAsync(new SaveDishRequest("MORO", null, null)));
        ResultAssert.FailsOn("Name", await _dishes.UpdateAsync(other.Value, new SaveDishRequest("Moro", null, null)));
    }

    [Fact]
    public async Task Update_RemovingUnitAndPrice_StopsLooseSale()
    {
        var created = await _dishes.CreateAsync(new SaveDishRequest("Tostones", SaleUnit.Ration, 60));

        Assert.True((await _dishes.UpdateAsync(created.Value, new SaveDishRequest("Tostones", null, null))).IsSuccess);

        var dish = Assert.Single(await _dishes.ListAsync(), dish => dish.Id == created.Value);
        Assert.Null(dish.Unit);
        Assert.Null(dish.UnitPrice);
    }

    [Fact]
    public async Task SetActive_Deactivated_RemainsListed()
    {
        var created = await _dishes.CreateAsync(new SaveDishRequest("Sancocho", null, null));

        Assert.True((await _dishes.SetActiveAsync(created.Value, false)).IsSuccess);

        Assert.False(Assert.Single(await _dishes.ListAsync(), dish => dish.Id == created.Value).IsActive);
    }

    [Fact]
    public async Task UnknownDish_IsRejected()
    {
        Assert.True((await _dishes.UpdateAsync(Guid.NewGuid(), new SaveDishRequest("X", null, null))).IsFailed);
        Assert.True((await _dishes.SetActiveAsync(Guid.NewGuid(), false)).IsFailed);
    }
}
