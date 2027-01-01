using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Polisabroso.Modules.Auth.Api;
using Polisabroso.Modules.Auth.Internal;

namespace Polisabroso.Auth.Tests;

public class AuthSignOutTests
{
    [Fact]
    public async Task Logout_PostWithToken_EndsSessionAndRedirectsToLogin()
    {
        await using var app = await StartApp();
        using var client = CreateClient(app);
        (await client.GetAsync("/start-session")).EnsureSuccessStatusCode();
        var token = await client.GetStringAsync("/token");

        using var response = await client.PostAsync("/auth/sign-out", Form(token));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/login", response.Headers.Location!.OriginalString);
        using var afterwards = await client.GetAsync("/private");
        Assert.Equal(HttpStatusCode.Redirect, afterwards.StatusCode);
    }

    [Fact]
    public async Task Logout_PostWithoutToken_KeepsSession()
    {
        await using var app = await StartApp();
        using var client = CreateClient(app);
        (await client.GetAsync("/start-session")).EnsureSuccessStatusCode();

        using var response = await client.PostAsync("/auth/sign-out", Form(token: null));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("chef", await client.GetStringAsync("/private"));
    }

    [Fact]
    public async Task ProtectedPage_AnonymousRequest_RedirectsToLogin()
    {
        await using var app = await StartApp();
        using var client = CreateClient(app);

        using var response = await client.GetAsync("/private");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/login", response.Headers.Location!.AbsolutePath);
    }

    private static FormUrlEncodedContent Form(string? token) =>
        new(token is null ? [] : new Dictionary<string, string> { ["__RequestVerificationToken"] = token });

    private static HttpClient CreateClient(WebApplication app) =>
        new(new HttpClientHandler { AllowAutoRedirect = false }) { BaseAddress = new Uri(app.Urls.Single()) };

    private static async Task<WebApplication> StartApp()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddAntiforgery();
        builder.Services.AddAuthentication(AuthConstants.ApplicationScheme).AddIdentityCookies();
        builder.Services.ConfigureAuthCookie();
        builder.Services.AddAuthorization();
        builder.Services.Configure<IdentityOptions>(_ => { });
        builder.Services.AddSingleton(Mock.Of<IUserAuth>());
        builder.Services.AddSingleton(Mock.Of<ISecurityStampValidator>());

        var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseAntiforgery();
        app.MapAuthEndpoints();
        app.MapGet("/start-session", (HttpContext context) => context.SignInAsync(AuthConstants.ApplicationScheme,
            new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, "chef")],
                AuthConstants.ApplicationScheme))));
        app.MapGet("/token", (HttpContext context, IAntiforgery antiforgery) =>
            antiforgery.GetAndStoreTokens(context).RequestToken!);
        app.MapGet("/private", (HttpContext context) => context.User.Identity!.Name!).RequireAuthorization();
        await app.StartAsync();
        return app;
    }
}
