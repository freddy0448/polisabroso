using System.Net;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Polisabroso.Modules.Menu.Api;
using Polisabroso.Shared.Time;

namespace Polisabroso.Menu.Tests;

/// <summary>
/// Renders one component to HTML with empty catalogs, on Saturday 2 January 2027.
/// </summary>
internal static class ComponentRenderer
{
    internal static async Task<string> RenderAsync<TComponent>(Dictionary<string, object?> parameters)
        where TComponent : IComponent
    {
        var dailyMenus = new Mock<IDailyMenus>();
        dailyMenus.Setup(menus => menus.ListAsync(It.IsAny<CancellationToken>())).ReturnsAsync([]);
        await using var services = new ServiceCollection().AddLogging()
            .AddSingleton(Mock.Of<IDishCatalog>())
            .AddSingleton(dailyMenus.Object)
            .AddSingleton(Mock.Of<IMenuOffer>())
            .AddSingleton(new BusinessClock(new FixedTimeProvider(new DateTimeOffset(2027, 1, 2, 16, 0, 0, TimeSpan.Zero))))
            .AddSingleton<NavigationManager, FixedNavigationManager>().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        return WebUtility.HtmlDecode(await renderer.Dispatcher.InvokeAsync(async () =>
            (await renderer.RenderComponentAsync<TComponent>(ParameterView.FromDictionary(parameters))).ToHtmlString()));
    }

    private sealed class FixedNavigationManager : NavigationManager
    {
        public FixedNavigationManager() => Initialize("http://localhost/", "http://localhost/");
    }
}
