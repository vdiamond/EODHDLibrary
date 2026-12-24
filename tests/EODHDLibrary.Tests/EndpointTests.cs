using EODHDLibrary.Enums;
using EODHDLibrary.Helpers;
using EODHDLibrary.Models;

namespace EODHDLibrary.Tests;

public sealed class EndpointTests
{
    [Fact]
    public async Task T7_EndOfDayUrlPeriodAndAdjustedClose()
    {
        var handler = new StubHandler
        {
            Responder = _ => StubHandler.Json("""[{"date":"2025-01-02","open":1.1,"high":1.2,"low":1.0,"close":1.15,"adjusted_close":1.05,"volume":100}]"""),
        };
        using var client = TestClients.Create(handler);
        var result = await client.GetEndOfDayAsync("AAPL.US", new DateOnly(2025, 1, 1), new DateOnly(2025, 1, 31), EodPeriod.Weekly);
        Assert.True(result.IsSuccess);
        Assert.Equal("https://eodhd.com/api/eod/AAPL.US?fmt=json&period=w&from=2025-01-01&to=2025-01-31", handler.LastRequest.Uri.ToString());
        Assert.Equal(1.05m, result.Value![0].AdjustedClose);

        await client.GetEndOfDayAsJsonAsync("AAPL.US");
        Assert.Equal("https://eodhd.com/api/eod/AAPL.US?fmt=json&period=d", handler.LastRequest.Uri.ToString());

        using var slash = TestClients.Create(handler, new EodhdClientOptions { BaseUrl = "https://eodhd.com/api/" });
        await slash.GetEndOfDayAsync("AAPL.US");
        Assert.Equal("https://eodhd.com/api/eod/AAPL.US?fmt=json&period=d", handler.LastRequest.Uri.ToString());
    }

    [Fact]
    public async Task T8_IntradayIntervalUnixAndNullVolume()
    {
        var handler = new StubHandler
        {
            Responder = _ => StubHandler.Json("""[{"timestamp":1735828200,"open":1,"high":1,"low":1,"close":1,"volume":null},{"datetime":"2025-01-02 14:35:00","open":1,"high":1,"low":1,"close":1}]"""),
        };
        using var client = TestClients.Create(handler);
        var from = new DateTime(2025, 1, 2, 14, 30, 0, DateTimeKind.Utc);
        var result = await client.GetIntradayAsync("AAPL.US", IntradayInterval.FiveMinutes, from);
        Assert.True(result.IsSuccess);
        Assert.Equal("https://eodhd.com/api/intraday/AAPL.US?fmt=json&interval=5m&from=1735828200", handler.LastRequest.Uri.ToString());
        Assert.Equal(0, result.Value![0].Volume);
        Assert.Equal(0, result.Value[1].Volume);

        await client.GetIntradayAsJsonAsync("AAPL.US", IntradayInterval.OneMinute);
        Assert.Contains("interval=1m", handler.LastRequest.Uri.Query, StringComparison.Ordinal);
        await client.GetIntradayAsJsonAsync("AAPL.US", IntradayInterval.OneHour);
        Assert.Contains("interval=1h", handler.LastRequest.Uri.Query, StringComparison.Ordinal);
    }

    [Fact]
    public async Task T9_LiveQuotesSingleAndBatch()
    {
        var handler = new StubHandler();
        handler.Responder = request =>
        {
            if (request.RequestUri!.Query.Contains("s=", StringComparison.Ordinal))
            {
                return StubHandler.Json("""[{"code":"AAPL.US","change_p":1.5,"timestamp":1735828200},{"code":"MSFT.US","change_p":-0.2,"timestamp":1735828200}]""");
            }

            return StubHandler.Json("""{"code":"AAPL.US","change_p":1.5,"timestamp":1735828200}""");
        };
        using var client = TestClients.Create(handler);
        var batch = await client.GetLiveQuotesAsync(["AAPL.US", "MSFT.US"]);
        Assert.Equal("https://eodhd.com/api/real-time/AAPL.US?s=MSFT.US&fmt=json", handler.LastRequest.Uri.ToString());
        Assert.Equal(2, batch.Value!.Count);
        Assert.Equal(1.5m, batch.Value[0].ChangePercent);
        Assert.Equal(new DateTime(2025, 1, 2, 14, 30, 0, DateTimeKind.Utc), batch.Value[0].Timestamp);

        var single = await client.GetLiveQuotesAsync(["AAPL.US"]);
        Assert.Single(single.Value!);
        var one = await client.GetLiveQuoteAsync("AAPL.US");
        Assert.Equal("AAPL.US", one.Value!.Code);
        await client.GetLiveQuoteAsJsonAsync("AAPL.US");
        await client.GetLiveQuotesAsJsonAsync(["AAPL.US", "MSFT.US"]);
    }

