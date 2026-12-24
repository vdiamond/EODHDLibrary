using System.Net.Http.Headers;
using System.Text.Json;
using EODHDLibrary.Internal;

namespace EODHDLibrary;

/// <summary>
/// Async client for the EODHD REST API.
/// </summary>
public sealed partial class EodhdClient : IDisposable
{
    /// <summary>
    /// Initializes a client that owns its <see cref="HttpClient"/> handler.
    /// </summary>
    /// <param name="apiKey">EODHD API key.</param>
    /// <param name="options">Optional client options.</param>
    public EodhdClient(string apiKey, EodhdClientOptions? options = null)
        : this(apiKey, new HttpClientHandler(), options, disposeHandler: true, TimeProvider.System)
    {
    }

    /// <summary>
    /// Initializes a client that sends requests through <paramref name="handler"/>.
    /// </summary>
    /// <param name="apiKey">EODHD API key.</param>
    /// <param name="handler">HTTP handler used for requests.</param>
    /// <param name="options">Optional client options.</param>
    /// <param name="disposeHandler">Whether disposing the client also disposes <paramref name="handler"/>.</param>
    public EodhdClient(string apiKey, HttpMessageHandler handler, EodhdClientOptions? options = null, bool disposeHandler = false)
        : this(apiKey, handler, options, disposeHandler, TimeProvider.System)
    {
    }

    /// <summary>
    /// Initializes a client with an explicit clock. Used by tests to avoid real 60-second waits.
    /// </summary>
    internal EodhdClient(string apiKey, HttpMessageHandler handler, EodhdClientOptions? options, bool disposeHandler, TimeProvider timeProvider)
    {
        ArgumentGuard.RequireString(apiKey, nameof(apiKey));
        ArgumentNullException.ThrowIfNull(handler);
        ArgumentNullException.ThrowIfNull(timeProvider);

        var resolved = SnapshotOptions(options);
        _apiKey = apiKey;
        _jsonOptions = JsonSupport.CreateOptions();
        _http = new HttpClient(handler, disposeHandler)
        {
            BaseAddress = new Uri(resolved.BaseUrl.TrimEnd('/') + "/"),
            Timeout = resolved.Timeout,
        };
        _timeProvider = timeProvider;
        if (resolved.MaxRequestsPerMinute is int max)
        {
            _gate = new RateLimitGate(max, timeProvider);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _gate?.Dispose();
        _http.Dispose();
    }

    #region private
    private readonly string _apiKey;
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly RateLimitGate? _gate;
    private readonly TimeProvider _timeProvider;
    private bool _disposed;

    private static EodhdClientOptions SnapshotOptions(EodhdClientOptions? options)
    {
        var source = options ?? new EodhdClientOptions();
        if (string.IsNullOrWhiteSpace(source.BaseUrl) || !Uri.TryCreate(source.BaseUrl, UriKind.Absolute, out _))
        {
            throw new ArgumentException("BaseUrl must be a valid absolute URI.", nameof(options));
        }

        if (source.Timeout <= TimeSpan.Zero && source.Timeout != Timeout.InfiniteTimeSpan)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "Timeout must be greater than zero or infinite.");
        }

