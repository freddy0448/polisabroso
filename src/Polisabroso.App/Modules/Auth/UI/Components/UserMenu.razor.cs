using Microsoft.AspNetCore.Components;

namespace Polisabroso.Modules.Auth.UI.Components;

public partial class UserMenu : ComponentBase
{
    [Parameter, EditorRequired] public string? Username { get; set; }

    private string Initial => string.IsNullOrEmpty(Username) ? string.Empty : Username[..1].ToUpperInvariant();
}
