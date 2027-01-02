using Microsoft.AspNetCore.Components;

namespace Polisabroso.Modules.Menu.UI.Components;

/// <summary>
/// The paper-ticket frame that menu screens use to preview what reaches the cash register. One per page.
/// </summary>
public partial class TicketCard : ComponentBase
{
    [Parameter, EditorRequired] public string Caption { get; set; } = string.Empty;
    [Parameter, EditorRequired] public string Title { get; set; } = string.Empty;
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
