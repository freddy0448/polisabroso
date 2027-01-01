using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Polisabroso.Persistence;

namespace Polisabroso.Menu.Tests;

/// <summary>
/// Creates a LocalDB database with the real migrations for one test class and drops it afterwards.
/// </summary>
public sealed class TestDatabase : IAsyncLifetime, IDbContextFactory<AppDbContext>
{
    private readonly DbContextOptions<AppDbContext> _options = new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlServer($@"Server=(localdb)\MSSQLLocalDB;Database=Polisabroso_Test_{Guid.NewGuid():N};" +
                      "Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=60")
        // Identity picks its table layout from the application's options, so they must match Program.cs.
        .UseApplicationServiceProvider(new ServiceCollection()
            .Configure<IdentityOptions>(options => options.Stores.SchemaVersion = IdentitySchemaVersions.Version3)
            .BuildServiceProvider())
        .Options;

    public AppDbContext CreateDbContext() => new(_options);

    public async Task InitializeAsync()
    {
        await using var context = CreateDbContext();
        await context.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await using var context = CreateDbContext();
        await context.Database.EnsureDeletedAsync();
    }
}
