using FluentResults;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Polisabroso.Modules.Menu.Domain;
using Polisabroso.Persistence;

namespace Polisabroso.Modules.Menu.Internal;

internal static class MenuPersistence
{
    private const int DuplicateIndexKey = 2601;
    private const int DuplicateConstraintKey = 2627;

    /// <summary>
    /// Saves and turns expected conflicts into messages. The database decides whether a name or date is taken, so
    /// two users saving the same one at once cannot both succeed.
    /// </summary>
    internal static async Task<Result> SaveMenuChangesAsync(this AppDbContext context, string duplicateMessage,
        CancellationToken cancellationToken, string duplicateField = "Name")
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
            return Result.Ok();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Fail("Otra persona cambió estos datos mientras los editabas. Vuelve a abrirlos.");
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException
        {
            Number: DuplicateIndexKey or DuplicateConstraintKey
        })
        {
            return Result.Fail(MenuRules.FieldError(duplicateMessage, duplicateField));
        }
    }
}
