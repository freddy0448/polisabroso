namespace Polisabroso.Shared.Time;

/// <summary>
/// Tells the current date where the business is, whatever time zone the server runs in.
/// </summary>
public sealed class BusinessClock(TimeProvider timeProvider)
{
    private static readonly TimeZoneInfo TimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Santo_Domingo");

    public DateOnly Today => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), TimeZone).DateTime);
}
