using Microsoft.AspNetCore.Components;

namespace Polisabroso.Modules.Menu.UI.Components;

public partial class CatalogToolbar : ComponentBase
{
    [Parameter, EditorRequired] public string SearchLabel { get; set; } = string.Empty;
    [Parameter] public string Search { get; set; } = string.Empty;
    [Parameter] public EventCallback<string> SearchChanged { get; set; }
    [Parameter] public bool ShowInactive { get; set; }
    [Parameter] public EventCallback<bool> ShowInactiveChanged { get; set; }
}