    [Fact]
    public async Task T10_ExtendedQuotesUnwrapAndChangePercentFallback()
    {
        var handler = new StubHandler
        {
            Responder = _ => StubHandler.Json("""{"meta":{},"data":{"AAPL.US":{"symbol":"AAPL.US","lastTradePrice":10,"changePercent":-0.35},"TSLA.US":{"symbol":"TSLA.US","lastTradePrice":11,"change_p":1.2}},"links":{}}"""),
        };
        using var client = TestClients.Create(handler);
        var result = await client.GetExtendedQuotesAsync(["AAPL.US", "TSLA.US"]);
        Assert.Equal("https://eodhd.com/api/us-quote-delayed?s=AAPL.US,TSLA.US&fmt=json", handler.LastRequest.Uri.ToString());
        Assert.Equal(-0.35m, result.Value!.Single(q => q.Symbol == "AAPL.US").ChangePercent);
        Assert.Equal(1.2m, result.Value!.Single(q => q.Symbol == "TSLA.US").ChangePercent);
        await client.GetExtendedQuotesAsJsonAsync(["AAPL.US", "TSLA.US"]);
    }

    [Fact]
    public async Task T11_TicksTrailingSlashZipEmptyAndMismatch()
    {
        var handler = new StubHandler
        {
            Responder = _ => StubHandler.Json("""{"ts":[1,2],"price":[10.5,11.5],"shares":[100,200],"ex":["Q","N"]}"""),
        };
        using var client = TestClients.Create(handler);
        var result = await client.GetTicksAsync("AAPL", 1790000000, 1790086400, 100);
        Assert.Equal("/api/ticks/?s=AAPL&from=1790000000&to=1790086400&limit=100&fmt=json", handler.LastRequest.Uri.PathAndQuery);
        Assert.Equal(2, result.Value!.Count);
        Assert.Equal("Q", result.Value[0].ExchangeOrVenue);

        handler.Responder = _ => StubHandler.Json("""{"ts":[],"price":[],"shares":[]}""");
        var empty = await client.GetTicksAsync("AAPL", 1, 2);
        Assert.True(empty.IsSuccess);
        Assert.Empty(empty.Value!);

        handler.Responder = _ => StubHandler.Json("""{"ts":[1,2],"price":[1],"shares":[1,2]}""");
        var mismatch = await client.GetTicksAsync("AAPL", 1, 2);
        Assert.Equal("Mismatched tick column lengths", mismatch.Error);
        Assert.Equal(200, mismatch.HttpStatusCode);
        await client.GetTicksAsJsonAsync("AAPL", 1, 2);
    }

    [Fact]
    public async Task T12_DividendsAndSplits()
    {
        var handler = new StubHandler();
        handler.Responder = request =>
        {
            if (request.RequestUri!.AbsolutePath.Contains("/splits/", StringComparison.Ordinal))
            {
                return StubHandler.Json("""[{"date":"2020-08-31","split":"4.000000/1.000000"}]""");
            }

            return StubHandler.Json("""[{"date":"2025-01-02","value":0.25,"currency":"USD"}]""");
        };
        using var client = TestClients.Create(handler);
        var splits = await client.GetSplitsAsync("AAPL.US");
        Assert.Contains("/splits/AAPL.US", handler.LastRequest.Uri.AbsolutePath, StringComparison.Ordinal);
        Assert.Equal(new DateOnly(2020, 8, 31), splits.Value![0].Date);
        Assert.Equal("4.000000/1.000000", splits.Value[0].SplitRatio);
        var dividends = await client.GetDividendsAsync("AAPL.US");
        Assert.Equal(0.25m, dividends.Value![0].Value);
        await client.GetSplitsAsJsonAsync("AAPL.US");
        await client.GetDividendsAsJsonAsync("AAPL.US");
    }

