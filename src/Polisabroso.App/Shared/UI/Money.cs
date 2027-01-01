using System.Globalization;

namespace Polisabroso.Shared.UI;

/// <summary>
/// Reads and writes Dominican pesos the same way on every screen, whatever the server's culture is.
/// </summary>
public static class Money
{
    public static string Format(decimal amount) => "RD$" + amount.ToString("N2", CultureInfo.InvariantCulture);

    public static string ToInput(decimal? amount) =>
        amount?.ToString("0.00", CultureInfo.InvariantCulture) ?? string.Empty;

    /// <summary>
    /// Commas are rejected instead of guessed: 10,50 could mean ten and a half or one thousand fifty.
    /// </summary>
    public static bool TryParse(string? text, out decimal amount) =>
        decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingWhite |
                               NumberStyles.AllowTrailingWhite, CultureInfo.InvariantCulture, out amount);
}
