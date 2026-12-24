using System.Globalization;
using System.Text;

namespace EODHDLibrary.Internal;

/// <summary>Builds relative request paths and query strings.</summary>
internal sealed class QueryBuilder
{
    public QueryBuilder(string path)
    {
        _path = path;
        Add("fmt", "json");
    }

    public QueryBuilder Add(string key, string? value)
    {
        if (value is null)
        {
            return this;
        }

        // Query keys such as filter[code] and page[limit] stay unescaped to match EODHD examples.
        _parts.Add(key + "=" + Uri.EscapeDataString(value));
        return this;
    }

    public QueryBuilder Add(string key, int value)
    {
        return Add(key, value.ToString(CultureInfo.InvariantCulture));
    }

    public QueryBuilder Add(string key, int? value)
    {
        if (value is null)
        {
            return this;
        }

        return Add(key, value.Value);
    }

    public QueryBuilder Add(string key, long value)
    {
        return Add(key, value.ToString(CultureInfo.InvariantCulture));
    }

    public QueryBuilder AddDate(string key, DateOnly? value)
    {
        if (value is null)
        {
            return this;
        }

        return Add(key, value.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }

    public QueryBuilder AddUnix(string key, DateTime? value)
    {
        if (value is null)
        {
            return this;
        }

        var dt = value.Value;
        var utc = dt.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(dt, DateTimeKind.Utc)
            : dt.ToUniversalTime();
        var seconds = new DateTimeOffset(utc).ToUnixTimeSeconds();
        return Add(key, seconds.ToString(CultureInfo.InvariantCulture));
    }

    public string Build()
    {
        if (_parts.Count == 0)
        {
            return _path;
        }

        var builder = new StringBuilder(_path);
        builder.Append(_path.Contains('?', StringComparison.Ordinal) ? '&' : '?');
        builder.Append(string.Join("&", _parts));
        return builder.ToString();
    }

    public static string EscapePath(string value)
    {
        return Uri.EscapeDataString(value);
    }

    #region private
    private readonly string _path;
    private readonly List<string> _parts = [];
    #endregion
}