        if (source.MaxRequestsPerMinute is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "MaxRequestsPerMinute must be greater than zero.");
        }

        return new EodhdClientOptions
        {
            BaseUrl = source.BaseUrl,
            Timeout = source.Timeout,
            MaxRequestsPerMinute = source.MaxRequestsPerMinute,
        };
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }

    private async Task<Result<string>> SendAsJsonAsync(string relativePath, CancellationToken cancellationToken)
    {
        var raw = await SendCoreAsync(relativePath, cancellationToken).ConfigureAwait(false);
        if (raw.IsFailure)
        {
            return Result<string>.Fail(raw.Error!, raw.HttpStatusCode);
        }

        return Result<string>.Ok(raw.Value.Body, raw.Value.Status);
    }

    private async Task<Result<string>> SendAsJsonAsync(Uri absoluteUri, CancellationToken cancellationToken)
    {
        var raw = await SendCoreAsync(absoluteUri, cancellationToken).ConfigureAwait(false);
        if (raw.IsFailure)
        {
            return Result<string>.Fail(raw.Error!, raw.HttpStatusCode);
        }

        return Result<string>.Ok(raw.Value.Body, raw.Value.Status);
    }

    private async Task<Result<T>> SendAsync<T>(string relativePath, Func<string, int, Result<T>> parse, CancellationToken cancellationToken)
    {
        var raw = await SendCoreAsync(relativePath, cancellationToken).ConfigureAwait(false);
        return ParseTyped(raw, parse);
    }

    private async Task<Result<T>> SendAsync<T>(Uri absoluteUri, Func<string, int, Result<T>> parse, CancellationToken cancellationToken)
    {
        var raw = await SendCoreAsync(absoluteUri, cancellationToken).ConfigureAwait(false);
        return ParseTyped(raw, parse);
    }

    private Result<T> ParseTyped<T>((string Body, int Status) payload, Func<string, int, Result<T>> parse)
    {
        try
        {
            if (IsEmptyOrJsonNull(payload.Body))
            {
                return Result<T>.Fail("Empty response body", payload.Status);
            }

            return parse(payload.Body, payload.Status);
        }
        catch (JsonException ex)
        {
            return Result<T>.Fail(Sanitize(ex.Message), null);
        }
    }

    private Result<T> ParseTyped<T>(Result<(string Body, int Status)> raw, Func<string, int, Result<T>> parse)
    {
        if (raw.IsFailure)
        {
            return Result<T>.Fail(raw.Error!, raw.HttpStatusCode);
        }

        return ParseTyped(raw.Value, parse);
    }

    private async Task<Result<IReadOnlyList<T>>> SendPagedAsync<T>(
        string firstPath,
        Func<string, int, Result<IReadOnlyList<T>>> parsePage,
        CancellationToken cancellationToken)
    {
        var collected = new List<T>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        Uri? nextUri = new Uri(_http.BaseAddress!, firstPath);
        var first = true;
        int lastStatus = 200;

        while (nextUri is not null)
        {
            var normalized = Pagination.Normalize(nextUri);
            if (!seen.Add(normalized))
            {
                return Result<IReadOnlyList<T>>.Fail("Pagination loop detected", null);
            }

            Result<(string Body, int Status)> raw;
            if (first)
            {
                raw = await SendCoreAsync(firstPath, cancellationToken).ConfigureAwait(false);
                first = false;
            }
            else
            {
                raw = await SendCoreAsync(nextUri, cancellationToken).ConfigureAwait(false);
            }

            if (raw.IsFailure)
            {
                return Result<IReadOnlyList<T>>.Fail(raw.Error!, raw.HttpStatusCode);
            }

            lastStatus = raw.Value.Status;
            if (IsEmptyOrJsonNull(raw.Value.Body))
            {
                return Result<IReadOnlyList<T>>.Fail("Empty response body", lastStatus);
            }

            Result<IReadOnlyList<T>> page;
            try
            {
                page = parsePage(raw.Value.Body, lastStatus);
            }
            catch (JsonException ex)
            {
                return Result<IReadOnlyList<T>>.Fail(Sanitize(ex.Message), null);
            }

            if (page.IsFailure)
            {
                return page;
            }

            collected.AddRange(page.Value!);

            var next = ResponseParsers.ReadNextLink(raw.Value.Body);
            if (next is null)
            {
                nextUri = null;
                continue;
            }

            if (!Pagination.TryResolveNext(_http.BaseAddress!, next, out var resolved, out var error))
            {
                return Result<IReadOnlyList<T>>.Fail(error!, null);
            }

            nextUri = resolved;
        }

        return Result<IReadOnlyList<T>>.Ok(collected, lastStatus);
    }

    private async Task<Result<(string Body, int Status)>> SendCoreAsync(string relativePath, CancellationToken cancellationToken)
    {
        ThrowIfDisposed();
        using var request = new HttpRequestMessage(HttpMethod.Get, relativePath);
        return await SendCoreAsync(request, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Result<(string Body, int Status)>> SendCoreAsync(Uri absoluteUri, CancellationToken cancellationToken)
    {
        ThrowIfDisposed();
        using var request = new HttpRequestMessage(HttpMethod.Get, absoluteUri);
        return await SendCoreAsync(request, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Result<(string Body, int Status)>> SendCoreAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            if (_gate is not null)
            {
                await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
            }

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            using var response = await _http.SendAsync(request, cancellationToken).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            var status = (int)response.StatusCode;
            if (response.IsSuccessStatusCode)
            {
                return Result<(string Body, int Status)>.Ok((body, status), status);
            }

            return Result<(string Body, int Status)>.Fail(MapError(status, body, response.ReasonPhrase), status);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (ObjectDisposedException)
        {
            throw;
        }
        catch (TaskCanceledException)
        {
            return Result<(string Body, int Status)>.Fail("Request timed out", null);
        }
        catch (HttpRequestException ex)
        {
            return Result<(string Body, int Status)>.Fail(Sanitize(ex.Message), null);
        }
    }

    private string MapError(int status, string body, string? reasonPhrase)
    {
        return status switch
        {
            401 => "Invalid API key",
            404 => "Not found",
            429 => "Rate limit exceeded",
            _ => Sanitize(string.IsNullOrWhiteSpace(body) ? reasonPhrase ?? "Error" : body),
        };
    }

    private string Sanitize(string message)
    {
        if (string.IsNullOrEmpty(message) || string.IsNullOrEmpty(_apiKey))
        {
            return message;
        }

        return message.Replace(_apiKey, "***", StringComparison.Ordinal);
    }

    private static bool IsEmptyOrJsonNull(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return true;
        }

        return body.Trim() == "null";
    }

    private static string PeriodWire(Enums.EodPeriod period)
    {
        return period switch
        {
            Enums.EodPeriod.Daily => "d",
            Enums.EodPeriod.Weekly => "w",
            Enums.EodPeriod.Monthly => "m",
            _ => throw new ArgumentException("Value is not a defined EOD period.", nameof(period)),
        };
    }

    private static string IntervalWire(Enums.IntradayInterval interval)
    {
        return interval switch
        {
            Enums.IntradayInterval.OneMinute => "1m",
            Enums.IntradayInterval.FiveMinutes => "5m",
            Enums.IntradayInterval.OneHour => "1h",
            _ => throw new ArgumentException("Value is not a defined intraday interval.", nameof(interval)),
        };
    }

    private static string TechnicalWire(Enums.TechnicalFunction function)
    {
        return function switch
        {
            Enums.TechnicalFunction.Sma => "sma",
            Enums.TechnicalFunction.Ema => "ema",
            Enums.TechnicalFunction.Rsi => "rsi",
            Enums.TechnicalFunction.Macd => "macd",
            Enums.TechnicalFunction.BollingerBands => "bbands",
            _ => throw new ArgumentException("Value is not a defined technical function.", nameof(function)),
        };
    }

    private static string CommodityWire(Enums.CommodityInterval interval)
    {
        return interval switch
        {
            Enums.CommodityInterval.Daily => "daily",
            Enums.CommodityInterval.Weekly => "weekly",
            Enums.CommodityInterval.Monthly => "monthly",
            Enums.CommodityInterval.Quarterly => "quarterly",
            Enums.CommodityInterval.Annual => "annual",
            _ => throw new ArgumentException("Value is not a defined commodity interval.", nameof(interval)),
        };
    }

    private static string TreasuryPath(Enums.TreasuryRateSeries series)
    {
        return series switch
        {
            Enums.TreasuryRateSeries.BillRates => "ust/bill-rates",
            Enums.TreasuryRateSeries.YieldCurve => "ust/yield-rates",
            Enums.TreasuryRateSeries.LongTermRates => "ust/long-term-rates",
            Enums.TreasuryRateSeries.RealYieldCurve => "ust/real-yield-rates",
            _ => throw new ArgumentException("Value is not a defined treasury rate series.", nameof(series)),
        };
    }
    #endregion
}
