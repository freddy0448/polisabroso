using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Polisabroso.Modules.Auth.Domain;

namespace Polisabroso.Persistence;

/// <summary>
/// Modules map their own entities with <see cref="IEntityTypeConfiguration{TEntity}"/> and read them through
/// <c>Set&lt;T&gt;()</c>, so this class never exposes one module's tables to another.
/// </summary>
public class AppDbContext(DbContextOptions options) : IdentityDbContext<AppUser, AppRole, Guid>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
