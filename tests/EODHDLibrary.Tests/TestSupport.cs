using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace EODHDLibrary.Tests;

internal sealed class StubHandler : HttpMessageHandler
{
    public List<RecordedRequest> Requests { get; } = [];

    public Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>? AsyncResponder { get; set; }

    public Func<HttpRequestMessage, HttpResponseMessage>? Responder { get; set; }

    public bool IsDisposed { get; private set; }

    public int CallCount => Requests.Count;

    public RecordedRequest LastRequest => Requests[^1];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var recorded = new RecordedRequest(
            request.RequestUri!,
            request.Headers.Authorization?.ToString(),
            request.Headers.Authorization?.Scheme,
            request.Headers.Authorization?.Parameter);
        lock (Requests)
        {
            Requests.Add(recorded);
        }

        if (AsyncResponder is not null)
        {
            return await AsyncResponder(request, cancellationToken).ConfigureAwait(false);
        }

        if (Responder is not null)
        {
            return Responder(request);
        }

        return Json(DefaultBody(request.RequestUri!));
    }

    protected override void Dispose(bool disposing)
    {
        IsDisposed = true;
        base.Dispose(disposing);
    }

    public static HttpResponseMessage Json(string body, HttpStatusCode status = HttpStatusCode.OK)
    {
        return new HttpResponseMessage(status)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
            ReasonPhrase = status.ToString(),
        };
    }

    public static HttpResponseMessage Text(string body, HttpStatusCode status, string? reason = null)
    {
        return new HttpResponseMessage(status)
        {
            Content = new StringContent(body, Encoding.UTF8, "text/plain"),
            ReasonPhrase = reason,
        };
    }

    private static string DefaultBody(Uri uri)
    {
        var path = uri.AbsolutePath;
        if (path.Contains("/real-time/", StringComparison.Ordinal) && uri.Query.Contains("s=", StringComparison.Ordinal))
        {
            return """[{"code":"AAPL.US","close":1},{"code":"MSFT.US","close":2}]""";
        }

        if (path.Contains("/real-time/", StringComparison.Ordinal))
        {
            return """{"code":"AAPL.US","close":1}""";
        }

        if (path.Contains("/us-quote-delayed", StringComparison.Ordinal))
        {
            return """{"meta":{},"data":{"AAPL.US":{"symbol":"AAPL.US","lastTradePrice":1}},"links":{}}""";
        }

        if (path.Contains("/ticks", StringComparison.Ordinal))
        {
            return """{"ts":[],"price":[],"shares":[],"ex":[]}""";
        }

        if (path.Contains("/fundamentals/", StringComparison.Ordinal))
        {
            return """{"General":{"Code":"AAPL"}}""";
        }

        if (path.Contains("/calendar/earnings", StringComparison.Ordinal))
        {
            return """{"earnings":[]}""";
        }

        if (path.Contains("/calendar/ipos", StringComparison.Ordinal))
        {
            return """{"ipos":[]}""";
        }

        if (path.Contains("/calendar/splits", StringComparison.Ordinal))
        {
            return """{"splits":[]}""";
        }

        if (path.Contains("/calendar/trends", StringComparison.Ordinal))
        {
            return """{"trends":[]}""";
        }

        if (path.Contains("/sentiments", StringComparison.Ordinal))
        {
            return """{"AAPL.US":[]}""";
        }

        if (path.Contains("/screener", StringComparison.Ordinal))
        {
            return """{"data":[]}""";
        }

        if (path.Contains("/etf/holdings/", StringComparison.Ordinal))
        {
            return """{"data":{"Holdings":{}}}""";
        }

        if (path.Contains("/user", StringComparison.Ordinal))
        {
            return """{"name":"Demo","apiRequests":1,"dailyRateLimit":10}""";
        }

        if (path.Contains("/exchange-details/", StringComparison.Ordinal))
        {
            return """{"Code":"US","Name":"USA","ExchangeHolidays":{},"ExchangeEarlyCloseDays":{}}""";
        }

        if (path.Contains("/rates/", StringComparison.Ordinal)
            || path.Contains("/spreads/", StringComparison.Ordinal)
            || path.Contains("/calendar/dividends", StringComparison.Ordinal)
            || path.Contains("/congressional-trades", StringComparison.Ordinal)
            || path.Contains("/commodities/", StringComparison.Ordinal)
            || path.Contains("/ust/", StringComparison.Ordinal))
        {
            return """{"data":[],"meta":{},"links":{"next":null}}""";
        }

        return "[]";
    }
}

