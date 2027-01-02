using Polisabroso.Modules.Menu.Api;
using Polisabroso.Modules.Menu.UI;

namespace Polisabroso.Menu.Tests;

public class DailyMenuTextTests
{
    private static readonly DateOnly Saturday = new(2027, 1, 2);

    [Fact]
    public void Dates_AreWrittenInSpanish()
    {
        Assert.Equal("Sábado 2 de enero de 2027", MenuDates.Long(Saturday));
        Assert.Equal("sáb", MenuDates.ShortWeekday(Saturday));
        Assert.Equal("2 ene", MenuDates.ShortDayAndMonth(Saturday));
    }

    [Theory]
    [InlineData(0, "hoy")]
    [InlineData(1, "mañana")]
    [InlineData(-1, "ayer")]
    [InlineData(2, null)]
    public void Relative_NamesOnlyTheDaysAroundToday(int days, string? expected)
    {
        Assert.Equal(expected, MenuDates.Relative(Saturday.AddDays(days), Saturday));
    }

    [Theory]
    [InlineData("2027-01-02", true)]
    [InlineData("0002-01-02", false)]
    [InlineData("0202-01-02", false)]
    [InlineData("2027-02-30", false)]
    [InlineData("hoy", false)]
    [InlineData(null, false)]
    public void Parse_AcceptsOnlyCompleteNearbyDates(string? text, bool isValid)
    {
        Assert.Equal(isValid, MenuDates.Parse(text) is not null);
    }

    [Fact]
    public void Service_SaysWhatItIsMissing()
    {
        Assert.Equal("Se puede vender", MenuText.Describe(Service(("Carne", 1, 1))));
        Assert.Equal("Se puede vender, sin Postre", MenuText.Describe(Service(("Carne", 1, 1), ("Postre", 0, 0))));
        Assert.Equal("No se puede vender, falta Carne",
            MenuText.Describe(Service(("Carne", 1, 0), ("Postre", 0, 0))));
        Assert.Equal("No se puede vender, faltan Carne, Arroz y Ensalada",
            MenuText.Describe(Service(("Carne", 1, 0), ("Arroz", 1, 0), ("Ensalada", 1, 0))));
    }

    private static OfferedFoodServiceView Service(params (string Name, int Min, int DishCount)[] components) =>
        new(Guid.NewGuid(), "Comida del día", 275,
        [
            .. components.Select(component => new OfferedComponentView(Guid.NewGuid(), component.Name, component.Min, 2,
                [.. Enumerable.Range(0, component.DishCount).Select(_ => new OfferedDishView(Guid.NewGuid(), "Plato"))]))
        ]);
}
