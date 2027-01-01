using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;

namespace Polisabroso.Shared.UI.Layout;

/// <summary>
/// The main navigation. On narrow screens its links stay behind a button until they are asked for.
/// </summary>
public partial class NavMenu : ComponentBase, IDisposable
{
    private static readonly (string Name, string IconPath)[] UpcomingModules =
    [
        ("Órdenes", "M6 3h12v18l-3-2-3 2-3-2-3 2zM9 8h6M9 12h6"),
        ("Inventario", "M3 7l9-4 9 4v10l-9 4-9-4zM3 7l9 4 9-4M12 11v10"),
        ("Mesas", "M3 9h18M5 9l-2 11M19 9l2 11M8 9V6h8v3"),
        ("Cuentas", "M3 6h18v12H3zM3 10h18M7 15h4"),
        ("Reportes", "M4 20V4M4 20h16M9 16v-5M14 16V8M19 16v-9")
    ];

    private bool _isOpen;
    private ElementReference _toggle;

    [Inject] private NavigationManager Navigation { get; set; } = default!;

    protected override void OnInitialized() => Navigation.LocationChanged += HandleLocationChanged;

    public void Dispose() => Navigation.LocationChanged -= HandleLocationChanged;

    private void Toggle() => _isOpen = !_isOpen;

    private async Task HandleKeyDownAsync(KeyboardEventArgs args)
    {
        if (_isOpen && args.Key == "Escape")
        {
            _isOpen = false;
            await _toggle.FocusAsync();
        }
    }

    private void HandleLocationChanged(object? sender, LocationChangedEventArgs args)
    {
        _isOpen = false;
        _ = InvokeAsync(StateHasChanged);
    }
}
