using System.Globalization;
using System.Text.Json;
using EODHDLibrary.Enums;
using EODHDLibrary.Models;

namespace EODHDLibrary.Internal;

/// <summary>Maps EODHD JSON payloads onto library models.</summary>
internal static class ResponseParsers
{
    public static IReadOnlyList<T> DeserializeList<T>(string json, JsonSerializerOptions options)
    {
        var list = JsonSerializer.Deserialize<List<T>>(json, options);
        return list ?? [];
    }

    public static T Deserialize<T>(string json, JsonSerializerOptions options)
    {
        var value = JsonSerializer.Deserialize<T>(json, options);
        if (value is null)
        {
            throw new JsonException("The response deserialized to null.");
        }

        return value;
    }

    public static IReadOnlyList<IntradayBar> ParseIntraday(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Intraday response must be a JSON array.");
        }

        var bars = new List<IntradayBar>();
        foreach (var item in doc.RootElement.EnumerateArray())
        {
            DateTime timestamp;
            if (JsonSupport.TryGetProperty(item, "timestamp", out var tsElement) && tsElement.ValueKind != JsonValueKind.Null)
            {
                timestamp = JsonSupport.ReadDateTime(tsElement) ?? throw new JsonException("Intraday timestamp is missing.");
            }
            else if (JsonSupport.TryGetProperty(item, "datetime", out var dtElement))
            {
                timestamp = JsonSupport.ReadDateTime(dtElement) ?? throw new JsonException("Intraday datetime is missing.");
            }
            else
            {
                throw new JsonException("Intraday bar is missing a timestamp.");
            }

            var volume = 0L;
            if (JsonSupport.TryGetProperty(item, "volume", out var volumeElement) && volumeElement.ValueKind != JsonValueKind.Null)
            {
                volume = JsonSupport.ReadInt64(volumeElement) ?? 0L;
            }

            bars.Add(new IntradayBar(
                timestamp,
                JsonSupport.ReadDecimal(GetRequired(item, "open")) ?? 0m,
                JsonSupport.ReadDecimal(GetRequired(item, "high")) ?? 0m,
                JsonSupport.ReadDecimal(GetRequired(item, "low")) ?? 0m,
                JsonSupport.ReadDecimal(GetRequired(item, "close")) ?? 0m,
                volume));
        }