    [Fact]
    public void T13_FundamentalsFilterBuild()
    {
        Assert.Equal(string.Empty, FundamentalsFilter.Build());
        Assert.Equal("General", FundamentalsFilter.Build(FundamentalsSection.General));
        Assert.Equal("General,outstandingShares", FundamentalsFilter.Build(FundamentalsSection.General, FundamentalsSection.OutstandingShares));
    }

    [Fact]
    public async Task T13_GetFundamentalsAsJson()
    {
        const string payload = """{"General":{"Code":"AAPL"}}""";
        var handler = new StubHandler { Responder = _ => StubHandler.Json(payload) };
        using var client = TestClients.Create(handler);
        var raw = await client.GetFundamentalsAsJsonAsync("AAPL.US", [FundamentalsSection.General]);
        Assert.Equal(payload, raw.Value);
        Assert.Contains("filter=General", handler.LastRequest.Uri.Query, StringComparison.Ordinal);
    }

    [Fact]
    public async Task T14_EarningsAndIpos()
    {
        var handler = new StubHandler();
        handler.Responder = request =>
        {
            if (request.RequestUri!.AbsolutePath.Contains("/ipos", StringComparison.Ordinal))
            {
                return StubHandler.Json("""{"ipos":[{"code":"NEW.US","name":"New","start_date":null,"exchange":"US"}]}""");
            }

            return StubHandler.Json("""{"type":"Earnings","earnings":[{"code":"AAPL.US","report_date":"2025-01-30","estimate":2.35,"actual":2.40}]}""");
        };
        using var client = TestClients.Create(handler);
        var earnings = await client.GetUpcomingEarningsAsync();
        Assert.Equal("AAPL.US", earnings.Value![0].Symbol);
        Assert.Equal(new DateOnly(2025, 1, 30), earnings.Value[0].Date);
        Assert.Equal(2.35m, earnings.Value[0].Estimate);
        Assert.Equal(2.40m, earnings.Value[0].Actual);
        var ipos = await client.GetUpcomingIposAsync();
        Assert.Null(ipos.Value![0].Date);
        await client.GetUpcomingEarningsAsJsonAsync();
        await client.GetUpcomingIposAsJsonAsync();
    }

    [Fact]
    public async Task T15_NewsAndSentiments()
    {
        var handler = new StubHandler();
        handler.Responder = request =>
        {
            if (request.RequestUri!.AbsolutePath.Contains("/sentiments", StringComparison.Ordinal))
            {
                return StubHandler.Json("""{"AAPL.US":[{"date":"2025-01-02","count":23,"normalized":0.6152}]}""");
            }

            return StubHandler.Json("""[{"date":"2025-01-02T12:00:00Z","title":"Hello","sentiment":{"polarity":-0.026,"neg":0.1,"neu":0.8,"pos":0.1}}]""");
        };
        using var client = TestClients.Create(handler);
        var news = await client.GetNewsAsync("AAPL.US");
        Assert.Equal(-0.026m, news.Value![0].SentimentScore);
        var sentiments = await client.GetSentimentsAsync("AAPL.US");
        Assert.Equal("AAPL.US", sentiments.Value![0].Symbol);
        Assert.Equal(new DateOnly(2025, 1, 2), sentiments.Value[0].Date);
        Assert.Equal(0.6152m, sentiments.Value[0].Score);
        Assert.Equal(23, sentiments.Value[0].Count);
        await client.GetNewsAsJsonAsync();
        await client.GetSentimentsAsJsonAsync("AAPL.US");
    }