internal sealed record RecordedRequest(Uri Uri, string? Authorization, string? Scheme, string? Parameter);

internal sealed class ManualTimeProvider : TimeProvider
{
    public ManualTimeProvider()
        : this(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero))
    {
    }

    public ManualTimeProvider(DateTimeOffset start)
    {
        _utcNow = start;
    }

    public override DateTimeOffset GetUtcNow()
    {
        lock (_sync)
        {
            return _utcNow;
        }
    }

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        var timer = new ManualTimer(this, callback, state);
        timer.Change(dueTime, period);
        return timer;
    }

    public void Advance(TimeSpan delta)
    {
        List<ManualTimer> due;
        lock (_sync)
        {
            _utcNow += delta;
            due = [.. _timers.Where(timer => timer.IsDue(_utcNow))];
        }

        foreach (var timer in due)
        {
            timer.Fire();
        }
    }

    internal void Add(ManualTimer timer)
    {
        lock (_sync)
        {
            _timers.Add(timer);
        }
    }

    internal void Remove(ManualTimer timer)
    {
        lock (_sync)
        {
            _timers.Remove(timer);
        }
    }

    #region private
    private readonly object _sync = new();
    private readonly List<ManualTimer> _timers = [];
    private DateTimeOffset _utcNow;
    #endregion
}

internal sealed class ManualTimer : ITimer
{
    public ManualTimer(ManualTimeProvider provider, TimerCallback callback, object? state)
    {
        _provider = provider;
        _callback = callback;
        _state = state;
        _provider.Add(this);
    }

    public bool Change(TimeSpan dueTime, TimeSpan period)
    {
        lock (_sync)
        {
            _period = period;
            if (dueTime == Timeout.InfiniteTimeSpan)
            {
                _due = null;
                return true;
            }

            _due = _provider.GetUtcNow() + dueTime;
            return true;
        }
    }

    public bool IsDue(DateTimeOffset now)
    {
        lock (_sync)
        {
            return _due is not null && now >= _due;
        }
    }

    public void Fire()
    {
        TimerCallback callback;
        object? state;
        lock (_sync)
        {
            if (_due is null)
            {
                return;
            }

            callback = _callback;
            state = _state;
            if (_period == Timeout.InfiniteTimeSpan || _period <= TimeSpan.Zero)
            {
                _due = null;
            }
            else
            {
                _due = _provider.GetUtcNow() + _period;
            }
        }

        callback(state);
    }

    public void Dispose()
    {
        _provider.Remove(this);
        lock (_sync)
        {
            _due = null;
        }
    }

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }

    #region private
    private readonly ManualTimeProvider _provider;
    private readonly TimerCallback _callback;
    private readonly object? _state;
    private readonly object _sync = new();
    private DateTimeOffset? _due;
    private TimeSpan _period = Timeout.InfiniteTimeSpan;
    #endregion
}

internal static class TestClients
{
    public const string ApiKey = "test-key";

    public static EodhdClient Create(StubHandler handler, EodhdClientOptions? options = null, bool disposeHandler = false, TimeProvider? timeProvider = null)
    {
        return new EodhdClient(ApiKey, handler, options, disposeHandler, timeProvider ?? TimeProvider.System);
    }

    public static async Task WaitUntilAsync(Func<bool> condition, int timeoutMs = 2000)
    {
        var start = Environment.TickCount64;
        while (!condition())
        {
            if (Environment.TickCount64 - start > timeoutMs)
            {
                throw new TimeoutException("Condition was not met.");
            }

            await Task.Delay(10).ConfigureAwait(false);
        }
    }
}
