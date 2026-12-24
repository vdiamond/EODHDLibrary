using EODHDLibrary.Enums;

namespace EODHDLibrary.Helpers;

/// <summary>
/// Builds the EODHD fundamentals <c>filter</c> query value.
/// </summary>
public static class FundamentalsFilter
{
    /// <summary>
    /// Returns a comma-separated list of EODHD section wire names, or <see cref="string.Empty"/> when
    /// <paramref name="sections"/> is <see langword="null"/> or empty.
    /// </summary>
    /// <param name="sections">Sections to include.</param>
    /// <returns>The filter string.</returns>
    public static string Build(params FundamentalsSection[]? sections)
    {
        if (sections is null || sections.Length == 0)
        {
            return string.Empty;
        }

        var names = new string[sections.Length];
        for (var i = 0; i < sections.Length; i++)
        {
            names[i] = ToWireName(sections[i]);
        }

        return string.Join(",", names);
    }

    /// <summary>Maps a section to its EODHD wire name.</summary>
    /// <param name="section">The section.</param>
    /// <returns>The wire name.</returns>
    internal static string ToWireName(FundamentalsSection section)
    {
        return section == FundamentalsSection.OutstandingShares ? "outstandingShares" : section.ToString();
    }
}