    [Fact]
    public async Task T16_TechnicalIndicators()
    {
        var handler = new StubHandler();
        handler.Responder = request =>
        {
            var query = request.RequestUri!.Query;
            if (query.Contains("function=macd", StringComparison.Ordinal))
            {
                return StubHandler.Json("""[{"date":"2025-01-02","macd":1.2,"signal":0.9,"divergence":0.3}]""");
            }

            if (query.Contains("function=bbands", StringComparison.Ordinal))
            {
                return StubHandler.Json("""[{"date":"2025-01-02","uband":250.0,"mband":240.0,"lband":230.0}]""");
            }

            return StubHandler.Json("""[{"date":"2025-01-02","sma":243.50}]""");
        };
        using var client = TestClients.Create(handler);
        var sma = await client.GetTechnicalAsync("AAPL.US", TechnicalFunction.Sma, 50);
        Assert.Equal(243.50m, sma.Value![0].Value);
        Assert.Null(sma.Value[0].Signal);
        var macd = await client.GetTechnicalAsync("AAPL.US", TechnicalFunction.Macd);
        Assert.Equal(1.2m, macd.Value![0].Value);
        Assert.Equal(0.9m, macd.Value[0].Signal);
        Assert.Equal(0.3m, macd.Value[0].Divergence);
        var bands = await client.GetTechnicalAsync("AAPL.US", TechnicalFunction.BollingerBands);
        Assert.Contains("function=bbands", handler.LastRequest.Uri.Query, StringComparison.Ordinal);
        Assert.Equal(250.0m, bands.Value![0].UpperBand);
        Assert.Equal(240.0m, bands.Value[0].MiddleBand);
        Assert.Equal(230.0m, bands.Value[0].LowerBand);
        Assert.Null(bands.Value[0].Value);
        await client.GetTechnicalAsJsonAsync("AAPL.US", TechnicalFunction.Ema);
        await client.GetTechnicalAsync("AAPL.US", TechnicalFunction.Rsi);
        handler.Responder = _ => StubHandler.Json("""[{"date":"2025-01-02","ema":1.1}]""");
        var ema = await client.GetTechnicalAsync("AAPL.US", TechnicalFunction.Ema);
        Assert.Equal(1.1m, ema.Value![0].Value);
        handler.Responder = _ => StubHandler.Json("""[{"date":"2025-01-02","rsi":55}]""");
        var rsi = await client.GetTechnicalAsync("AAPL.US", TechnicalFunction.Rsi);
        Assert.Equal(55m, rsi.Value![0].Value);
    }

    [Fact]
    public async Task T17_ScreenerHelpersAndEnvelope()
    {
        var json = ScreenerFilterBuilder.ToJson(
        [
            new ScreenerFilter(ScreenerField.Exchange, FilterOperator.Equal, "us"),
            new ScreenerFilter(ScreenerField.MarketCapitalization, FilterOperator.GreaterThan, 10_000_000_000m),
        ]);
        Assert.Equal("""[["exchange","=","us"],["market_capitalization",">",10000000000]]""", json);

        Assert.Equal("market_capitalization.desc", ScreenerFilterBuilder.SortString(ScreenerSortField.MarketCapitalization, SortDirection.Desc));
        Assert.Equal("earnings_share.asc", ScreenerFilterBuilder.SortString(ScreenerSortField.EarningsShare, SortDirection.Asc));
        Assert.Equal("dividend_yield.desc", ScreenerFilterBuilder.SortString(ScreenerSortField.DividendYield, SortDirection.Desc));
        Assert.Equal("refund_1d_p.asc", ScreenerFilterBuilder.SortString(ScreenerSortField.Refund1dPercent, SortDirection.Asc));
        Assert.Equal("refund_5d_p.desc", ScreenerFilterBuilder.SortString(ScreenerSortField.Refund5dPercent, SortDirection.Desc));
        Assert.Equal("adjusted_close.asc", ScreenerFilterBuilder.SortString(ScreenerSortField.AdjustedClose, SortDirection.Asc));
        Assert.Equal("avgvol_1d.desc", ScreenerFilterBuilder.SortString(ScreenerSortField.AvgVol1d, SortDirection.Desc));
        Assert.Equal("avgvol_200d.asc", ScreenerFilterBuilder.SortString(ScreenerSortField.AvgVol200d, SortDirection.Asc));

        var handler = new StubHandler
        {
            Responder = _ => StubHandler.Json("""{"data":[{"code":"AAPL","name":"Apple","exchange":"US","market_capitalization":1,"pe_ratio":2,"dividend_yield":3}]}"""),
        };
        using var client = TestClients.Create(handler);
        var result = await client.ScreenAsync([new ScreenerFilter(ScreenerField.Exchange, FilterOperator.Equal, "us")], ScreenerSortField.MarketCapitalization, SortDirection.Desc, 50, 0);
        Assert.Equal("AAPL", result.Value![0].Code);
        Assert.Equal(1m, result.Value[0].MarketCapitalization);
        await client.ScreenAsJsonAsync();
    }

