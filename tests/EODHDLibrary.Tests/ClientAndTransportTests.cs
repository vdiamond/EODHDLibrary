using System.Net;
using System.Reflection;
using EODHDLibrary.Enums;
using EODHDLibrary.Helpers;
using EODHDLibrary.Models;

namespace EODHDLibrary.Tests;

public sealed class ClientAndTransportTests
{
    [Fact]
    public void T1_DefaultOptionsAndInvalidApiKey()
    {
        var options = new EodhdClientOptions();
        Assert.Equal("https://eodhd.com/api", options.BaseUrl);
        Assert.Equal(TimeSpan.FromSeconds(30), options.Timeout);
        Assert.Null(options.MaxRequestsPerMinute);

        Assert.Throws<ArgumentNullException>(() => new EodhdClient(null!));
        Assert.Throws<ArgumentException>(() => new EodhdClient("   "));
        Assert.Throws<ArgumentException>(() => new EodhdClient("key", new EodhdClientOptions { BaseUrl = " " }));
        Assert.Throws<ArgumentException>(() => new EodhdClient("key", new EodhdClientOptions { BaseUrl = "not-a-uri" }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new EodhdClient("key", new EodhdClientOptions { Timeout = TimeSpan.Zero }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new EodhdClient("key", new EodhdClientOptions { MaxRequestsPerMinute = 0 }));
    }

    [Fact]
    public async Task T2_HandlerOverloadBaseUrlDisposeAndDisposedCalls()
    {
        var handler = new StubHandler();
        handler.Responder = _ => StubHandler.Json("""[{"date":"2025-01-02","open":1,"high":1,"low":1,"close":1,"adjusted_close":1,"volume":1}]""");

        using (var client = TestClients.Create(handler, disposeHandler: false))
        {
            var result = await client.GetEndOfDayAsync("AAPL.US");
            Assert.True(result.IsSuccess);
            Assert.Equal("https://eodhd.com/api/eod/AAPL.US?fmt=json&period=d", handler.LastRequest.Uri.ToString());
            client.Dispose();
            client.Dispose();
            await Assert.ThrowsAsync<ObjectDisposedException>(() => client.GetEndOfDayAsync("AAPL.US"));
            Assert.Equal(1, handler.CallCount);
        }

        Assert.False(handler.IsDisposed);

        var owned = new StubHandler();
        var disposingClient = TestClients.Create(owned, disposeHandler: true);
        disposingClient.Dispose();
        Assert.True(owned.IsDisposed);

        var slashHandler = new StubHandler();
        slashHandler.Responder = _ => StubHandler.Json("[]");
        using var slashClient = TestClients.Create(slashHandler, new EodhdClientOptions { BaseUrl = "https://eodhd.com/api/" });
        await slashClient.GetEndOfDayAsync("AAPL.US");
        Assert.Equal("https://eodhd.com/api/eod/AAPL.US?fmt=json&period=d", slashHandler.LastRequest.Uri.ToString());

        var custom = new StubHandler();
        custom.Responder = _ => StubHandler.Json("[]");
        using var customClient = TestClients.Create(custom, new EodhdClientOptions { BaseUrl = "https://example.test/api", Timeout = TimeSpan.FromSeconds(5) });
        await customClient.GetUserInfoAsJsonAsync();
        Assert.StartsWith("https://example.test/api/user", custom.LastRequest.Uri.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task T3_BearerHeaderAndKeyNeverInUrlOrErrors()
    {
        var handler = new StubHandler();
        handler.Responder = request =>
        {
            Assert.DoesNotContain("api_token", request.RequestUri!.ToString(), StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(TestClients.ApiKey, request.RequestUri.ToString(), StringComparison.Ordinal);
            return StubHandler.Text("denied " + TestClients.ApiKey, HttpStatusCode.Unauthorized);
        };

        using var client = TestClients.Create(handler);
        foreach (var call in AllPublicCalls(client))
        {
            handler.Requests.Clear();
            var result = await call();
            Assert.True(result.IsFailure);
            Assert.Equal("Invalid API key", result.Error);
            Assert.DoesNotContain(TestClients.ApiKey, result.Error, StringComparison.Ordinal);
            Assert.Single(handler.Requests);
            Assert.Equal("Bearer", handler.LastRequest.Scheme);
            Assert.Equal(TestClients.ApiKey, handler.LastRequest.Parameter);
        }
    }

    [Fact]
    public async Task T4_StatusMappingAndEmptyBodies()
    {
        await AssertStatus(HttpStatusCode.OK, """[{"date":"2025-01-02","open":1,"high":1,"low":1,"close":1,"adjusted_close":1,"volume":1}]""", true, null, 200);
        await AssertStatus(HttpStatusCode.Unauthorized, "nope", false, "Invalid API key", 401);
        await AssertStatus(HttpStatusCode.NotFound, "missing", false, "Not found", 404);
        await AssertStatus((HttpStatusCode)429, "slow", false, "Rate limit exceeded", 429);
        await AssertStatus((HttpStatusCode)402, "quota", false, "quota", 402);
        await AssertStatus(HttpStatusCode.Forbidden, "", false, "Forbidden", 403);
        await AssertStatus((HttpStatusCode)422, "bad", false, "bad", 422);
        await AssertStatus(HttpStatusCode.InternalServerError, "", false, "InternalServerError", 500);

        var empty = new StubHandler { Responder = _ => StubHandler.Json("") };
        using var emptyClient = TestClients.Create(empty);
        var typedEmpty = await emptyClient.GetEndOfDayAsync("AAPL.US");
        Assert.Equal("Empty response body", typedEmpty.Error);
        Assert.Equal(200, typedEmpty.HttpStatusCode);
        var rawEmpty = await emptyClient.GetEndOfDayAsJsonAsync("AAPL.US");
        Assert.True(rawEmpty.IsSuccess);
        Assert.Equal("", rawEmpty.Value);

        var nullBody = new StubHandler { Responder = _ => StubHandler.Json("null") };
        using var nullClient = TestClients.Create(nullBody);
        var typedNull = await nullClient.GetEndOfDayAsync("AAPL.US");
        Assert.Equal("Empty response body", typedNull.Error);
        var rawNull = await nullClient.GetEndOfDayAsJsonAsync("AAPL.US");
        Assert.True(rawNull.IsSuccess);
        Assert.Equal("null", rawNull.Value);
    }

    [Fact]
    public async Task T5_RawJsonVerbatimAndSharedErrors()
    {
        const string payload = """[{"date":"2025-01-02","open":1}]""";
        var handler = new StubHandler { Responder = _ => StubHandler.Json(payload) };
        using var client = TestClients.Create(handler);
        var raw = await client.GetEndOfDayAsJsonAsync("AAPL.US");
        Assert.True(raw.IsSuccess);
        Assert.Equal(payload, raw.Value);

        handler.Responder = _ => StubHandler.Text("x", HttpStatusCode.NotFound);
        var failed = await client.GetEndOfDayAsJsonAsync("AAPL.US");
        Assert.Equal("Not found", failed.Error);
        Assert.Equal(404, failed.HttpStatusCode);
    }

    [Fact]
    public async Task T6_RateLimitGateFifoCancelDisposeAndNoRetry()
    {
        var unlimited = new StubHandler { Responder = _ => StubHandler.Json("[]") };
        using (var client = TestClients.Create(unlimited))
        {
            await Task.WhenAll(client.GetExchangesAsync(), client.GetExchangesAsync(), client.GetExchangesAsync());
            Assert.Equal(3, unlimited.CallCount);
        }

        var clock = new ManualTimeProvider();
        var handler = new StubHandler { Responder = _ => StubHandler.Json("[]") };
        using var gated = TestClients.Create(handler, new EodhdClientOptions { MaxRequestsPerMinute = 2 }, timeProvider: clock);
        var first = gated.GetExchangesAsync();
        var second = gated.GetExchangesAsync();
        await Task.WhenAll(first, second);
        Assert.Equal(2, handler.CallCount);

        var third = gated.GetExchangesAsync();
        await TestClients.WaitUntilAsync(() => !third.IsCompleted);
        Assert.Equal(2, handler.CallCount);
        clock.Advance(TimeSpan.FromSeconds(59));
        await Task.Delay(20);
        Assert.False(third.IsCompleted);
        clock.Advance(TimeSpan.FromSeconds(1));
        await third;
        Assert.Equal(3, handler.CallCount);

        var fifoClock = new ManualTimeProvider();
        var fifoHandler = new StubHandler { Responder = _ => StubHandler.Json("[]") };
        using var fifo = TestClients.Create(fifoHandler, new EodhdClientOptions { MaxRequestsPerMinute = 1 }, timeProvider: fifoClock);
        await fifo.GetExchangesAsync();
        var order = new List<int>();
        var w1 = fifo.GetUserInfoAsJsonAsync().ContinueWith(_ => order.Add(1));
        await TestClients.WaitUntilAsync(() => fifoHandler.CallCount == 1);
        var w2 = fifo.GetExchangesAsJsonAsync().ContinueWith(_ => order.Add(2));
        await Task.Delay(20);
        fifoClock.Advance(TimeSpan.FromSeconds(60));
        await w1;
        fifoClock.Advance(TimeSpan.FromSeconds(60));
        await w2;
        Assert.Equal([1, 2], order);

        var cancelClock = new ManualTimeProvider();
        var cancelHandler = new StubHandler { Responder = _ => StubHandler.Json("[]") };
        using var cancelClient = TestClients.Create(cancelHandler, new EodhdClientOptions { MaxRequestsPerMinute = 1 }, timeProvider: cancelClock);
        await cancelClient.GetExchangesAsync();
        using var cts = new CancellationTokenSource();
        var cancelled = cancelClient.GetExchangesAsync(cancellationToken: cts.Token);
        var later = cancelClient.GetUserInfoAsync();
        await TestClients.WaitUntilAsync(() => !cancelled.IsCompleted && !later.IsCompleted);
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => cancelled);
        Assert.Equal(1, cancelHandler.CallCount);
        cancelClock.Advance(TimeSpan.FromSeconds(60));
        await later;
        Assert.Equal(2, cancelHandler.CallCount);

        var disposeClock = new ManualTimeProvider();
        var disposeHandler = new StubHandler { Responder = _ => StubHandler.Json("[]") };
        var disposeClient = TestClients.Create(disposeHandler, new EodhdClientOptions { MaxRequestsPerMinute = 1 }, timeProvider: disposeClock);
        await disposeClient.GetExchangesAsync();
        var waiting = disposeClient.GetExchangesAsync();
        await TestClients.WaitUntilAsync(() => !waiting.IsCompleted);
        disposeClient.Dispose();
        await Assert.ThrowsAsync<ObjectDisposedException>(() => waiting);
        Assert.Equal(1, disposeHandler.CallCount);

        var retryHandler = new StubHandler { Responder = _ => StubHandler.Text("no", (HttpStatusCode)429) };
        using var retryClient = TestClients.Create(retryHandler);
        var limited = await retryClient.GetExchangesAsync();
        Assert.Equal("Rate limit exceeded", limited.Error);
        Assert.Equal(1, retryHandler.CallCount);
    }

    [Fact]
    public async Task T19_ValidationAndRuntimeFailures()
    {
        var handler = new StubHandler { Responder = _ => StubHandler.Json("[]") };
        using var client = TestClients.Create(handler);
        await Assert.ThrowsAsync<ArgumentNullException>(() => client.GetEndOfDayAsync(null!));
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetEndOfDayAsync(""));
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetEndOfDayAsync("AAPL.US", new DateOnly(2025, 2, 1), new DateOnly(2025, 1, 1)));
        Assert.Equal(0, handler.CallCount);

        handler.AsyncResponder = (_, _) => throw new HttpRequestException("network down");
        var network = await client.GetEndOfDayAsync("AAPL.US");
        Assert.True(network.IsFailure);
        Assert.Null(network.HttpStatusCode);
        Assert.Contains("network down", network.Error, StringComparison.Ordinal);

        var timeoutHandler = new StubHandler
        {
            AsyncResponder = async (_, ct) =>
            {
                await Task.Delay(Timeout.Infinite, ct).ConfigureAwait(false);
                return StubHandler.Json("[]");
            },
        };
        using var timeoutClient = TestClients.Create(timeoutHandler, new EodhdClientOptions { Timeout = TimeSpan.FromMilliseconds(50) });
        var timeout = await timeoutClient.GetEndOfDayAsync("AAPL.US");
        Assert.Equal("Request timed out", timeout.Error);
        Assert.Null(timeout.HttpStatusCode);

        handler.AsyncResponder = null;
        handler.Responder = _ => StubHandler.Json("{not-json");
        var json = await client.GetEndOfDayAsync("AAPL.US");
        Assert.True(json.IsFailure);
        Assert.Null(json.HttpStatusCode);
    }

    [Fact]
    public async Task T20_CallerCancellationPropagates()
    {
        var handler = new StubHandler
        {
            AsyncResponder = async (_, ct) =>
            {
                await Task.Delay(Timeout.Infinite, ct).ConfigureAwait(false);
                return StubHandler.Json("[]");
            },
        };
        using var client = TestClients.Create(handler);
        using var cts = new CancellationTokenSource();
        var task = client.GetEndOfDayAsync("AAPL.US", cancellationToken: cts.Token);
        await TestClients.WaitUntilAsync(() => handler.CallCount == 1);
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
    }

    [Fact]
    public async Task T21_ConcurrentCallsKeepBearerHeader()
    {
        var handler = new StubHandler { Responder = _ => StubHandler.Json("[]") };
        using var client = TestClients.Create(handler);
        var tasks = Enumerable.Range(0, 20).Select(_ => client.GetExchangesAsync()).ToArray();
        var results = await Task.WhenAll(tasks);
        Assert.All(results, result => Assert.True(result.IsSuccess));
        Assert.Equal(20, handler.CallCount);
        Assert.All(handler.Requests, request =>
        {
            Assert.Equal("Bearer", request.Scheme);
            Assert.Equal(TestClients.ApiKey, request.Parameter);
        });
    }

    [Fact]
    public void T22_TargetFrameworkNamespaceAndZeroPackages()
    {
        var repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        var csproj = File.ReadAllText(Path.Combine(repoRoot, "src", "EODHDLibrary", "EODHDLibrary.csproj"));
        Assert.Contains("<TargetFramework>net10.0</TargetFramework>", File.ReadAllText(Path.Combine(repoRoot, "Directory.Build.props")), StringComparison.Ordinal);
        Assert.Contains("<RootNamespace>EODHDLibrary</RootNamespace>", csproj, StringComparison.Ordinal);
        Assert.Contains("<AssemblyName>EODHDLibrary</AssemblyName>", csproj, StringComparison.Ordinal);
        Assert.DoesNotContain("PackageReference", csproj, StringComparison.Ordinal);
        Assert.Equal("EODHDLibrary", typeof(EodhdClient).Assembly.GetName().Name);
        Assert.Equal("net10.0", typeof(EodhdClient).Assembly.GetCustomAttribute<System.Runtime.Versioning.TargetFrameworkAttribute>()?.FrameworkName.Contains("Version=v10.0") == true ? "net10.0" : "other");
    }

    [Fact]
    public void T23_XmlDocumentationIsGenerated()
    {
        var xml = Path.Combine(AppContext.BaseDirectory, "EODHDLibrary.xml");
        if (!File.Exists(xml))
        {
            xml = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src", "EODHDLibrary", "bin", "Debug", "net10.0", "EODHDLibrary.xml"));
            if (!File.Exists(xml))
            {
                xml = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "EODHDLibrary.xml"));
            }
        }

        Assert.True(File.Exists(xml), "XML documentation file was not generated.");
        var text = File.ReadAllText(xml);
        Assert.Contains("EodhdClient", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task T26_AllRawMethodsMatchTypedSignaturesAndReturnVerbatim()
    {
        var typed = typeof(EodhdClient).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => method.Name.EndsWith("Async", StringComparison.Ordinal) && !method.Name.EndsWith("AsJsonAsync", StringComparison.Ordinal))
            .ToDictionary(method => method.Name, StringComparer.Ordinal);
        var raw = typeof(EodhdClient).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => method.Name.EndsWith("AsJsonAsync", StringComparison.Ordinal))
            .ToDictionary(method => method.Name, StringComparer.Ordinal);
        Assert.Equal(32, typed.Count);
        Assert.Equal(32, raw.Count);

        var offsetPairs = new HashSet<string>(StringComparer.Ordinal)
        {
            "GetPolicyRatesAsync",
            "GetReferenceRatesAsync",
            "GetUpcomingDividendsAsync",
            "GetCongressionalTradesAsync",
            "GetCommodityPricesAsync",
            "GetTreasuryRatesAsync",
        };

        foreach (var pair in typed)
        {
            var rawName = pair.Key.Replace("Async", "AsJsonAsync", StringComparison.Ordinal);
            Assert.True(raw.ContainsKey(rawName), rawName);
            var typedParams = pair.Value.GetParameters();
            var rawParams = raw[rawName].GetParameters();
            if (offsetPairs.Contains(pair.Key))
            {
                Assert.Equal(typedParams.Length + 1, rawParams.Length);
                Assert.Contains(rawParams, parameter => parameter.Name == "offset");
                Assert.DoesNotContain(typedParams, parameter => parameter.Name == "offset");
            }
            else
            {
                Assert.Equal(typedParams.Select(p => p.Name), rawParams.Select(p => p.Name));
            }
        }

        const string payload = """{"ok":true}""";
        var handler = new StubHandler { Responder = _ => StubHandler.Json(payload) };
        using var client = TestClients.Create(handler);
        foreach (var call in AllRawCalls(client))
        {
            var result = await call();
            Assert.True(result.IsSuccess, result.Error);
            Assert.Equal(payload, result.Value);
        }
    }