        return bars;
    }

    public static LiveQuote ParseLiveQuote(string json, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.Parse(json);
        return ReadLiveQuote(doc.RootElement);
    }

    public static IReadOnlyList<LiveQuote> ParseLiveQuotes(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind == JsonValueKind.Array)
        {
            var list = new List<LiveQuote>();
            foreach (var item in doc.RootElement.EnumerateArray())
            {
                list.Add(ReadLiveQuote(item));
            }

            return list;
        }

        if (doc.RootElement.ValueKind == JsonValueKind.Object)
        {
            return [ReadLiveQuote(doc.RootElement)];
        }

        throw new JsonException("Live quote response must be an object or array.");
    }

    public static IReadOnlyList<ExtendedQuote> ParseExtendedQuotes(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (!JsonSupport.TryGetProperty(doc.RootElement, "data", out var data) || data.ValueKind != JsonValueKind.Object)
        {
            throw new JsonException("Extended quotes response is missing data.");
        }

        var list = new List<ExtendedQuote>();
        foreach (var property in data.EnumerateObject())
        {
            list.Add(ReadExtendedQuote(property.Name, property.Value));
        }

        return list;
    }

    public static Result<IReadOnlyList<Tick>> ParseTicks(string json, int status)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var ts = ReadLongArray(root, "ts");
        var price = ReadDecimalArray(root, "price");
        var shares = ReadLongArray(root, "shares");
        if (ts.Count == 0 && price.Count == 0 && shares.Count == 0)
        {
            return Result<IReadOnlyList<Tick>>.Ok([], status);
        }

        if (ts.Count != price.Count || ts.Count != shares.Count)
        {
            return Result<IReadOnlyList<Tick>>.Fail("Mismatched tick column lengths", status);
        }

        var venues = ReadStringArray(root, "ex");
        if (venues.Count == 0)
        {
            venues = ReadStringArray(root, "mkt");
        }

        var ticks = new List<Tick>(ts.Count);
        for (var i = 0; i < ts.Count; i++)
        {
            var venue = i < venues.Count ? venues[i] : null;
            ticks.Add(new Tick(ts[i], price[i], shares[i], venue));
        }

        return Result<IReadOnlyList<Tick>>.Ok(ticks, status);
    }

    public static Fundamentals ParseFundamentals(string json, FundamentalsSection[]? sections, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.Parse(json);
        var distinct = DistinctSections(sections);
        if (distinct.Count == 1)
        {
            return PlaceSingleSection(distinct[0], doc.RootElement, options);
        }

        return ParseFundamentalsObject(doc.RootElement, options);
    }

    public static IReadOnlyList<EarningsEvent> ParseEarnings(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (!JsonSupport.TryGetProperty(doc.RootElement, "earnings", out var earnings) || earnings.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Earnings response is missing the earnings array.");
        }

        var list = new List<EarningsEvent>();
        foreach (var item in earnings.EnumerateArray())
        {
            var symbol = JsonSupport.ReadString(GetRequired(item, "code")) ?? string.Empty;
            DateOnly date;
            if (JsonSupport.TryGetProperty(item, "report_date", out var reportDate) && JsonSupport.ReadDateOnly(reportDate) is { } report)
            {
                date = report;
            }
            else
            {
                date = JsonSupport.ParseDateOnlyRequired(GetRequired(item, "date"));
            }

            list.Add(new EarningsEvent(
                symbol,
                date,
                JsonSupport.TryGetProperty(item, "estimate", out var estimate) ? JsonSupport.ReadDecimal(estimate) : null,
                JsonSupport.TryGetProperty(item, "actual", out var actual) ? JsonSupport.ReadDecimal(actual) : null));
        }

        return list;
    }

    public static IReadOnlyList<IpoEvent> ParseIpos(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (!JsonSupport.TryGetProperty(doc.RootElement, "ipos", out var ipos) || ipos.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("IPO response is missing the ipos array.");
        }

        var list = new List<IpoEvent>();
        foreach (var item in ipos.EnumerateArray())
        {
            list.Add(new IpoEvent(
                JsonSupport.ReadString(GetRequired(item, "code")) ?? string.Empty,
                JsonSupport.TryGetProperty(item, "name", out var name) ? JsonSupport.ReadString(name) : null,
                JsonSupport.TryGetProperty(item, "start_date", out var start) ? JsonSupport.ReadDateOnly(start) : null,
                JsonSupport.TryGetProperty(item, "exchange", out var exchange) ? JsonSupport.ReadString(exchange) : null));
        }

        return list;
    }

    public static IReadOnlyList<NewsArticle> ParseNews(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("News response must be a JSON array.");
        }

        var list = new List<NewsArticle>();
        foreach (var item in doc.RootElement.EnumerateArray())
        {
            decimal? sentiment = null;
            if (JsonSupport.TryGetProperty(item, "sentiment", out var sentimentElement) && sentimentElement.ValueKind == JsonValueKind.Object
                && JsonSupport.TryGetProperty(sentimentElement, "polarity", out var polarity))
            {
                sentiment = JsonSupport.ReadDecimal(polarity);
            }

            string[]? symbols = null;
            if (JsonSupport.TryGetProperty(item, "symbols", out var symbolsElement) && symbolsElement.ValueKind == JsonValueKind.Array)
            {
                symbols = symbolsElement.EnumerateArray().Select(s => JsonSupport.ReadString(s) ?? string.Empty).ToArray();
            }

            var date = JsonSupport.TryGetProperty(item, "date", out var dateElement)
                ? JsonSupport.ReadDateTime(dateElement) ?? default
                : default;

            list.Add(new NewsArticle(
                date,
                JsonSupport.TryGetProperty(item, "title", out var title) ? JsonSupport.ReadString(title) ?? string.Empty : string.Empty,
                JsonSupport.TryGetProperty(item, "content", out var content) ? JsonSupport.ReadString(content) : null,
                JsonSupport.TryGetProperty(item, "link", out var link) ? JsonSupport.ReadString(link) : null,
                symbols,
                sentiment));
        }

        return list;
    }

    public static IReadOnlyList<SentimentScore> ParseSentiments(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object)
        {
            throw new JsonException("Sentiments response must be a JSON object.");
        }

        var list = new List<SentimentScore>();
        foreach (var property in doc.RootElement.EnumerateObject())
        {
            if (property.Value.ValueKind != JsonValueKind.Array)
            {
                continue;
            }

            foreach (var item in property.Value.EnumerateArray())
            {
                list.Add(new SentimentScore(
                    property.Name,
                    JsonSupport.ParseDateOnlyRequired(GetRequired(item, "date")),
                    JsonSupport.ReadDecimal(GetRequired(item, "normalized")) ?? 0m,
                    (int)(JsonSupport.ReadInt64(GetRequired(item, "count")) ?? 0)));
            }
        }

        return list;
    }

    public static IReadOnlyList<TechnicalValue> ParseTechnical(string json, TechnicalFunction function)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Technical response must be a JSON array.");
        }

        var list = new List<TechnicalValue>();
        foreach (var item in doc.RootElement.EnumerateArray())
        {
            var date = JsonSupport.ParseDateOnlyRequired(GetRequired(item, "date"));
            switch (function)
            {
                case TechnicalFunction.Sma:
                case TechnicalFunction.Ema:
                case TechnicalFunction.Rsi:
                    var key = function switch
                    {
                        TechnicalFunction.Sma => "sma",
                        TechnicalFunction.Ema => "ema",
                        _ => "rsi",
                    };
                    list.Add(new TechnicalValue(date, JsonSupport.TryGetProperty(item, key, out var value) ? JsonSupport.ReadDecimal(value) : null));
                    break;
                case TechnicalFunction.Macd:
                    list.Add(new TechnicalValue(
                        date,
                        JsonSupport.TryGetProperty(item, "macd", out var macd) ? JsonSupport.ReadDecimal(macd) : null,
                        JsonSupport.TryGetProperty(item, "signal", out var signal) ? JsonSupport.ReadDecimal(signal) : null,
                        JsonSupport.TryGetProperty(item, "divergence", out var divergence) ? JsonSupport.ReadDecimal(divergence) : null));
                    break;
                case TechnicalFunction.BollingerBands:
                    list.Add(new TechnicalValue(
                        date,
                        null,
                        UpperBand: JsonSupport.TryGetProperty(item, "uband", out var uband) ? JsonSupport.ReadDecimal(uband) : null,
                        MiddleBand: JsonSupport.TryGetProperty(item, "mband", out var mband) ? JsonSupport.ReadDecimal(mband) : null,
                        LowerBand: JsonSupport.TryGetProperty(item, "lband", out var lband) ? JsonSupport.ReadDecimal(lband) : null));
                    break;
                default:
                    throw new JsonException("Unsupported technical function.");
            }
        }

        return list;
    }

    public static IReadOnlyList<ScreenerResult> ParseScreener(string json, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.Parse(json);
        if (!JsonSupport.TryGetProperty(doc.RootElement, "data", out var data) || data.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Screener response is missing the data array.");
        }

        return data.Deserialize<List<ScreenerResult>>(options) ?? [];
    }

    public static Result<IReadOnlyList<EtfHolding>> ParseEtfHoldings(string json, int status)
    {
        using var doc = JsonDocument.Parse(json);
        if (!JsonSupport.TryGetProperty(doc.RootElement, "data", out var data) || data.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return Result<IReadOnlyList<EtfHolding>>.Fail("Missing holdings data", status);
        }

        if (!JsonSupport.TryGetProperty(data, "Holdings", out var holdings) || holdings.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return Result<IReadOnlyList<EtfHolding>>.Fail("Missing holdings data", status);
        }

        var list = new List<EtfHolding>();
        if (holdings.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in holdings.EnumerateArray())
            {
                list.Add(ReadHolding(item));
            }
        }
        else if (holdings.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in holdings.EnumerateObject())
            {
                list.Add(ReadHolding(property.Value));
            }
        }
        else
        {
            return Result<IReadOnlyList<EtfHolding>>.Fail("Missing holdings data", status);
        }

        return Result<IReadOnlyList<EtfHolding>>.Ok(list, status);
    }

    public static IReadOnlyList<MacroIndicator> ParseMacro(string json, string country, string indicator)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Macro indicator response must be a JSON array.");
        }

        var list = new List<MacroIndicator>();
        foreach (var item in doc.RootElement.EnumerateArray())
        {
            var rowCountry = JsonSupport.TryGetProperty(item, "Country", out var countryElement)
                ? JsonSupport.ReadString(countryElement) ?? country
                : country;
            var rowIndicator = JsonSupport.TryGetProperty(item, "Indicator", out var indicatorElement)
                ? JsonSupport.ReadString(indicatorElement)
                : null;
            list.Add(new MacroIndicator(
                JsonSupport.ParseDateOnlyRequired(GetRequired(item, "Date")),
                JsonSupport.ReadDecimal(GetRequired(item, "Value")) ?? 0m,
                rowCountry,
                string.IsNullOrWhiteSpace(rowIndicator) ? indicator : rowIndicator));
        }

        return list;
    }

    public static Result<IReadOnlyList<T>> ParseDataPage<T>(string json, JsonSerializerOptions options, int status)
    {
        using var doc = JsonDocument.Parse(json);
        if (!JsonSupport.TryGetProperty(doc.RootElement, "data", out var data) || data.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return Result<IReadOnlyList<T>>.Fail("Missing data", status);
        }

        if (data.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("The data field must be a JSON array.");
        }

        var list = data.Deserialize<List<T>>(options) ?? [];
        return Result<IReadOnlyList<T>>.Ok(list, status);
    }

    public static string? ReadNextLink(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (!JsonSupport.TryGetProperty(doc.RootElement, "links", out var links) || links.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        if (!JsonSupport.TryGetProperty(links, "next", out var next) || next.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        var value = next.GetString();
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    public static IReadOnlyList<CalendarSplitEvent> ParseCalendarSplits(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (!JsonSupport.TryGetProperty(doc.RootElement, "splits", out var splits) || splits.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Calendar splits response is missing the splits array.");
        }

        var list = new List<CalendarSplitEvent>();
        foreach (var item in splits.EnumerateArray())
        {
            bool? optionable = null;
            if (JsonSupport.TryGetProperty(item, "optionable", out var optionableElement) && optionableElement.ValueKind == JsonValueKind.String)
            {
                var flag = optionableElement.GetString();
                if (string.Equals(flag, "Y", StringComparison.OrdinalIgnoreCase))
                {
                    optionable = true;
                }
                else if (string.Equals(flag, "N", StringComparison.OrdinalIgnoreCase))
                {
                    optionable = false;
                }
            }

            list.Add(new CalendarSplitEvent(
                JsonSupport.ReadString(GetRequired(item, "code")) ?? string.Empty,
                JsonSupport.ParseDateOnlyRequired(GetRequired(item, "split_date")),
                optionable,
                JsonSupport.TryGetProperty(item, "old_shares", out var oldShares) ? JsonSupport.ReadDecimal(oldShares) : null,
                JsonSupport.TryGetProperty(item, "new_shares", out var newShares) ? JsonSupport.ReadDecimal(newShares) : null));
        }

        return list;
    }

    public static IReadOnlyList<CalendarEarningsTrend> ParseEarningsTrends(string json, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.Parse(json);
        if (!JsonSupport.TryGetProperty(doc.RootElement, "trends", out var trends) || trends.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Earnings trends response is missing the trends array.");
        }

        var list = new List<CalendarEarningsTrend>();
        foreach (var group in trends.EnumerateArray())
        {
            if (group.ValueKind != JsonValueKind.Array)
            {
                continue;
            }

            foreach (var item in group.EnumerateArray())
            {
                var trend = item.Deserialize<EarningsTrendEntry>(options) ?? new EarningsTrendEntry();
                var symbol = JsonSupport.TryGetProperty(item, "code", out var code) ? JsonSupport.ReadString(code) ?? string.Empty : string.Empty;
                list.Add(new CalendarEarningsTrend(symbol, trend));
            }
        }

        return list;
    }

    public static IReadOnlyList<CongressionalTrade> ParseCongressionalTrades(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (!JsonSupport.TryGetProperty(doc.RootElement, "data", out var data) || data.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            throw new JsonException("Missing data");
        }

        if (data.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Congressional trades data must be an array.");
        }

        var list = new List<CongressionalTrade>();
        foreach (var item in data.EnumerateArray())
        {
            JsonSupport.TryGetProperty(item, "member", out var member);
            JsonSupport.TryGetProperty(item, "asset", out var asset);
            JsonSupport.TryGetProperty(item, "transaction", out var transaction);
            JsonSupport.TryGetProperty(item, "source", out var source);

            string? symbol = null;
            if (asset.ValueKind == JsonValueKind.Object && JsonSupport.TryGetProperty(asset, "symbol", out var symbolElement))
            {
                symbol = JsonSupport.ReadString(symbolElement);
            }

            list.Add(new CongressionalTrade(
                symbol,
                member.ValueKind == JsonValueKind.Object && JsonSupport.TryGetProperty(member, "full_name", out var name)
                    ? JsonSupport.ReadString(name) ?? string.Empty
                    : string.Empty,
                transaction.ValueKind == JsonValueKind.Object && JsonSupport.TryGetProperty(transaction, "transaction_date", out var txDate)
                    ? JsonSupport.ParseDateOnlyRequired(txDate)
                    : throw new JsonException("Congressional trade is missing transaction_date."),
                transaction.ValueKind == JsonValueKind.Object && JsonSupport.TryGetProperty(transaction, "type", out var txType)
                    ? JsonSupport.ReadString(txType) ?? string.Empty
                    : string.Empty,
                transaction.ValueKind == JsonValueKind.Object && JsonSupport.TryGetProperty(transaction, "amount_range", out var amount)
                    ? JsonSupport.ReadString(amount)
                    : null,
                JsonSupport.TryGetProperty(item, "chamber", out var chamber) ? JsonSupport.ReadString(chamber) : null,
                transaction.ValueKind == JsonValueKind.Object && JsonSupport.TryGetProperty(transaction, "disclosure_date", out var disclosure)
                    ? JsonSupport.ReadDateOnly(disclosure)
                    : null,
                member.ValueKind == JsonValueKind.Object && JsonSupport.TryGetProperty(member, "party", out var party)
                    ? JsonSupport.ReadString(party)
                    : null,
                member.ValueKind == JsonValueKind.Object && JsonSupport.TryGetProperty(member, "state", out var state)
                    ? JsonSupport.ReadString(state)
                    : null,
                source.ValueKind == JsonValueKind.Object && JsonSupport.TryGetProperty(source, "filing_url", out var filing)
                    ? JsonSupport.ReadString(filing)
                    : null));
        }

        return list;
    }

    public static Result<IReadOnlyList<CongressionalTrade>> ParseCongressionalPage(string json, int status)
    {
        using var doc = JsonDocument.Parse(json);
        if (!JsonSupport.TryGetProperty(doc.RootElement, "data", out var data) || data.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return Result<IReadOnlyList<CongressionalTrade>>.Fail("Missing data", status);
        }

        return Result<IReadOnlyList<CongressionalTrade>>.Ok(ParseCongressionalTrades(json), status);
    }

    public static IReadOnlyList<CommodityPrice> ParseCommodityPrices(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (!JsonSupport.TryGetProperty(doc.RootElement, "data", out var data) || data.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Missing data");
        }

        var list = new List<CommodityPrice>();
        foreach (var item in data.EnumerateArray())
        {
            list.Add(new CommodityPrice(
                JsonSupport.ParseDateOnlyRequired(GetRequired(item, "date")),
                JsonSupport.ReadDecimal(GetRequired(item, "value")) ?? 0m));
        }

        return list;
    }

    public static Result<IReadOnlyList<CommodityPrice>> ParseCommodityPage(string json, int status)
    {
        using var doc = JsonDocument.Parse(json);
        if (!JsonSupport.TryGetProperty(doc.RootElement, "data", out var data) || data.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return Result<IReadOnlyList<CommodityPrice>>.Fail("Missing data", status);
        }

        return Result<IReadOnlyList<CommodityPrice>>.Ok(ParseCommodityPrices(json), status);
    }

    public static Result<IReadOnlyList<TreasuryRate>> ParseTreasuryPage(string json, TreasuryRateSeries series, int status)
    {
        using var doc = JsonDocument.Parse(json);
        if (!JsonSupport.TryGetProperty(doc.RootElement, "data", out var data) || data.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return Result<IReadOnlyList<TreasuryRate>>.Fail("Missing data", status);
        }

        if (data.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Treasury data must be an array.");
        }

        var list = new List<TreasuryRate>();
        foreach (var item in data.EnumerateArray())
        {
            var date = JsonSupport.ParseDateOnlyRequired(GetRequired(item, "date"));
            string maturity;
            decimal? yield;
            switch (series)
            {
                case TreasuryRateSeries.BillRates:
                    maturity = JsonSupport.TryGetProperty(item, "tenor", out var billTenor) ? JsonSupport.ReadString(billTenor) ?? string.Empty : string.Empty;
                    yield = JsonSupport.TryGetProperty(item, "coupon", out var coupon) ? JsonSupport.ReadDecimal(coupon) : null;
                    if (yield is null && JsonSupport.TryGetProperty(item, "discount", out var discount))
                    {
                        yield = JsonSupport.ReadDecimal(discount);
                    }

                    break;
                case TreasuryRateSeries.LongTermRates:
                    maturity = JsonSupport.TryGetProperty(item, "rate_type", out var rateType) ? JsonSupport.ReadString(rateType) ?? string.Empty : string.Empty;
                    yield = JsonSupport.TryGetProperty(item, "rate", out var longRate) ? JsonSupport.ReadDecimal(longRate) : null;
                    break;
                default:
                    maturity = JsonSupport.TryGetProperty(item, "tenor", out var tenor) ? JsonSupport.ReadString(tenor) ?? string.Empty : string.Empty;
                    yield = JsonSupport.TryGetProperty(item, "rate", out var rate) ? JsonSupport.ReadDecimal(rate) : null;
                    break;
            }

            if (yield is null)
            {
                continue;
            }

            list.Add(new TreasuryRate(date, maturity, yield.Value));
        }

        return Result<IReadOnlyList<TreasuryRate>>.Ok(list, status);
    }

    public static IReadOnlyList<EconomicEvent> ParseEconomicEvents(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Economic events response must be a JSON array.");
        }

        var list = new List<EconomicEvent>();
        foreach (var item in doc.RootElement.EnumerateArray())
        {
            list.Add(new EconomicEvent(
                JsonSupport.ParseDateOnlyRequired(GetRequired(item, "date")),
                JsonSupport.TryGetProperty(item, "country", out var country) ? JsonSupport.ReadString(country) ?? string.Empty : string.Empty,
                JsonSupport.TryGetProperty(item, "type", out var type) ? JsonSupport.ReadString(type) ?? string.Empty : string.Empty,
                JsonSupport.TryGetProperty(item, "actual", out var actual) ? JsonSupport.ReadDecimal(actual) : null,
                JsonSupport.TryGetProperty(item, "estimate", out var estimate) ? JsonSupport.ReadDecimal(estimate) : null,
                JsonSupport.TryGetProperty(item, "previous", out var previous) ? JsonSupport.ReadDecimal(previous) : null,
                JsonSupport.TryGetProperty(item, "comparison", out var comparison) ? JsonSupport.ReadString(comparison) : null,
                JsonSupport.TryGetProperty(item, "period", out var period) ? JsonSupport.ReadString(period) : null,
                JsonSupport.TryGetProperty(item, "change", out var change) ? JsonSupport.ReadDecimal(change) : null,
                JsonSupport.TryGetProperty(item, "change_percentage", out var changePct) ? JsonSupport.ReadDecimal(changePct) : null));
        }

        return list;
    }

    public static IReadOnlyList<SymbolInfo> ParseExchangeSymbols(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Exchange symbol list must be a JSON array.");
        }

        var list = new List<SymbolInfo>();
        foreach (var item in doc.RootElement.EnumerateArray())
        {
            var isin = JsonSupport.TryGetProperty(item, "Isin", out var isinElement) ? JsonSupport.ReadString(isinElement) : null;
            if (isin is not null && JsonSupport.IsSentinel(isin))
            {
                isin = null;
            }

            list.Add(new SymbolInfo(
                JsonSupport.TryGetProperty(item, "Code", out var code) ? JsonSupport.ReadString(code) ?? string.Empty : string.Empty,
                JsonSupport.TryGetProperty(item, "Name", out var name) ? JsonSupport.ReadString(name) ?? string.Empty : string.Empty,
                JsonSupport.TryGetProperty(item, "Exchange", out var exchange) ? JsonSupport.ReadString(exchange) : null,
                JsonSupport.TryGetProperty(item, "Type", out var type) ? JsonSupport.ReadString(type) : null,
                isin,
                JsonSupport.TryGetProperty(item, "Country", out var country) ? JsonSupport.ReadString(country) : null,
                JsonSupport.TryGetProperty(item, "Currency", out var currency) ? JsonSupport.ReadString(currency) : null));
        }

        return list;
    }

    public static ExchangeDetails ParseExchangeDetails(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var code = JsonSupport.TryGetProperty(root, "Code", out var codeElement) ? JsonSupport.ReadString(codeElement) ?? string.Empty : string.Empty;
        var timezone = JsonSupport.TryGetProperty(root, "Timezone", out var tzElement) ? JsonSupport.ReadString(tzElement) : null;
        TradingHours? hours = null;
        if (JsonSupport.TryGetProperty(root, "TradingHours", out var hoursElement) && hoursElement.ValueKind == JsonValueKind.Object)
        {
            hours = new TradingHours(
                code,
                JsonSupport.TryGetProperty(hoursElement, "Open", out var open) ? ReadTime(open) : null,
                JsonSupport.TryGetProperty(hoursElement, "Close", out var close) ? ReadTime(close) : null,
                timezone);
        }

        return new ExchangeDetails(
            code,
            JsonSupport.TryGetProperty(root, "Name", out var name) ? JsonSupport.ReadString(name) ?? string.Empty : string.Empty,
            JsonSupport.TryGetProperty(root, "OperatingMIC", out var mic) ? JsonSupport.ReadString(mic) : null,
            JsonSupport.TryGetProperty(root, "Country", out var country) ? JsonSupport.ReadString(country) : null,
            JsonSupport.TryGetProperty(root, "Currency", out var currency) ? JsonSupport.ReadString(currency) : null,
            timezone,
            JsonSupport.TryGetProperty(root, "isOpen", out var isOpen) ? ReadBool(isOpen) : null,
            hours,
            ReadHolidayContainer(root, "ExchangeHolidays", earlyClose: false),
            ReadHolidayContainer(root, "ExchangeEarlyCloseDays", earlyClose: true),
            JsonSupport.TryGetProperty(root, "ActiveTickers", out var active) ? (int?)JsonSupport.ReadInt64(active) : null,
            JsonSupport.TryGetProperty(root, "UpdatedTickers", out var updated) ? (int?)JsonSupport.ReadInt64(updated) : null);
    }

    public static IReadOnlyList<T> ParseDataArrayOrThrow<T>(string json, JsonSerializerOptions options)
    {
        var result = ParseDataPage<T>(json, options, 200);
        if (result.IsFailure)
        {
            throw new JsonException(result.Error);
        }

        return result.Value!;
    }

    #region private
    private static JsonElement GetRequired(JsonElement item, string name)
    {
        if (!JsonSupport.TryGetProperty(item, name, out var value))
        {
            throw new JsonException($"Missing required field '{name}'.");
        }

        return value;
    }

    private static LiveQuote ReadLiveQuote(JsonElement item)
    {
        DateTime? timestamp = null;
        if (JsonSupport.TryGetProperty(item, "timestamp", out var ts) && ts.ValueKind != JsonValueKind.Null)
        {
            timestamp = JsonSupport.ReadDateTime(ts);
        }

        return new LiveQuote(
            JsonSupport.TryGetProperty(item, "code", out var code) ? JsonSupport.ReadString(code) ?? string.Empty : string.Empty,
            JsonSupport.TryGetProperty(item, "open", out var open) ? JsonSupport.ReadDecimal(open) : null,
            JsonSupport.TryGetProperty(item, "high", out var high) ? JsonSupport.ReadDecimal(high) : null,
            JsonSupport.TryGetProperty(item, "low", out var low) ? JsonSupport.ReadDecimal(low) : null,
            JsonSupport.TryGetProperty(item, "close", out var close) ? JsonSupport.ReadDecimal(close) : null,
            JsonSupport.TryGetProperty(item, "previousClose", out var prev) ? JsonSupport.ReadDecimal(prev) : null,
            JsonSupport.TryGetProperty(item, "change", out var change) ? JsonSupport.ReadDecimal(change) : null,
            JsonSupport.TryGetProperty(item, "change_p", out var changeP) ? JsonSupport.ReadDecimal(changeP) : null,
            JsonSupport.TryGetProperty(item, "volume", out var volume) ? JsonSupport.ReadInt64(volume) : null,
            timestamp);
    }

    private static ExtendedQuote ReadExtendedQuote(string fallbackSymbol, JsonElement item)
    {
        decimal? changePercent = null;
        if (JsonSupport.TryGetProperty(item, "changePercent", out var changePercentElement) && changePercentElement.ValueKind != JsonValueKind.Null)
        {
            changePercent = JsonSupport.ReadDecimal(changePercentElement);
        }
        else if (JsonSupport.TryGetProperty(item, "change_p", out var changeP))
        {
            changePercent = JsonSupport.ReadDecimal(changeP);
        }

        DateTime? timestamp = null;
        if (JsonSupport.TryGetProperty(item, "lastTradeTime", out var lastTradeTime) && lastTradeTime.ValueKind != JsonValueKind.Null)
        {
            timestamp = ReadFlexibleTimestamp(lastTradeTime);
        }
        else if (JsonSupport.TryGetProperty(item, "timestamp", out var ts) && ts.ValueKind != JsonValueKind.Null)
        {
            timestamp = ReadFlexibleTimestamp(ts);
        }

        var symbol = JsonSupport.TryGetProperty(item, "symbol", out var symbolElement)
            ? JsonSupport.ReadString(symbolElement) ?? fallbackSymbol
            : fallbackSymbol;

        return new ExtendedQuote(
            symbol,
            JsonSupport.TryGetProperty(item, "lastTradePrice", out var last) ? JsonSupport.ReadDecimal(last) : null,
            JsonSupport.TryGetProperty(item, "bidPrice", out var bid) ? JsonSupport.ReadDecimal(bid) : null,
            JsonSupport.TryGetProperty(item, "askPrice", out var ask) ? JsonSupport.ReadDecimal(ask) : null,
            JsonSupport.TryGetProperty(item, "bidSize", out var bidSize) ? JsonSupport.ReadInt64(bidSize) : null,
            JsonSupport.TryGetProperty(item, "askSize", out var askSize) ? JsonSupport.ReadInt64(askSize) : null,
            JsonSupport.TryGetProperty(item, "change", out var change) ? JsonSupport.ReadDecimal(change) : null,
            changePercent,
            JsonSupport.TryGetProperty(item, "fiftyTwoWeekHigh", out var high52) ? JsonSupport.ReadDecimal(high52) : null,
            JsonSupport.TryGetProperty(item, "fiftyTwoWeekLow", out var low52) ? JsonSupport.ReadDecimal(low52) : null,
            JsonSupport.TryGetProperty(item, "marketCap", out var marketCap) ? JsonSupport.ReadInt64(marketCap) : null,
            timestamp);
    }

    private static DateTime? ReadFlexibleTimestamp(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Number && element.TryGetInt64(out var unix))
        {
            return unix > 10_000_000_000
                ? DateTimeOffset.FromUnixTimeMilliseconds(unix).UtcDateTime
                : DateTimeOffset.FromUnixTimeSeconds(unix).UtcDateTime;
        }

        return JsonSupport.ReadDateTime(element);
    }

    private static List<long> ReadLongArray(JsonElement root, string name)
    {
        var list = new List<long>();
        if (!JsonSupport.TryGetProperty(root, name, out var array) || array.ValueKind != JsonValueKind.Array)
        {
            return list;
        }

        foreach (var item in array.EnumerateArray())
        {
            list.Add(JsonSupport.ReadInt64(item) ?? 0L);
        }

        return list;
    }

    private static List<decimal> ReadDecimalArray(JsonElement root, string name)
    {
        var list = new List<decimal>();
        if (!JsonSupport.TryGetProperty(root, name, out var array) || array.ValueKind != JsonValueKind.Array)
        {
            return list;
        }

        foreach (var item in array.EnumerateArray())
        {
            list.Add(JsonSupport.ReadDecimal(item) ?? 0m);
        }

        return list;
    }

    private static List<string?> ReadStringArray(JsonElement root, string name)
    {
        var list = new List<string?>();
        if (!JsonSupport.TryGetProperty(root, name, out var array) || array.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined || array.ValueKind != JsonValueKind.Array)
        {
            return list;
        }

        foreach (var item in array.EnumerateArray())
        {
            list.Add(JsonSupport.ReadString(item));
        }

        return list;
    }

    private static List<FundamentalsSection> DistinctSections(FundamentalsSection[]? sections)
    {
        if (sections is null || sections.Length == 0)
        {
            return [];
        }

        var seen = new HashSet<FundamentalsSection>();
        var list = new List<FundamentalsSection>();
        foreach (var section in sections)
        {
            if (seen.Add(section))
            {
                list.Add(section);
            }
        }

        return list;
    }

    private static Fundamentals PlaceSingleSection(FundamentalsSection section, JsonElement element, JsonSerializerOptions options)
    {
        return section switch
        {
            FundamentalsSection.General => EmptyFundamentals() with { General = JsonSupport.DeserializeSection<FundamentalsGeneral>(element, options) },
            FundamentalsSection.Highlights => EmptyFundamentals() with { Highlights = JsonSupport.DeserializeSection<FundamentalsHighlights>(element, options) },
            FundamentalsSection.Valuation => EmptyFundamentals() with { Valuation = JsonSupport.DeserializeSection<FundamentalsValuation>(element, options) },
            FundamentalsSection.SharesStats => EmptyFundamentals() with { SharesStats = JsonSupport.DeserializeSection<FundamentalsSharesStats>(element, options) },
            FundamentalsSection.Technicals => EmptyFundamentals() with { Technicals = JsonSupport.DeserializeSection<FundamentalsTechnicals>(element, options) },
            FundamentalsSection.SplitsDividends => EmptyFundamentals() with { SplitsDividends = JsonSupport.DeserializeSection<FundamentalsSplitsDividends>(element, options) },
            FundamentalsSection.AnalystRatings => EmptyFundamentals() with { AnalystRatings = JsonSupport.DeserializeSection<FundamentalsAnalystRatings>(element, options) },
            FundamentalsSection.Holders => EmptyFundamentals() with { Holders = JsonSupport.DeserializeSection<FundamentalsHolders>(element, options) },
            FundamentalsSection.InsiderTransactions => EmptyFundamentals() with { InsiderTransactions = DeserializeInsider(element, options) },
            FundamentalsSection.ESGScores => EmptyFundamentals() with { ESGScores = JsonSupport.DeserializeSection<FundamentalsEsgScores>(element, options) },
            FundamentalsSection.OutstandingShares => EmptyFundamentals() with { OutstandingShares = JsonSupport.DeserializeSection<FundamentalsOutstandingShares>(element, options) },
            FundamentalsSection.Earnings => EmptyFundamentals() with { Earnings = JsonSupport.DeserializeSection<FundamentalsEarnings>(element, options) },
            FundamentalsSection.Financials => EmptyFundamentals() with { Financials = JsonSupport.DeserializeSection<FundamentalsFinancials>(element, options) },
            _ => throw new JsonException("Unsupported fundamentals section."),
        };
    }

    private static IReadOnlyDictionary<string, InsiderTransaction>? DeserializeInsider(JsonElement element, JsonSerializerOptions options)
    {
        if (element.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined || JsonSupport.IsNaSection(element))
        {
            return null;
        }

        return element.Deserialize<Dictionary<string, InsiderTransaction>>(options);
    }

    private static Fundamentals ParseFundamentalsObject(JsonElement root, JsonSerializerOptions options)
    {
        if (root.ValueKind != JsonValueKind.Object)
        {
            throw new JsonException("Fundamentals response must be a JSON object.");
        }

        return new Fundamentals(
            ReadSection<FundamentalsGeneral>(root, "General", options),
            ReadSection<FundamentalsHighlights>(root, "Highlights", options),
            ReadSection<FundamentalsValuation>(root, "Valuation", options),
            ReadSection<FundamentalsSharesStats>(root, "SharesStats", options),
            ReadSection<FundamentalsTechnicals>(root, "Technicals", options),
            ReadSection<FundamentalsSplitsDividends>(root, "SplitsDividends", options),
            ReadSection<FundamentalsAnalystRatings>(root, "AnalystRatings", options),
            ReadSection<FundamentalsHolders>(root, "Holders", options),
            ReadInsider(root, options),
            ReadSection<FundamentalsEsgScores>(root, "ESGScores", options),
            ReadSection<FundamentalsOutstandingShares>(root, "outstandingShares", options),
            ReadSection<FundamentalsEarnings>(root, "Earnings", options),
            ReadSection<FundamentalsFinancials>(root, "Financials", options));
    }

    private static T? ReadSection<T>(JsonElement root, string name, JsonSerializerOptions options)
        where T : class
    {
        if (!JsonSupport.TryGetProperty(root, name, out var element))
        {
            return null;
        }

        return JsonSupport.DeserializeSection<T>(element, options);
    }

    private static IReadOnlyDictionary<string, InsiderTransaction>? ReadInsider(JsonElement root, JsonSerializerOptions options)
    {
        if (!JsonSupport.TryGetProperty(root, "InsiderTransactions", out var element))
        {
            return null;
        }

        return DeserializeInsider(element, options);
    }

    private static Fundamentals EmptyFundamentals()
    {
        return new Fundamentals(null, null, null, null, null, null, null, null, null, null, null, null, null);
    }

    private static EtfHolding ReadHolding(JsonElement item)
    {
        return new EtfHolding(
            JsonSupport.TryGetProperty(item, "Code", out var code) ? JsonSupport.ReadString(code) : null,
            JsonSupport.TryGetProperty(item, "Name", out var name) ? JsonSupport.ReadString(name) : null,
            JsonSupport.TryGetProperty(item, "Assets_%", out var weight) ? JsonSupport.ReadDecimal(weight) : null,
            JsonSupport.TryGetProperty(item, "Shares", out var shares) ? JsonSupport.ReadDecimal(shares) : null,
            JsonSupport.TryGetProperty(item, "Value_USD", out var value) ? JsonSupport.ReadDecimal(value) : null);
    }

    private static TimeOnly? ReadTime(JsonElement element)
    {
        var text = JsonSupport.ReadString(element);
        if (JsonSupport.IsSentinel(text) || text is null)
        {
            return null;
        }

        if (TimeOnly.TryParse(text, CultureInfo.InvariantCulture, out var time))
        {
            return time;
        }

        throw new JsonException("The time value is invalid.");
    }

    private static bool? ReadBool(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Null => null,
            JsonValueKind.String when bool.TryParse(element.GetString(), out var parsed) => parsed,
            _ => null,
        };
    }

    private static IReadOnlyList<ExchangeHoliday> ReadHolidayContainer(JsonElement root, string name, bool earlyClose)
    {
        if (!JsonSupport.TryGetProperty(root, name, out var container) || container.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return [];
        }

        var list = new List<ExchangeHoliday>();
        if (container.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in container.EnumerateArray())
            {
                list.Add(ReadHoliday(item, earlyClose));
            }

            return list;
        }

        if (container.ValueKind != JsonValueKind.Object)
        {
            return [];
        }

        var entries = new List<(string Key, JsonElement Value)>();
        foreach (var property in container.EnumerateObject())
        {
            entries.Add((property.Name, property.Value));
        }

        entries.Sort(CompareHolidayKeys);
        foreach (var entry in entries)
        {
            list.Add(ReadHoliday(entry.Value, earlyClose));
        }

        return list;
    }

    private static int CompareHolidayKeys( (string Key, JsonElement Value) left, (string Key, JsonElement Value) right)
    {
        var leftNumeric = int.TryParse(left.Key, NumberStyles.Integer, CultureInfo.InvariantCulture, out var leftNumber);
        var rightNumeric = int.TryParse(right.Key, NumberStyles.Integer, CultureInfo.InvariantCulture, out var rightNumber);
        if (leftNumeric && rightNumeric)
        {
            return leftNumber.CompareTo(rightNumber);
        }

        return string.CompareOrdinal(left.Key, right.Key);
    }

    private static ExchangeHoliday ReadHoliday(JsonElement item, bool earlyClose)
    {
        return new ExchangeHoliday(
            JsonSupport.TryGetProperty(item, "Holiday", out var holiday) ? JsonSupport.ReadString(holiday) ?? string.Empty : string.Empty,
            JsonSupport.TryGetProperty(item, "Date", out var date) ? JsonSupport.ParseDateOnlyRequired(date) : default,
            JsonSupport.TryGetProperty(item, "Type", out var type) ? JsonSupport.ReadString(type) : null,
            earlyClose && JsonSupport.TryGetProperty(item, "EarlyClose", out var close) ? JsonSupport.ReadString(close) : null);
    }
    #endregion
}
