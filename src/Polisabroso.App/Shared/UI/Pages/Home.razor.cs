using Microsoft.AspNetCore.Authorization;

namespace Polisabroso.Shared.UI.Pages;

[Authorize]
public partial class Home
{
    private static readonly (string Name, string Description)[] Modules =
    [
        ("Órdenes", "Ventas de platos y productos"),
        ("Menú", "Comida por libras o raciones"),
        ("Inventario", "Productos, cantidades y precios"),
        ("Mesas", "Órdenes por mesa y por persona"),
        ("Cuentas", "Por cobrar y por pagar"),
        ("Reportes", "Resumen del negocio")
    ];
}