    [Fact]
    public async Task T18_EtfMacroExchangesSearchUser()
    {
        var handler = new StubHandler();
        handler.Responder = request =>
        {
            var path = request.RequestUri!.AbsolutePath;
            if (path.Contains("/etf/holdings/", StringComparison.Ordinal))
            {
                return StubHandler.Json("""{"data":{"Holdings":{"AAPL.US":{"Code":"AAPL","Name":"Apple","Assets_%":6.5,"Shares":71778692.971,"Value_USD":100},"X":{"Code":null,"Name":"Other","Assets_%":1.1,"Shares":1,"Value_USD":2}}},"meta":{},"links":{}}""");
            }

            if (path.Contains("/macro-indicator/", StringComparison.Ordinal))
            {
                return StubHandler.Json("""[{"Date":"2025-01-01","Value":2.5,"Country":"USA"}]""");
            }

            if (path.Contains("/exchanges-list", StringComparison.Ordinal))
            {
                return StubHandler.Json("""[{"Code":"US","Name":"USA","Country":"USA","Currency":"USD"}]""");
            }

            if (path.Contains("/search/", StringComparison.Ordinal))
            {
                return StubHandler.Json("""[{"Code":"AAPL","Name":"Apple","Exchange":"US","Type":"Common Stock"}]""");
            }

            return StubHandler.Json("""{"name":"Demo","apiRequests":12,"dailyRateLimit":100}""");
        };
        using var client = TestClients.Create(handler);
        var holdings = await client.GetEtfHoldingsAsync("VTI");
        Assert.Contains(holdings.Value!, h => h.Symbol == "AAPL" && h.Weight == 6.5m && h.Shares == 71778692.971m && h.MarketValue == 100m);
        Assert.Contains(holdings.Value!, h => h.Symbol is null);
        var macro = await client.GetMacroIndicatorAsync("USA", "gdp_growth_annual");
        Assert.Equal("https://eodhd.com/api/macro-indicator/USA?indicator=gdp_growth_annual&fmt=json", handler.Requests[^2].Uri.ToString() == handler.LastRequest.Uri.ToString() ? handler.LastRequest.Uri.ToString() : handler.LastRequest.Uri.ToString());
        Assert.Equal("gdp_growth_annual", macro.Value![0].Indicator);
        Assert.Contains("macro-indicator/USA?indicator=gdp_growth_annual&fmt=json", handler.LastRequest.Uri.ToString(), StringComparison.Ordinal);
        var exchanges = await client.GetExchangesAsync();
        Assert.Equal("US", exchanges.Value![0].Code);
        var search = await client.SearchAsync("Apple Inc", 10);
        Assert.Contains("/search/Apple%20Inc", handler.LastRequest.Uri.AbsolutePath, StringComparison.Ordinal);
        Assert.Contains("limit=10", handler.LastRequest.Uri.Query, StringComparison.Ordinal);
        Assert.Equal("AAPL", search.Value![0].Code);
        var user = await client.GetUserInfoAsync();
        Assert.Equal("Demo", user.Value!.Name);
        Assert.Equal(12, user.Value.ApiRequests);
        Assert.Equal(100, user.Value.DailyRateLimit);
        await client.GetEtfHoldingsAsJsonAsync("VTI");
        await client.GetMacroIndicatorAsJsonAsync("USA", "gdp_growth_annual");
        await client.GetExchangesAsJsonAsync();
        await client.SearchAsJsonAsync("Apple Inc", 10);
        await client.GetUserInfoAsJsonAsync();
    }

