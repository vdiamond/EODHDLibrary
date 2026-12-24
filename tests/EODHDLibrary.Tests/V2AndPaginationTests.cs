using System.Net;
using EODHDLibrary.Enums;
using EODHDLibrary.Models;

namespace EODHDLibrary.Tests;

public sealed class V2AndPaginationTests
{
    [Fact]
    public async Task T27_RatesAndFundingStress()
    {
        var handler = new StubHandler();
        handler.Responder = request =>
        {
            var path = request.RequestUri!.AbsolutePath;
            if (path.Contains("policy-rates", StringComparison.Ordinal))
            {
                return StubHandler.Json("""{"data":[{"date":"2026-01-01","code":"FEDFUNDS","country":"US","central_bank":"FED","rate":4.5,"source":"FED","source_series_id":"X"}],"meta":{},"links":{"next":null}}""");
            }

            if (path.Contains("reference-rates", StringComparison.Ordinal))
            {
                return StubHandler.Json("""{"data":[{"date":"2026-01-01","code":"SOFR","currency":"USD","rate_type":"overnight","rate":4.3,"source":"NYFED","source_series_id":"SOFR","percentiles":{"p1":4.1,"p25":4.2,"p75":4.4,"p99":4.5},"volume_billion_usd":1000},{"date":"2026-01-02","code":"OTHER","rate":1.1}],"meta":{},"links":[]}""");
            }

            return StubHandler.Json("""{"data":[{"date":"2026-01-01","code":"EFFR_SOFR","value_bps":5.5,"formula":"a-b","leg_a":"EFFR","leg_b":"SOFR","leg_a_rate":4.3,"leg_b_rate":4.25}],"meta":{},"links":[]}""");
        };
        using var client = TestClients.Create(handler);
        var policy = await client.GetPolicyRatesAsync(centralBank: "FED", from: new DateOnly(2026, 1, 1));
        Assert.Contains("rates/policy-rates?fmt=json&filter[central_bank]=FED&filter[from]=2026-01-01", handler.LastRequest.Uri.ToString(), StringComparison.Ordinal);
        Assert.Equal("FED", policy.Value![0].CentralBank);

        var reference = await client.GetReferenceRatesAsync(code: "SOFR");
        Assert.Equal(4.1m, reference.Value![0].Percentiles!.P1);
        Assert.Equal(1000m, reference.Value[0].VolumeBillionUsd);
        Assert.Null(reference.Value[1].Percentiles);

        var spreads = await client.GetFundingStressSpreadsAsync(code: "EFFR_SOFR");
        Assert.Equal(5.5m, spreads.Value![0].ValueBps);
        Assert.Equal("EFFR", spreads.Value[0].LegA);
        Assert.Equal(1, handler.Requests.Count(r => r.Uri.AbsolutePath.Contains("funding-stress", StringComparison.Ordinal)));

        await Assert.ThrowsAsync<ArgumentException>(() => client.GetPolicyRatesAsync(limit: 0));
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetPolicyRatesAsync(limit: 101));
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetPolicyRatesAsJsonAsync(offset: -1));
        await client.GetPolicyRatesAsJsonAsync(limit: 2, offset: 2);
        await client.GetReferenceRatesAsJsonAsync();
        await client.GetFundingStressSpreadsAsJsonAsync();
    }

    [Fact]
    public async Task T28_CalendarDividendsSplitsTrends()
    {
        var handler = new StubHandler();
        handler.Responder = request =>
        {
            var path = request.RequestUri!.AbsolutePath;
            if (path.Contains("dividends", StringComparison.Ordinal))
            {
                return StubHandler.Json("""{"data":[{"date":"2026-11-12","symbol":"AAPL.US"}],"meta":{},"links":{"next":null}}""");
            }

            if (path.Contains("splits", StringComparison.Ordinal))
            {
                return StubHandler.Json("""{"type":"Splits","splits":[{"code":"AAPL.US","split_date":"2026-08-01","optionable":"Y","old_shares":1,"new_shares":4}]}""");
            }

            return StubHandler.Json("""{"trends":[[{"code":"AAPL.US","date":"2028-09-30","period":"+1y","growth":"0.1231"}]]}""");
        };
        using var client = TestClients.Create(handler);
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetUpcomingDividendsAsync());
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetUpcomingDividendsAsync(symbol: "AAPL.US", limit: 0));
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetUpcomingDividendsAsync(symbol: "AAPL.US", limit: 1001));
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetUpcomingDividendsAsJsonAsync(symbol: "AAPL.US", limit: 1001));

        var dividends = await client.GetUpcomingDividendsAsync(symbol: "AAPL.US");
        Assert.Contains("calendar/dividends?fmt=json&filter[symbol]=AAPL.US", handler.LastRequest.Uri.ToString(), StringComparison.Ordinal);
        Assert.Single(dividends.Value!);

        var splits = await client.GetUpcomingSplitsAsync();
        Assert.True(splits.Value![0].IsOptionable);
        Assert.Equal("AAPL.US", splits.Value[0].Symbol);

        var trends = await client.GetEarningsTrendsAsync(["AAPL.US"]);
        Assert.Equal("AAPL.US", trends.Value![0].Symbol);
        Assert.Equal(0.1231m, trends.Value[0].Trend.Growth);

        await client.GetUpcomingDividendsAsJsonAsync(symbol: "AAPL.US", limit: 10, offset: 0);
        await client.GetUpcomingSplitsAsJsonAsync();
        await client.GetEarningsTrendsAsJsonAsync(["AAPL.US"]);
    }

    [Fact]
    public async Task T29_CongressionalTrades()
    {
        var handler = new StubHandler
        {
            Responder = _ => StubHandler.Json(
                """
                {"data":[{"chamber":"senate","member":{"full_name":"Jane Doe","party":"I","state":"CA"},"asset":{"symbol":null},"transaction":{"type":"Purchase","transaction_date":"2026-01-15","disclosure_date":"2026-01-20","amount_range":"$1,001 - $15,000"},"source":{"filing_url":"https://example.test/f"}}],"meta":{},"links":{"next":null}}
                """),
        };
        using var client = TestClients.Create(handler);
        var result = await client.GetCongressionalTradesAsync(chamber: "senate", transactionDateFrom: new DateOnly(2026, 1, 1), limit: 5);
        Assert.Contains("congressional-trades?fmt=json&chamber=senate&transaction_date_from=2026-01-01&page[limit]=5", handler.LastRequest.Uri.ToString(), StringComparison.Ordinal);
        Assert.Null(result.Value![0].Symbol);
        Assert.Equal("Jane Doe", result.Value[0].Representative);
        Assert.Equal(new DateOnly(2026, 1, 15), result.Value[0].TransactionDate);
        Assert.Equal("Purchase", result.Value[0].TransactionType);
        Assert.Equal("$1,001 - $15,000", result.Value[0].AmountRange);
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetCongressionalTradesAsync(limit: 0));
        var over = await client.GetCongressionalTradesAsync(limit: 101);
        Assert.True(over.IsSuccess);
        await client.GetCongressionalTradesAsJsonAsync(limit: 5, offset: 0);
    }

    [Fact]
    public async Task T30_CommodityPrices()
    {
        var handler = new StubHandler
        {
            Responder = _ => StubHandler.Json("""{"meta":{},"data":[{"date":"2026-11-01","value":82.77}],"links":{"next":null}}"""),
        };
        using var client = TestClients.Create(handler);
        var result = await client.GetCommodityPricesAsync("WTI", CommodityInterval.Monthly, 2);
        Assert.Contains("commodities/historical/WTI?fmt=json&interval=monthly&page[limit]=2", handler.LastRequest.Uri.ToString(), StringComparison.Ordinal);
        Assert.Equal(new CommodityPrice(new DateOnly(2026, 11, 1), 82.77m), result.Value![0]);
        await client.GetCommodityPricesAsJsonAsync("WTI", CommodityInterval.Daily, 2, 0);
        Assert.Contains("interval=daily", handler.LastRequest.Uri.Query, StringComparison.Ordinal);
    }

    [Fact]
    public async Task T31_TreasuryRatesAllSeriesAndSkipNullYield()
    {
        var handler = new StubHandler();
        handler.Responder = request =>
        {
            var path = request.RequestUri!.AbsolutePath;
            if (path.Contains("bill-rates", StringComparison.Ordinal))
            {
                return StubHandler.Json("""{"data":[{"date":"2026-01-02","tenor":"4WK","discount":3.58,"coupon":3.64},{"date":"2026-01-02","tenor":"8WK","discount":null,"coupon":null}],"links":{"next":null}}""");
            }

            if (path.Contains("long-term-rates", StringComparison.Ordinal))
            {
                return StubHandler.Json("""{"data":[{"date":"2026-01-02","rate_type":"BC_20year","rate":4.81}],"links":{"next":null}}""");
            }

            if (path.Contains("real-yield-rates", StringComparison.Ordinal))
            {
                return StubHandler.Json("""{"data":[{"date":"2026-01-02","tenor":"5Y","rate":1.46}],"links":{"next":null}}""");
            }

            return StubHandler.Json("""{"data":[{"date":"2026-01-02","tenor":"1M","rate":3.72},{"date":"2026-01-02","tenor":"2Y","rate":4.25}],"links":{"next":null}}""");
        };
        using var client = TestClients.Create(handler);
        var yields = await client.GetTreasuryRatesAsync(TreasuryRateSeries.YieldCurve, year: 2026);
        Assert.Contains("ust/yield-rates?fmt=json&filter[year]=2026", handler.LastRequest.Uri.ToString(), StringComparison.Ordinal);
        Assert.Equal(new TreasuryRate(new DateOnly(2026, 1, 2), "1M", 3.72m), yields.Value![0]);
        Assert.Equal(new TreasuryRate(new DateOnly(2026, 1, 2), "2Y", 4.25m), yields.Value[1]);

        var bills = await client.GetTreasuryRatesAsync(TreasuryRateSeries.BillRates);
        Assert.Contains("ust/bill-rates", handler.LastRequest.Uri.AbsolutePath, StringComparison.Ordinal);
        Assert.Single(bills.Value!);
        Assert.Equal(3.64m, bills.Value![0].Yield);

        var real = await client.GetTreasuryRatesAsync(TreasuryRateSeries.RealYieldCurve);
        Assert.Contains("ust/real-yield-rates", handler.LastRequest.Uri.AbsolutePath, StringComparison.Ordinal);
        Assert.Equal(1.46m, real.Value![0].Yield);

        var longTerm = await client.GetTreasuryRatesAsync(TreasuryRateSeries.LongTermRates);
        Assert.Contains("ust/long-term-rates", handler.LastRequest.Uri.AbsolutePath, StringComparison.Ordinal);
        Assert.Equal("BC_20year", longTerm.Value![0].Maturity);
        await client.GetTreasuryRatesAsJsonAsync(TreasuryRateSeries.YieldCurve, year: 2026, limit: 10, offset: 0);
    }

    [Fact]
    public async Task T32_EconomicEvents()
    {
        var handler = new StubHandler
        {
            Responder = _ => StubHandler.Json("""[{"type":"Nonfarm Payrolls","country":"US","date":"2025-06-03 16:30:00","actual":275,"previous":256,"estimate":250}]"""),
        };
        using var client = TestClients.Create(handler);
        var result = await client.GetEconomicEventsAsync(country: "US", limit: 10);
        Assert.Equal(new DateOnly(2025, 6, 3), result.Value![0].Date);
        Assert.Equal("US", result.Value[0].Country);
        Assert.Equal("Nonfarm Payrolls", result.Value[0].Event);
        Assert.Equal(275m, result.Value[0].Actual);
        Assert.Equal(250m, result.Value[0].Forecast);
        Assert.Equal(256m, result.Value[0].Previous);
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetEconomicEventsAsync(limit: 0));
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetEconomicEventsAsync(limit: 1001));
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetEconomicEventsAsync(offset: -1));
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetEconomicEventsAsync(offset: 1001));
        await client.GetEconomicEventsAsJsonAsync(country: "US", limit: 10);
    }

    [Fact]
    public async Task T33_ExchangeSymbolsAndDetails()
    {
        var handler = new StubHandler();
        handler.Responder = request =>
        {
            if (request.RequestUri!.AbsolutePath.Contains("exchange-symbol-list", StringComparison.Ordinal))
            {
                return StubHandler.Json("""[{"Code":"EURUSD","Name":"EUR/USD","Exchange":"FOREX","Type":"Currency","Isin":"n/a","Currency":"USD"}]""");
            }

            return StubHandler.Json(
                """
                {"Code":"US","Name":"USA Stocks","OperatingMIC":"XNAS","Country":"USA","Currency":"USD","Timezone":"America/New_York","isOpen":false,"TradingHours":{"Open":"09:30:00","Close":"16:00:00","OpenUTC":"14:30:00","CloseUTC":"21:00:00","WorkingDays":"Mon,Tue,Wed,Thu,Fri"},"ExchangeHolidays":{"10":{"Holiday":"Later","Date":"2026-12-25","Type":"official"},"2":{"Holiday":"Independence Day (substitute day)","Date":"2026-07-03","Type":"official"}},"ExchangeEarlyCloseDays":{"0":{"Holiday":"Post-Thanksgiving Day Friday 2026","Date":"2026-11-27","Type":"official","EarlyClose":"13:00"}},"ActiveTickers":1,"UpdatedTickers":1}
                """);
        };
        using var client = TestClients.Create(handler);
        var forex = await client.GetExchangeSymbolsAsync("FOREX");
        Assert.Contains("exchange-symbol-list/FOREX?fmt=json", handler.LastRequest.Uri.ToString(), StringComparison.Ordinal);
        Assert.Null(forex.Value![0].Isin);

        await client.GetExchangeSymbolsAsync("US", includeDelisted: true, type: "etf");
        Assert.Contains("delisted=1", handler.LastRequest.Uri.Query, StringComparison.Ordinal);
        Assert.Contains("type=etf", handler.LastRequest.Uri.Query, StringComparison.Ordinal);

        var details = await client.GetExchangeDetailsAsync("US");
        Assert.Contains("exchange-details/US?fmt=json", handler.LastRequest.Uri.ToString(), StringComparison.Ordinal);
        Assert.Equal("US", details.Value!.TradingHours!.Exchange);
        Assert.Equal("America/New_York", details.Value.TradingHours.Timezone);
        Assert.Equal(new TimeOnly(9, 30), details.Value.TradingHours.Open);
        Assert.Equal("Independence Day (substitute day)", details.Value.Holidays[0].Name);
        Assert.Equal(new DateOnly(2026, 7, 3), details.Value.Holidays[0].Date);
        Assert.Null(details.Value.Holidays[0].CloseTime);
        Assert.Equal("Later", details.Value.Holidays[1].Name);
        Assert.Equal("Post-Thanksgiving Day Friday 2026", details.Value.EarlyCloseDays[0].Name);
        Assert.Equal("13:00", details.Value.EarlyCloseDays[0].CloseTime);
        await client.GetExchangeSymbolsAsJsonAsync("US");
        await client.GetExchangeDetailsAsJsonAsync("US");
    }

    [Fact]
    public async Task T34_AutoPaginationRules()
    {
        var handler = new StubHandler();
        var page = 0;
        handler.Responder = request =>
        {
            page++;
            if (page == 1)
            {
                return StubHandler.Json("""{"data":[{"date":"2026-01-01","code":"A","rate":1}],"links":{"next":"/api/rates/policy-rates?fmt=json&page%5Boffset%5D=1&api_token=secret"}}""");
            }

            if (page == 2)
            {
                return StubHandler.Json("""{"data":[{"date":"2026-01-02","code":"B","rate":2}],"links":{"next":"https://eodhd.com/api/rates/policy-rates?fmt=json&page%5Boffset%5D=2"}}""");
            }

            return StubHandler.Json("""{"data":[{"date":"2026-01-03","code":"C","rate":3}],"links":{"next":null}}""");
        };
        using var client = TestClients.Create(handler);
        var result = await client.GetPolicyRatesAsync(limit: 1);
        Assert.True(result.IsSuccess, result.Error);
        Assert.Equal(["A", "B", "C"], result.Value!.Select(r => r.Code).ToArray());
        Assert.Equal(3, handler.CallCount);
        Assert.All(handler.Requests, request =>
        {
            Assert.Equal("Bearer", request.Scheme);
            Assert.DoesNotContain("api_token", request.Uri.ToString(), StringComparison.OrdinalIgnoreCase);
            Assert.Contains("/api/", request.Uri.AbsolutePath, StringComparison.Ordinal);
        });

        handler.Requests.Clear();
        page = 0;
        var raw = await client.GetPolicyRatesAsJsonAsync(limit: 1, offset: 2);
        Assert.True(raw.IsSuccess);
        Assert.Equal(1, handler.CallCount);
        Assert.Contains("page[limit]=1", handler.LastRequest.Uri.Query, StringComparison.Ordinal);
        Assert.Contains("page[offset]=2", handler.LastRequest.Uri.Query, StringComparison.Ordinal);

        var failHandler = new StubHandler();
        var calls = 0;
        failHandler.Responder = _ =>
        {
            calls++;
            if (calls == 1)
            {
                return StubHandler.Json("""{"data":[{"date":"2026-01-01","code":"A","rate":1}],"links":{"next":"https://eodhd.com/api/rates/policy-rates?page=2"}}""");
            }

            return StubHandler.Text("boom", HttpStatusCode.InternalServerError);
        };
        using var failClient = TestClients.Create(failHandler);
        var failed = await failClient.GetPolicyRatesAsync();
        Assert.True(failed.IsFailure);
        Assert.Null(failed.Value);

        var loopHandler = new StubHandler
        {
            Responder = request => StubHandler.Json("{\"data\":[{\"date\":\"2026-01-01\",\"code\":\"A\",\"rate\":1}],\"links\":{\"next\":\"" + request.RequestUri + "\"}}"),
        };
        using var loopClient = TestClients.Create(loopHandler);
        var loop = await loopClient.GetPolicyRatesAsync();
        Assert.Equal("Pagination loop detected", loop.Error);

        var badHost = new StubHandler
        {
            Responder = _ => StubHandler.Json("""{"data":[{"date":"2026-01-01","code":"A","rate":1}],"links":{"next":"https://evil.test/api/rates/policy-rates?page=2"}}"""),
        };
        using var badClient = TestClients.Create(badHost);
        var invalid = await badClient.GetPolicyRatesAsync();
        Assert.Equal("Invalid pagination link", invalid.Error);

        var portHost = new StubHandler
        {
            Responder = _ => StubHandler.Json("""{"data":[{"date":"2026-01-01","code":"A","rate":1}],"links":{"next":"https://eodhd.com:444/api/rates/policy-rates?page=2"}}"""),
        };
        using var portClient = TestClients.Create(portHost);
        var badPort = await portClient.GetPolicyRatesAsync();
        Assert.Equal("Invalid pagination link", badPort.Error);

        var missing = new StubHandler
        {
            Responder = _ => StubHandler.Json("""{"meta":{},"links":{"next":null}}"""),
        };
        using var missingClient = TestClients.Create(missing);
        var missingData = await missingClient.GetPolicyRatesAsync();
        Assert.True(missingData.IsFailure);

        var gatedClock = new ManualTimeProvider();
        var gatedHandler = new StubHandler();
        var gatedPage = 0;
        gatedHandler.Responder = _ =>
        {
            gatedPage++;
            if (gatedPage == 1)
            {
                return StubHandler.Json("""{"data":[{"date":"2026-01-01","code":"A","rate":1}],"links":{"next":"/api/rates/policy-rates?page=2"}}""");
            }

            return StubHandler.Json("""{"data":[{"date":"2026-01-02","code":"B","rate":2}],"links":{"next":null}}""");
        };
        using var gated = TestClients.Create(gatedHandler, new EodhdClientOptions { MaxRequestsPerMinute = 1 }, timeProvider: gatedClock);
        var gatedTask = gated.GetPolicyRatesAsync();
        await TestClients.WaitUntilAsync(() => gatedHandler.CallCount == 1 && !gatedTask.IsCompleted);
        gatedClock.Advance(TimeSpan.FromSeconds(60));
        var gatedResult = await gatedTask;
        Assert.True(gatedResult.IsSuccess, gatedResult.Error);
        Assert.Equal(2, gatedHandler.CallCount);

        var funding = new StubHandler
        {
            Responder = _ => StubHandler.Json("""{"data":[{"date":"2026-01-01","code":"X","value_bps":1}],"links":[]}"""),
        };
        using var fundingClient = TestClients.Create(funding);
        var fundingResult = await fundingClient.GetFundingStressSpreadsAsync();
        Assert.True(fundingResult.IsSuccess);
        Assert.Equal(1, funding.CallCount);
        Assert.DoesNotContain("page[limit]", funding.LastRequest.Uri.Query, StringComparison.Ordinal);
        Assert.DoesNotContain("page[offset]", funding.LastRequest.Uri.Query, StringComparison.Ordinal);

        var jsonFail = new StubHandler();
        var jsonCalls = 0;
        jsonFail.Responder = _ =>
        {
            jsonCalls++;
            return jsonCalls == 1
                ? StubHandler.Json("""{"data":[{"date":"2026-01-01","code":"A","rate":1}],"links":{"next":"/api/rates/policy-rates?page=2"}}""")
                : StubHandler.Json("{bad");
        };
        using var jsonClient = TestClients.Create(jsonFail);
        var jsonResult = await jsonClient.GetPolicyRatesAsync();
        Assert.True(jsonResult.IsFailure);
        Assert.Null(jsonResult.HttpStatusCode);
    }
}