    #region private
    private static async Task AssertStatus(HttpStatusCode status, string body, bool success, string? error, int code)
    {
        var handler = new StubHandler { Responder = _ => StubHandler.Text(body, status, status.ToString()) };
        using var client = TestClients.Create(handler);
        var result = await client.GetEndOfDayAsync("AAPL.US");
        Assert.Equal(success, result.IsSuccess);
        Assert.Equal(error, result.Error);
        Assert.Equal(code, result.HttpStatusCode);
        if (status == (HttpStatusCode)429)
        {
            Assert.Equal(1, handler.CallCount);
        }
    }

    private static IEnumerable<Func<Task<ResultSnapshot>>> AllPublicCalls(EodhdClient client)
    {
        foreach (var call in AllTypedCalls(client))
        {
            yield return call;
        }

        foreach (var call in AllRawCalls(client))
        {
            yield return async () =>
            {
                var result = await call().ConfigureAwait(false);
                return new ResultSnapshot(result.IsSuccess, result.IsFailure, result.Error);
            };
        }
    }

    private static IEnumerable<Func<Task<ResultSnapshot>>> AllTypedCalls(EodhdClient client)
    {
        yield return async () => Snapshot(await client.GetEndOfDayAsync("AAPL.US").ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetIntradayAsync("AAPL.US", IntradayInterval.OneMinute).ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetLiveQuoteAsync("AAPL.US").ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetLiveQuotesAsync(["AAPL.US"]).ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetExtendedQuotesAsync(["AAPL.US"]).ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetTicksAsync("AAPL", 1, 2).ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetDividendsAsync("AAPL.US").ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetSplitsAsync("AAPL.US").ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetFundamentalsAsync("AAPL.US").ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetUpcomingEarningsAsync().ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetUpcomingIposAsync().ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetNewsAsync().ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetSentimentsAsync("AAPL.US").ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetTechnicalAsync("AAPL.US", TechnicalFunction.Sma).ConfigureAwait(false));
        yield return async () => Snapshot(await client.ScreenAsync().ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetEtfHoldingsAsync("VTI").ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetMacroIndicatorAsync("USA", "gdp_growth_annual").ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetExchangesAsync().ConfigureAwait(false));
        yield return async () => Snapshot(await client.SearchAsync("Apple").ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetUserInfoAsync().ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetPolicyRatesAsync().ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetReferenceRatesAsync().ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetFundingStressSpreadsAsync().ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetUpcomingDividendsAsync("AAPL.US").ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetUpcomingSplitsAsync().ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetEarningsTrendsAsync(["AAPL.US"]).ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetCongressionalTradesAsync().ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetCommodityPricesAsync("WTI").ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetTreasuryRatesAsync(TreasuryRateSeries.YieldCurve).ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetEconomicEventsAsync().ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetExchangeSymbolsAsync("US").ConfigureAwait(false));
        yield return async () => Snapshot(await client.GetExchangeDetailsAsync("US").ConfigureAwait(false));
    }

