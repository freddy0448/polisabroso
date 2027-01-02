using Polisabroso.Modules.Menu.Api;

namespace Polisabroso.Modules.Menu.UI;

/// <summary>
/// Phrases that several menu screens share.
/// </summary>
internal static class MenuText
{
    internal static string LooseSale(SaleUnit? unit) => unit switch
    {
        SaleUnit.Pound => "Por libra",
        SaleUnit.Ration => "Por ración",
        _ => "Solo en servicios"
    };

    internal static string Dishes(int count) => count == 1 ? "1 plato" : $"{count} platos";

    /// <summary>
    /// Joins names the way they are read aloud: "Carne, Arroz y Ensalada".
    /// </summary>
    internal static string Join(IReadOnlyList<string> names) =>
        names.Count < 2 ? string.Concat(names) : $"{string.Join(", ", names.SkipLast(1))} y {names[^1]}";

    internal static string Describe(OfferedFoodServiceView service)
    {
        var missing = NamesOf(service.Components.Where(component => component.IsMissingDishes));
        if (missing.Count > 0)
        {
            return $"No se puede vender, {(missing.Count == 1 ? "falta" : "faltan")} {Join(missing)}";
        }

        var unavailable = NamesOf(service.Components.Where(component => component.Dishes.Count == 0));
        return unavailable.Count == 0 ? "Se puede vender" : $"Se puede vender, sin {Join(unavailable)}";
    }

    private static List<string> NamesOf(IEnumerable<OfferedComponentView> components) =>
        [.. components.Select(component => component.Name)];
}
