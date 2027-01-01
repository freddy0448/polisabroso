using Microsoft.AspNetCore.Authorization;
using Polisabroso.Modules.Auth.UI;
using Polisabroso.Shared.UI.Pages;

namespace Polisabroso.Auth.Tests;

public class PageAuthorizationTests
{
    [Fact]
    public void Home_RequiresSignedInUser()
    {
        Assert.NotEmpty(typeof(Home).GetCustomAttributes(typeof(AuthorizeAttribute), true));
    }

    [Theory]
    [InlineData(typeof(Login))]
    [InlineData(typeof(Signup))]
    public void AccessPages_StayPublic(Type page)
    {
        Assert.Empty(page.GetCustomAttributes(typeof(AuthorizeAttribute), true));
    }
}
