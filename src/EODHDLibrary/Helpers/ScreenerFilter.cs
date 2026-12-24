using EODHDLibrary.Enums;

namespace EODHDLibrary.Helpers;

/// <summary>
/// One stock-screener filter triple.
/// </summary>
/// <param name="Field">The field to filter.</param>
/// <param name="Op">The comparison operator.</param>
/// <param name="Value">The comparison value.</param>
public sealed record ScreenerFilter(ScreenerField Field, FilterOperator Op, object Value);
