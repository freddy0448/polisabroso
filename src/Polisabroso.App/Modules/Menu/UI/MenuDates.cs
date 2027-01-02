using System.Globalization;

namespace Polisabroso.Modules.Menu.UI;

/// <summary>
/// Writes dates in Spanish on screen and as yyyy-MM-dd in links, whatever the server's culture is.
/// </summary>
internal static class MenuDates
{
    private const string RouteFormat = "yyyy-MM-dd";
    private static readonly CultureInfo Spanish = CultureInfo.GetCultureInfo("es-DO");

    internal static string Long(DateOnly date) => Capitalize(date.ToString("dddd d 'de' MMMM 'de' yyyy", Spanish));

    internal static string DayAndMonth(DateOnly date) => date.ToString("dddd d 'de' MMMM", Spanish);

    internal static string WeekdayAndDay(DateOnly date) => date.ToString("dddd d", Spanish);

    internal static string ShortWeekday(DateOnly date) => date.ToString("ddd", Spanish).TrimEnd('.');

    internal static string ShortDayAndMonth(DateOnly date) => date.ToString("d MMM", Spanish).TrimEnd('.');

    /// <summary>
    /// Returns "hoy", "mañana" or "ayer", or null for any other date.
    /// </summary>
    internal static string? Relative(DateOnly date, DateOnly today) => (date.DayNumber - today.DayNumber) switch
    {
        0 => "hoy",
        1 => "mañana",
        -1 => "ayer",
        _ => null
    };

    internal static string ToRoute(DateOnly date) => date.ToString(RouteFormat, CultureInfo.InvariantCulture);

    /// <summary>
    /// Far-off years are rejected. Date fields report years like 0002 and 0020 while 2027 is being typed.
    /// </summary>
    internal static DateOnly? Parse(string? text) =>
        DateOnly.TryParseExact(text, RouteFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) &&
        date.Year is >= 2000 and < 2100
            ? date
            : null;

    internal static string Capitalize(string text) => char.ToUpper(text[0], Spanish) + text[1..];
}
