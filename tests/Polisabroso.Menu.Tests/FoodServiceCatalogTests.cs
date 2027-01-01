using Polisabroso.Modules.Menu.Api;
using Polisabroso.Modules.Menu.Internal;

namespace Polisabroso.Menu.Tests;

public class FoodServiceCatalogTests(TestDatabase database) : IClassFixture<TestDatabase>
{
    private readonly DishCatalog _dishes = new(database);
    private readonly FoodServiceCatalog _services = new(database);

    [Fact]
    public async Task Create_ComponentsAndConstraints_ArePersistedInOrder()
    {
        var chicken = await CreateDishAsync("Pollo guisado");
        var rice = await CreateDishAsync("Arroz blanco");

        var created = await _services.CreateAsync(new SaveFoodServiceRequest("Comida del día", 250,
        [
            new(null, "Carne", 1, 1, [chicken]),
            new(null, "Arroz", 1, 1, [rice]),
            // The same dish may be eligible in several components.
            new(null, "Acompañantes", 0, 2, [rice, chicken])
        ]));

        var service = await _services.FindAsync(created.Value);
        Assert.NotNull(service);
        Assert.Equal(("Comida del día", 250m, true), (service.Name, service.Price, service.IsActive));
        Assert.Equal([("Carne", 1, 1), ("Arroz", 1, 1), ("Acompañantes", 0, 2)],
            service.Components.Select(component =>
                (component.Name, component.MinSelections, component.MaxSelections)));
        Assert.Equal(["Arroz blanco", "Pollo guisado"], service.Components[2].Dishes.Select(dish => dish.Name));
    }

    [Fact]
    public async Task Update_ReordersAddsAndRemovesComponents_KeepingIds()
    {
        var first = await CreateDishAsync("Res guisada");
        var second = await CreateDishAsync("Moro de guandules");
        var created = await _services.CreateAsync(new SaveFoodServiceRequest("Almuerzo ejecutivo", 300,
            [new(null, "Carne", 1, 1, [first]), new(null, "Arroz", 1, 1, [second]), new(null, "Postre", 0, 1, [first])]));
        var before = (await _services.FindAsync(created.Value))!;
        var (meat, rice) = (before.Components[0], before.Components[1]);

        var updated = await _services.UpdateAsync(created.Value, new SaveFoodServiceRequest("Almuerzo ejecutivo", 325,
        [
            new(rice.Id, "Arroz", 1, 2, [first, second]),
            new(meat.Id, "Carnes", 1, 1, [second]),
            new(null, "Ensalada", 0, 1, [first])
        ]));

        Assert.True(updated.IsSuccess);
        var after = (await _services.FindAsync(created.Value))!;
        Assert.Equal(325, after.Price);
        Assert.Equal(["Arroz", "Carnes", "Ensalada"], after.Components.Select(component => component.Name));
        Assert.Equal([rice.Id, meat.Id], after.Components.Take(2).Select(component => component.Id));
        Assert.Equal(2, after.Components[0].Dishes.Count);
        Assert.Equal(second, Assert.Single(after.Components[1].Dishes).Id);
    }

    [Fact]
    public async Task Save_InactiveDish_IsOnlyAllowedWhereAlreadyAssigned()
    {
        var dish = await CreateDishAsync("Bacalao");
        var created = await _services.CreateAsync(new SaveFoodServiceRequest("Plato de pescado", 400,
            [new(null, "Pescado", 1, 1, [dish])]));
        var component = (await _services.FindAsync(created.Value))!.Components[0];
        await _dishes.SetActiveAsync(dish, false);

        var kept = new SaveFoodServiceComponentRequest(component.Id, "Pescado", 1, 1, [dish]);
        Assert.True((await _services.UpdateAsync(created.Value,
            new SaveFoodServiceRequest("Plato de pescado", 420, [kept]))).IsSuccess);

        ResultAssert.FailsOn("Components[1].DishIds", await _services.UpdateAsync(created.Value,
            new SaveFoodServiceRequest("Plato de pescado", 420, [kept, new(null, "Extra", 0, 1, [dish])])));
    }

    [Fact]
    public async Task Save_UnknownDishOrForeignComponent_IsRejectedWithoutSaving()
    {
        var dish = await CreateDishAsync("Chuleta");
        var owner = await _services.CreateAsync(new SaveFoodServiceRequest("Servicio A", 100,
            [new(null, "Carne", 1, 1, [dish])]));
        var foreignId = (await _services.FindAsync(owner.Value))!.Components[0].Id;

        ResultAssert.FailsOn("Components[0].DishIds", await _services.CreateAsync(
            new SaveFoodServiceRequest("Servicio B", 100, [new(null, "Carne", 1, 1, [Guid.NewGuid()])])));
        ResultAssert.FailsOn("Components[0].Name", await _services.CreateAsync(
            new SaveFoodServiceRequest("Servicio B", 100, [new(foreignId, "Carne", 1, 1, [dish])])));
        Assert.DoesNotContain(await _services.ListAsync(), service => service.Name == "Servicio B");
    }

    [Fact]
    public async Task Save_NameAlreadyUsed_IsRejected()
    {
        var dish = await CreateDishAsync("Longaniza");
        var request = new SaveFoodServiceRequest("Desayuno", 150, [new(null, "Carne", 1, 1, [dish])]);
        Assert.True((await _services.CreateAsync(request)).IsSuccess);

        ResultAssert.FailsOn("Name", await _services.CreateAsync(request));
    }

    [Fact]
    public async Task SetActive_Deactivated_KeepsConfiguration()
    {
        var dish = await CreateDishAsync("Pastelón");
        var created = await _services.CreateAsync(new SaveFoodServiceRequest("Cena", 200,
            [new(null, "Principal", 1, 1, [dish])]));

        Assert.True((await _services.SetActiveAsync(created.Value, false)).IsSuccess);

        var service = (await _services.FindAsync(created.Value))!;
        Assert.False(service.IsActive);
        Assert.Single(service.Components);
    }

    private async Task<Guid> CreateDishAsync(string name) =>
        (await _dishes.CreateAsync(new SaveDishRequest(name, null, null))).Value;
}
