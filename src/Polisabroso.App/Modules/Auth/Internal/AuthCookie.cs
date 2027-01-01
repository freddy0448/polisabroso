namespace Polisabroso.Modules.Auth.Internal;

internal static class AuthCookie
{
    internal static IServiceCollection ConfigureAuthCookie(this IServiceCollection services) =>
        services.ConfigureApplicationCookie(options => options.LoginPath = "/login");
}
