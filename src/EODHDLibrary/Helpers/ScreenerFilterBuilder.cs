using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using EODHDLibrary.Enums;

namespace EODHDLibrary.Helpers;

/// <summary>
/// Serializes stock-screener filters and sort strings for the EODHD screener endpoint.
/// </summary>
public static class ScreenerFilterBuilder
{
    /// <summary>
    /// Serializes filter triples as <c>[["field","op",value],...]</c>.
    /// </summary>
    /// <param name="filters">The filters to serialize.</param>
    /// <returns>The JSON array string.</returns>
    public static string ToJson(IEnumerable<ScreenerFilter> filters)
    {
        ArgumentNullException.ThrowIfNull(filters);

        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))
        {
            writer.WriteStartArray();
            foreach (var filter in filters)
            {
                if (filter is null)
                {
                    throw new ArgumentNullException(nameof(filters), "Filter elements cannot be null.");
                }

                writer.WriteStartArray();
                writer.WriteStringValue(FieldToApi(filter.Field));
                writer.WriteStringValue(OperatorToApi(filter.Op));
                WriteValue(writer, filter.Value);
                writer.WriteEndArray();
            }

            writer.WriteEndArray();
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }

    /// <summary>
    /// Produces <c>{api_field}.{asc|desc}</c> for the screener <c>sort</c> query parameter.
    /// </summary>
    /// <param name="field">The sort field.</param>
    /// <param name="direction">The sort direction.</param>
    /// <returns>The sort string.</returns>
    public static string SortString(ScreenerSortField field, SortDirection direction)
    {
        if (!Enum.IsDefined(field))
        {
            throw new ArgumentException("Value is not a defined screener sort field.", nameof(field));
        }

        if (!Enum.IsDefined(direction))
        {
            throw new ArgumentException("Value is not a defined sort direction.", nameof(direction));
        }

        var suffix = direction == SortDirection.Asc ? "asc" : "desc";
        return FieldToApi(field) + "." + suffix;
    }

    /// <summary>Maps a screener sort field to its EODHD API name.</summary>
    /// <param name="field">The sort field.</param>
    /// <returns>The API field name.</returns>
    internal static string FieldToApi(ScreenerSortField field)
    {
        return field switch
        {
            ScreenerSortField.MarketCapitalization => "market_capitalization",
            ScreenerSortField.EarningsShare => "earnings_share",
            ScreenerSortField.DividendYield => "dividend_yield",
            ScreenerSortField.Refund1dPercent => "refund_1d_p",
            ScreenerSortField.Refund5dPercent => "refund_5d_p",
            ScreenerSortField.AdjustedClose => "adjusted_close",
            ScreenerSortField.AvgVol1d => "avgvol_1d",
            ScreenerSortField.AvgVol200d => "avgvol_200d",
            _ => throw new ArgumentException("Value is not a defined screener sort field.", nameof(field)),
        };
    }

    #region private
    private static string FieldToApi(ScreenerField field)
    {
        return field switch
        {
            ScreenerField.MarketCapitalization => "market_capitalization",
            ScreenerField.EarningsShare => "earnings_share",
            ScreenerField.DividendYield => "dividend_yield",
            ScreenerField.Refund1dPercent => "refund_1d_p",
            ScreenerField.Refund5dPercent => "refund_5d_p",
            ScreenerField.AdjustedClose => "adjusted_close",
            ScreenerField.AvgVol1d => "avgvol_1d",
            ScreenerField.AvgVol200d => "avgvol_200d",
            ScreenerField.Code => "code",
            ScreenerField.Name => "name",
            ScreenerField.Exchange => "exchange",
            ScreenerField.Sector => "sector",
            ScreenerField.Industry => "industry",
            _ => throw new ArgumentException("Value is not a defined screener field.", nameof(field)),
        };
    }

    private static string OperatorToApi(FilterOperator op)
    {
        return op switch
        {
            FilterOperator.Equal => "=",
            FilterOperator.NotEqual => "!=",
            FilterOperator.GreaterThan => ">",
            FilterOperator.GreaterOrEqual => ">=",
            FilterOperator.LessThan => "<",
            FilterOperator.LessOrEqual => "<=",
            FilterOperator.Match => "match",
            _ => throw new ArgumentException("Value is not a defined filter operator.", nameof(op)),
        };
    }

    private static void WriteValue(Utf8JsonWriter writer, object? value)
    {
        switch (value)
        {
            case null:
                writer.WriteNullValue();
                break;
            case string s:
                writer.WriteStringValue(s);
                break;
            case bool b:
                writer.WriteBooleanValue(b);
                break;
            case byte or sbyte or short or ushort or int or uint or long or ulong:
                writer.WriteNumberValue(Convert.ToInt64(value, CultureInfo.InvariantCulture));
                break;
            case float f:
                writer.WriteNumberValue(f);
                break;
            case double d:
                writer.WriteNumberValue(d);
                break;
            case decimal m:
                writer.WriteNumberValue(m);
                break;
            default:
                writer.WriteStringValue(Convert.ToString(value, CultureInfo.InvariantCulture));
                break;
        }
    }
    #endregion
}
