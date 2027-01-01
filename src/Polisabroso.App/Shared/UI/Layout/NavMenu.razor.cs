namespace Polisabroso.Shared.UI.Layout;

public partial class NavMenu
{
    private static readonly (string Name, string IconPath)[] UpcomingModules =
    [
        ("Órdenes", "M6 3h12v18l-3-2-3 2-3-2-3 2zM9 8h6M9 12h6"),
        ("Menú", "M3 11h18a9 9 0 0 1-18 0zM8 7V4M12 7V3M16 7V4"),
        ("Inventario", "M3 7l9-4 9 4v10l-9 4-9-4zM3 7l9 4 9-4M12 11v10"),
        ("Mesas", "M3 9h18M5 9l-2 11M19 9l2 11M8 9V6h8v3"),
        ("Cuentas", "M3 6h18v12H3zM3 10h18M7 15h4"),
        ("Reportes", "M4 20V4M4 20h16M9 16v-5M14 16V8M19 16v-9")
    ];
}
