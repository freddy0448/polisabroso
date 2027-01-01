using System.Globalization;

namespace Polisabroso.Modules.Menu.UI;

internal static class CatalogSearch
{
    /// <summary>
    /// Ignores case and accents, so "pastelon" finds "Pastelón".
    /// </summary>
    internal static bool Matches(string name, string search) =>
        CultureInfo.InvariantCulture.CompareInfo.IndexOf(name, search.Trim(),
            CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
}
