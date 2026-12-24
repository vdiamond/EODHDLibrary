namespace EODHDLibrary.Internal;

/// <summary>Resolves and sanitizes pagination links.</summary>
internal static class Pagination
{
    public static bool TryResolveNext(Uri baseAddress, string next, out Uri resolved, out string? error)
    {
        resolved = null!;
        error = null;
        try
        {
            resolved = new Uri(baseAddress, next);
        }
        catch (UriFormatException)
        {
            error = "Invalid pagination link";
            return false;
        }

        if (!string.Equals(resolved.Scheme, baseAddress.Scheme, StringComparison.OrdinalIgnoreCase)
            || !string.Equals(resolved.Host, baseAddress.Host, StringComparison.OrdinalIgnoreCase)
            || resolved.Port != baseAddress.Port)
        {
            error = "Invalid pagination link";
            return false;
        }

        resolved = StripApiToken(resolved);
        return true;
    }

    public static Uri StripApiToken(Uri uri)
    {
        var query = uri.Query;
        if (string.IsNullOrEmpty(query) || query.IndexOf("api_token", StringComparison.OrdinalIgnoreCase) < 0)
        {
            return uri;
        }

        var trimmed = query.StartsWith('?') ? query[1..] : query;
        var kept = new List<string>();
        foreach (var part in trimmed.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var key = part.Split('=', 2)[0];
            if (!key.Equals("api_token", StringComparison.OrdinalIgnoreCase))
            {
                kept.Add(part);
            }
        }

        var builder = new UriBuilder(uri)
        {
            Query = string.Join("&", kept),
        };
        return builder.Uri;
    }

    public static string Normalize(Uri uri)
    {
        return StripApiToken(uri).AbsoluteUri;
    }
}
