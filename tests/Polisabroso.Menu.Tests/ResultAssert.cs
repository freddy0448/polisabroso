using FluentResults;

namespace Polisabroso.Menu.Tests;

internal static class ResultAssert
{
    internal static void FailsOn(string field, IResultBase result)
    {
        Assert.True(result.IsFailed);
        Assert.Contains(field, result.Errors.SelectMany(error =>
            error.Metadata.TryGetValue("Fields", out var fields) ? (string[])fields : []));
    }
}