    [Fact]
    public async Task T25_TypedFundamentalsAllSectionsAndSentinels()
    {
        var handler = new StubHandler
        {
            Responder = _ => StubHandler.Json("""{"TrailingPE":28.5,"ForwardPE":25.1}"""),
        };
        using var client = TestClients.Create(handler);
        var single = await client.GetFundamentalsAsync("AAPL.US", [FundamentalsSection.Valuation]);
        Assert.Equal(28.5m, single.Value!.Valuation!.TrailingPE);
        Assert.Null(single.Value.General);
        Assert.Null(single.Value.Highlights);
        Assert.Null(single.Value.SharesStats);
        Assert.Null(single.Value.Technicals);
        Assert.Null(single.Value.SplitsDividends);
        Assert.Null(single.Value.AnalystRatings);
        Assert.Null(single.Value.Holders);
        Assert.Null(single.Value.InsiderTransactions);
        Assert.Null(single.Value.ESGScores);
        Assert.Null(single.Value.OutstandingShares);
        Assert.Null(single.Value.Earnings);
        Assert.Null(single.Value.Financials);

        handler.Responder = _ => StubHandler.Json(
            """
            {
              "General":{"Code":"AAPL","IPODate":"0000-00-00","IsDelisted":false},
              "Highlights":{"MarketCapitalization":"100.5"},
              "Valuation":{"TrailingPE":28.5},
              "SharesStats":{"SharesOutstanding":100},
              "Technicals":{"52WeekHigh":200.1,"52WeekLow":100.2,"50DayMA":150.3,"200DayMA":140.4},
              "SplitsDividends":{"LastSplitDate":"n/a"},
              "AnalystRatings":{"Rating":4.5},
              "Holders":{"Institutions":{"0":{"Name":"Fund","change_p":1.2}}},
              "InsiderTransactions":{"0":{"OwnerName":"Jane","TransactionDate":"2025-01-02"}},
              "ESGScores":"NA",
              "outstandingShares":{"Annual":{"0":{"Shares":100}}},
              "Earnings":{"Trend":{"0":{"Growth":"0.1231","EarningsEstimateAvg":"1.5"}}},
              "Financials":{"Balance_Sheet":{"currency_symbol":"USD","Yearly":{"2024-09-30":{"date":"2024-09-30","totalAssets":"352583000000.00","nonCurrrentAssetsOther":"1.5","capitalSurpluse":"2.5"}}},"Cash_Flow":{"Yearly":{}},"Income_Statement":{"Yearly":{}}}
            }
            """);
        var all = await client.GetFundamentalsAsync("AAPL.US");
        Assert.True(all.IsSuccess, all.Error);
        Assert.Equal("AAPL", all.Value!.General!.Code);
        Assert.Null(all.Value.General.IPODate);
        Assert.Equal(200.1m, all.Value.Technicals!.Week52High);
        Assert.Equal(140.4m, all.Value.Technicals.Day200Ma);
        Assert.Null(all.Value.ESGScores);
        Assert.Equal(0.1231m, all.Value.Earnings!.Trend!["0"].Growth);
        var yearly = all.Value.Financials!.BalanceSheet!.Yearly!["2024-09-30"];
        Assert.Equal(352583000000.00m, yearly.TotalAssets);
        Assert.Equal(1.5m, yearly.NonCurrentAssetsOther);
        Assert.Equal(2.5m, yearly.CapitalSurplus);
        Assert.Null(all.Value.SplitsDividends!.LastSplitDate);
    }
}
