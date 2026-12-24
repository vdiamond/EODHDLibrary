namespace EODHDLibrary;

/// <summary>
/// Construction options for <see cref="EodhdClient"/>.
/// </summary>
public sealed class EodhdClientOptions
{
    /// <summary>
    /// Initializes a new instance with the default base URL, timeout, and no client-side rate limit.
    /// </summary>
    public EodhdClientOptions()
    {
    }

    /// <summary>Gets or sets the EODHD API base URL. Defaults to <c>https://eodhd.com/api</c>.</summary>
    public string BaseUrl { get; set; } = "https://eodhd.com/api";

    /// <summary>Gets or sets the per-request timeout. Defaults to 30 seconds.</summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Gets or sets the optional client-side request cap per trailing 60 seconds.
    /// <see langword="null"/> disables the gate.
    /// </summary>
    public int? MaxRequestsPerMinute { get; set; }
}
