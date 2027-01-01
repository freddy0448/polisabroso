using Microsoft.AspNetCore.Components;

namespace Polisabroso.Modules.Menu.UI.Components;

/// <summary>
/// Says what just happened and, when it can be reversed, offers to undo it.
/// </summary>
public partial class Notice : ComponentBase
{
    [Parameter] public string? Message { get; set; }
    [Parameter] public EventCallback OnUndo { get; set; }
}
