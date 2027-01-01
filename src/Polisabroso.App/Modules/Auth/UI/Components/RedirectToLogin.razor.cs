using Microsoft.AspNetCore.Components;

namespace Polisabroso.Modules.Auth.UI.Components;

public partial class RedirectToLogin : ComponentBase
{
    [Inject] private NavigationManager Navigation { get; set; } = default!;

    protected override void OnInitialized() => Navigation.NavigateTo("/login", forceLoad: true);
}