    private static IEnumerable<Func<Task<Result<string>>>> AllRawCalls(EodhdClient client)
    {
        yield return () => client.GetEndOfDayAsJsonAsync("AAPL.US");
        yield return () => client.GetIntradayAsJsonAsync("AAPL.US", IntradayInterval.OneMinute);
        yield return () => client.GetLiveQuoteAsJsonAsync("AAPL.US");
        yield return () => client.GetLiveQuotesAsJsonAsync(["AAPL.US"]);
        yield return () => client.GetExtendedQuotesAsJsonAsync(["AAPL.US"]);
        yield return () => client.GetTicksAsJsonAsync("AAPL", 1, 2);
        yield return () => client.GetDividendsAsJsonAsync("AAPL.US");
        yield return () => client.GetSplitsAsJsonAsync("AAPL.US");
        yield return () => client.GetFundamentalsAsJsonAsync("AAPL.US");
        yield return () => client.GetUpcomingEarningsAsJsonAsync();
        yield return () => client.GetUpcomingIposAsJsonAsync();
        yield return () => client.GetNewsAsJsonAsync();
        yield return () => client.GetSentimentsAsJsonAsync("AAPL.US");
        yield return () => client.GetTechnicalAsJsonAsync("AAPL.US", TechnicalFunction.Sma);
        yield return () => client.ScreenAsJsonAsync();
        yield return () => client.GetEtfHoldingsAsJsonAsync("VTI");
        yield return () => client.GetMacroIndicatorAsJsonAsync("USA", "gdp_growth_annual");
        yield return () => client.GetExchangesAsJsonAsync();
        yield return () => client.SearchAsJsonAsync("Apple");
        yield return () => client.GetUserInfoAsJsonAsync();
        yield return () => client.GetPolicyRatesAsJsonAsync();
        yield return () => client.GetReferenceRatesAsJsonAsync();
        yield return () => client.GetFundingStressSpreadsAsJsonAsync();
        yield return () => client.GetUpcomingDividendsAsJsonAsync("AAPL.US");
        yield return () => client.GetUpcomingSplitsAsJsonAsync();
        yield return () => client.GetEarningsTrendsAsJsonAsync(["AAPL.US"]);
        yield return () => client.GetCongressionalTradesAsJsonAsync();
        yield return () => client.GetCommodityPricesAsJsonAsync("WTI");
        yield return () => client.GetTreasuryRatesAsJsonAsync(TreasuryRateSeries.YieldCurve);
        yield return () => client.GetEconomicEventsAsJsonAsync();
        yield return () => client.GetExchangeSymbolsAsJsonAsync("US");
        yield return () => client.GetExchangeDetailsAsJsonAsync("US");
    }

    private static ResultSnapshot Snapshot<T>(Result<T> result)
    {
        return new ResultSnapshot(result.IsSuccess, result.IsFailure, result.Error);
    }

    private readonly record struct ResultSnapshot(bool IsSuccess, bool IsFailure, string? Error);
    #endregion
}
