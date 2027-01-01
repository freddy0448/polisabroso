using FluentResults;
using Microsoft.AspNetCore.Authorization;
using Polisabroso.Modules.Menu.Api;
using Polisabroso.Modules.Menu.UI;
using Polisabroso.Shared.UI;

namespace Polisabroso.Menu.Tests;

public class MenuFormTests
{
    [Theory]
    [InlineData(typeof(Dishes))]
    [InlineData(typeof(FoodServices))]
    [InlineData(typeof(FoodServiceEditor))]
    public void MenuPages_RequireSignedInUser(Type page)
    {
        Assert.NotEmpty(page.GetCustomAttributes(typeof(AuthorizeAttribute), true));
    }

    [Fact]
    public void Money_FormatsAndReadsDominicanPesos()
    {
        Assert.Equal("RD$1,250.50", Money.Format(1250.5m));
        Assert.True(Money.TryParse(" 150.5 ", out var amount));
        Assert.Equal(150.5m, amount);
    }

    [Theory]
    [InlineData("10,50")]
    [InlineData("1,250.00")]
    [InlineData("-5")]
    [InlineData("abc")]
    [InlineData("")]
    public void Money_AmbiguousOrInvalidText_IsRejected(string text)
    {
        Assert.False(Money.TryParse(text, out _));
    }

    [Fact]
    public void DishInput_NotSoldLoose_DropsTheTypedPrice()
    {
        var (request, errors) = new DishInput { Name = "Tostones", Price = "60.00" }.ToRequest();

        Assert.False(errors.Any);
        Assert.Null(request.UnitPrice);
    }

    [Fact]
    public void DishInput_UnreadablePrice_ExplainsTheFormat()
    {
        var (_, errors) = new DishInput { Name = "Cerdo", Unit = SaleUnit.Pound, Price = "320,50" }.ToRequest();

        Assert.Equal("Escribe el precio con punto, como 150.50", errors["UnitPrice"]);
    }

    [Fact]
    public void FoodServiceInput_EmptyForm_ReportsEveryProblemAtOnce()
    {
        var input = new FoodServiceInput();
        input.Components.Add(new FoodServiceComponentInput { MinSelections = null });

        var (_, errors) = input.ToRequest();

        Assert.NotNull(errors["Name"]);
        Assert.Equal("Ingresa el precio del servicio.", errors["Price"]);
        Assert.NotNull(errors["Components[0].Name"]);
        Assert.Equal("Ingresa el mínimo.", errors["Components[0].MinSelections"]);
        Assert.NotNull(errors["Components[0].DishIds"]);
    }

    [Fact]
    public void FoodServiceInput_Move_ChangesOrderAndIgnoresTheEdges()
    {
        var input = new FoodServiceInput();
        var (meat, rice) = (new FoodServiceComponentInput { Name = "Carne" },
            new FoodServiceComponentInput { Name = "Arroz" });
        input.Components.AddRange([meat, rice]);

        input.Move(rice, 1);
        input.Move(rice, -1);

        Assert.Equal([rice, meat], input.Components);
    }

    [Theory]
    [InlineData(1, 1, "elige 1")]
    [InlineData(0, 2, "opcional, hasta 2")]
    [InlineData(1, 3, "elige de 1 a 3")]
    public void SelectionSummary_DescribesTheRange(int min, int max, string expected)
    {
        Assert.Equal(expected,
            new FoodServiceComponentInput { MinSelections = min, MaxSelections = max }.SelectionSummary);
    }

    [Fact]
    public void FieldErrors_SeparateFieldMessagesFromGeneralOnes()
    {
        var errors = new FieldErrors();
        errors.Add(Result.Fail("No se encontró el plato."));

        Assert.True(errors.Any);
        Assert.Equal("No se encontró el plato.", errors.Summary);
        Assert.Null(errors["Name"]);
    }
}
