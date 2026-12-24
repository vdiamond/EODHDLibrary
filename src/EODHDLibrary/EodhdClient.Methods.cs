using EODHDLibrary.Enums;
using EODHDLibrary.Helpers;
using EODHDLibrary.Internal;
using EODHDLibrary.Models;

namespace EODHDLibrary;

public sealed partial class EodhdClient
{
    /// <summary>Downloads end-of-day historical prices.</summary>
    public Task<Result<IReadOnlyList<EodPrice>>> GetEndOfDayAsync(string symbol, DateOnly? from = null, DateOnly? to = null, EodPeriod period = EodPeriod.Daily, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        ArgumentGuard.RequireDateRange(from, to);
        ArgumentGuard.RequireDefined(period, nameof(period));
        return SendAsync(BuildEndOfDayPath(symbol, from, to, period), (json, status) => Result<IReadOnlyList<EodPrice>>.Ok(ResponseParsers.DeserializeList<EodPrice>(json, _jsonOptions), status), cancellationToken);
    }

    /// <summary>Downloads end-of-day historical prices as raw JSON.</summary>
    public Task<Result<string>> GetEndOfDayAsJsonAsync(string symbol, DateOnly? from = null, DateOnly? to = null, EodPeriod period = EodPeriod.Daily, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        ArgumentGuard.RequireDateRange(from, to);
        ArgumentGuard.RequireDefined(period, nameof(period));
        return SendAsJsonAsync(BuildEndOfDayPath(symbol, from, to, period), cancellationToken);
    }

    /// <summary>Downloads intraday historical bars.</summary>
    public Task<Result<IReadOnlyList<IntradayBar>>> GetIntradayAsync(string symbol, IntradayInterval interval, DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        ArgumentGuard.RequireDefined(interval, nameof(interval));
        ArgumentGuard.RequireDateTimeRange(from, to);
        return SendAsync(BuildIntradayPath(symbol, interval, from, to), (json, status) => Result<IReadOnlyList<IntradayBar>>.Ok(ResponseParsers.ParseIntraday(json), status), cancellationToken);
    }

    /// <summary>Downloads intraday historical bars as raw JSON.</summary>
    public Task<Result<string>> GetIntradayAsJsonAsync(string symbol, IntradayInterval interval, DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        ArgumentGuard.RequireDefined(interval, nameof(interval));
        ArgumentGuard.RequireDateTimeRange(from, to);
        return SendAsJsonAsync(BuildIntradayPath(symbol, interval, from, to), cancellationToken);
    }

    /// <summary>Downloads a single live or delayed quote.</summary>
    public Task<Result<LiveQuote>> GetLiveQuoteAsync(string symbol, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        return SendAsync($"real-time/{QueryBuilder.EscapePath(symbol)}?fmt=json", (json, status) => Result<LiveQuote>.Ok(ResponseParsers.ParseLiveQuote(json, _jsonOptions), status), cancellationToken);
    }

    /// <summary>Downloads a single live or delayed quote as raw JSON.</summary>
    public Task<Result<string>> GetLiveQuoteAsJsonAsync(string symbol, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        return SendAsJsonAsync($"real-time/{QueryBuilder.EscapePath(symbol)}?fmt=json", cancellationToken);
    }

    /// <summary>Downloads live or delayed quotes for one or more symbols.</summary>
    public Task<Result<IReadOnlyList<LiveQuote>>> GetLiveQuotesAsync(IEnumerable<string> symbols, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        var list = ArgumentGuard.RequireSymbols(symbols, nameof(symbols));
        return SendAsync(BuildLiveQuotesPath(list), (json, status) => Result<IReadOnlyList<LiveQuote>>.Ok(ResponseParsers.ParseLiveQuotes(json), status), cancellationToken);
    }

    /// <summary>Downloads live or delayed quotes as raw JSON.</summary>
    public Task<Result<string>> GetLiveQuotesAsJsonAsync(IEnumerable<string> symbols, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        var list = ArgumentGuard.RequireSymbols(symbols, nameof(symbols));
        return SendAsJsonAsync(BuildLiveQuotesPath(list), cancellationToken);
    }

    /// <summary>Downloads US extended-hours quotes.</summary>
    public Task<Result<IReadOnlyList<ExtendedQuote>>> GetExtendedQuotesAsync(IEnumerable<string> symbols, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        var list = ArgumentGuard.RequireSymbols(symbols, nameof(symbols));
        return SendAsync($"us-quote-delayed?s={string.Join(",", list.Select(QueryBuilder.EscapePath))}&fmt=json", (json, status) => Result<IReadOnlyList<ExtendedQuote>>.Ok(ResponseParsers.ParseExtendedQuotes(json), status), cancellationToken);
    }

    /// <summary>Downloads US extended-hours quotes as raw JSON.</summary>
    public Task<Result<string>> GetExtendedQuotesAsJsonAsync(IEnumerable<string> symbols, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        var list = ArgumentGuard.RequireSymbols(symbols, nameof(symbols));
        return SendAsJsonAsync($"us-quote-delayed?s={string.Join(",", list.Select(QueryBuilder.EscapePath))}&fmt=json", cancellationToken);
    }

    /// <summary>Downloads US tick data.</summary>
    public Task<Result<IReadOnlyList<Tick>>> GetTicksAsync(string symbol, long fromUnix, long toUnix, int? limit = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        ArgumentGuard.RequireUnixRange(fromUnix, toUnix);
        ArgumentGuard.RequirePositive(limit, nameof(limit));
        return SendAsync(BuildTicksPath(symbol, fromUnix, toUnix, limit), (json, status) => ResponseParsers.ParseTicks(json, status), cancellationToken);
    }

    /// <summary>Downloads US tick data as raw JSON.</summary>
    public Task<Result<string>> GetTicksAsJsonAsync(string symbol, long fromUnix, long toUnix, int? limit = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        ArgumentGuard.RequireUnixRange(fromUnix, toUnix);
        ArgumentGuard.RequirePositive(limit, nameof(limit));
        return SendAsJsonAsync(BuildTicksPath(symbol, fromUnix, toUnix, limit), cancellationToken);
    }

    /// <summary>Downloads historical dividends.</summary>
    public Task<Result<IReadOnlyList<Dividend>>> GetDividendsAsync(string symbol, DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsync(BuildDatedSymbolPath("div", symbol, from, to), (json, status) => Result<IReadOnlyList<Dividend>>.Ok(ResponseParsers.DeserializeList<Dividend>(json, _jsonOptions), status), cancellationToken);
    }

    /// <summary>Downloads historical dividends as raw JSON.</summary>
    public Task<Result<string>> GetDividendsAsJsonAsync(string symbol, DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsJsonAsync(BuildDatedSymbolPath("div", symbol, from, to), cancellationToken);
    }

    /// <summary>Downloads historical splits.</summary>
    public Task<Result<IReadOnlyList<Split>>> GetSplitsAsync(string symbol, DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsync(BuildDatedSymbolPath("splits", symbol, from, to), (json, status) => Result<IReadOnlyList<Split>>.Ok(ResponseParsers.DeserializeList<Split>(json, _jsonOptions), status), cancellationToken);
    }

    /// <summary>Downloads historical splits as raw JSON.</summary>
    public Task<Result<string>> GetSplitsAsJsonAsync(string symbol, DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsJsonAsync(BuildDatedSymbolPath("splits", symbol, from, to), cancellationToken);
    }

    /// <summary>Downloads company fundamentals.</summary>
    public Task<Result<Fundamentals>> GetFundamentalsAsync(string symbol, FundamentalsSection[]? sections = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        ArgumentGuard.RequireSections(sections);
        return SendAsync(BuildFundamentalsPath(symbol, sections), (json, status) => Result<Fundamentals>.Ok(ResponseParsers.ParseFundamentals(json, sections, _jsonOptions), status), cancellationToken);
    }

    /// <summary>Downloads company fundamentals as raw JSON.</summary>
    public Task<Result<string>> GetFundamentalsAsJsonAsync(string symbol, FundamentalsSection[]? sections = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        ArgumentGuard.RequireSections(sections);
        return SendAsJsonAsync(BuildFundamentalsPath(symbol, sections), cancellationToken);
    }

    /// <summary>Downloads upcoming earnings.</summary>
    public Task<Result<IReadOnlyList<EarningsEvent>>> GetUpcomingEarningsAsync(DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsync(BuildCalendarPath("calendar/earnings", from, to), (json, status) => Result<IReadOnlyList<EarningsEvent>>.Ok(ResponseParsers.ParseEarnings(json), status), cancellationToken);
    }

    /// <summary>Downloads upcoming earnings as raw JSON.</summary>
    public Task<Result<string>> GetUpcomingEarningsAsJsonAsync(DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsJsonAsync(BuildCalendarPath("calendar/earnings", from, to), cancellationToken);
    }

    /// <summary>Downloads upcoming IPOs.</summary>
    public Task<Result<IReadOnlyList<IpoEvent>>> GetUpcomingIposAsync(DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsync(BuildCalendarPath("calendar/ipos", from, to), (json, status) => Result<IReadOnlyList<IpoEvent>>.Ok(ResponseParsers.ParseIpos(json), status), cancellationToken);
    }

    /// <summary>Downloads upcoming IPOs as raw JSON.</summary>
    public Task<Result<string>> GetUpcomingIposAsJsonAsync(DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsJsonAsync(BuildCalendarPath("calendar/ipos", from, to), cancellationToken);
    }

    /// <summary>Downloads financial news.</summary>
    public Task<Result<IReadOnlyList<NewsArticle>>> GetNewsAsync(string? symbol = null, DateOnly? from = null, DateOnly? to = null, int? limit = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireOptionalString(symbol, nameof(symbol));
        ArgumentGuard.RequireDateRange(from, to);
        ArgumentGuard.RequirePositive(limit, nameof(limit));
        return SendAsync(BuildNewsPath(symbol, from, to, limit), (json, status) => Result<IReadOnlyList<NewsArticle>>.Ok(ResponseParsers.ParseNews(json), status), cancellationToken);
    }

    /// <summary>Downloads financial news as raw JSON.</summary>
    public Task<Result<string>> GetNewsAsJsonAsync(string? symbol = null, DateOnly? from = null, DateOnly? to = null, int? limit = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireOptionalString(symbol, nameof(symbol));
        ArgumentGuard.RequireDateRange(from, to);
        ArgumentGuard.RequirePositive(limit, nameof(limit));
        return SendAsJsonAsync(BuildNewsPath(symbol, from, to, limit), cancellationToken);
    }

    /// <summary>Downloads sentiment scores for a symbol.</summary>
    public Task<Result<IReadOnlyList<SentimentScore>>> GetSentimentsAsync(string symbol, DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsync(BuildSentimentsPath(symbol, from, to), (json, status) => Result<IReadOnlyList<SentimentScore>>.Ok(ResponseParsers.ParseSentiments(json), status), cancellationToken);
    }

    /// <summary>Downloads sentiment scores as raw JSON.</summary>
    public Task<Result<string>> GetSentimentsAsJsonAsync(string symbol, DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsJsonAsync(BuildSentimentsPath(symbol, from, to), cancellationToken);
    }

    /// <summary>Downloads technical indicator values.</summary>
    public Task<Result<IReadOnlyList<TechnicalValue>>> GetTechnicalAsync(string symbol, TechnicalFunction function, int? period = null, DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        ArgumentGuard.RequireDefined(function, nameof(function));
        ArgumentGuard.RequirePositive(period, nameof(period));
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsync(BuildTechnicalPath(symbol, function, period, from, to), (json, status) => Result<IReadOnlyList<TechnicalValue>>.Ok(ResponseParsers.ParseTechnical(json, function), status), cancellationToken);
    }

    /// <summary>Downloads technical indicator values as raw JSON.</summary>
    public Task<Result<string>> GetTechnicalAsJsonAsync(string symbol, TechnicalFunction function, int? period = null, DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(symbol, nameof(symbol));
        ArgumentGuard.RequireDefined(function, nameof(function));
        ArgumentGuard.RequirePositive(period, nameof(period));
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsJsonAsync(BuildTechnicalPath(symbol, function, period, from, to), cancellationToken);
    }

    /// <summary>Runs the stock screener.</summary>
    public Task<Result<IReadOnlyList<ScreenerResult>>> ScreenAsync(IEnumerable<ScreenerFilter>? filters = null, ScreenerSortField? sortField = null, SortDirection sortDirection = SortDirection.Desc, int limit = 50, int offset = 0, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequirePositive(limit, nameof(limit));
        ArgumentGuard.RequireNonNegative(offset, nameof(offset));
        ArgumentGuard.RequireDefined(sortDirection, nameof(sortDirection));
        if (sortField is not null)
        {
            ArgumentGuard.RequireDefined(sortField.Value, nameof(sortField));
        }

        return SendAsync(BuildScreenerPath(filters, sortField, sortDirection, limit, offset), (json, status) => Result<IReadOnlyList<ScreenerResult>>.Ok(ResponseParsers.ParseScreener(json, _jsonOptions), status), cancellationToken);
    }

    /// <summary>Runs the stock screener and returns raw JSON.</summary>
    public Task<Result<string>> ScreenAsJsonAsync(IEnumerable<ScreenerFilter>? filters = null, ScreenerSortField? sortField = null, SortDirection sortDirection = SortDirection.Desc, int limit = 50, int offset = 0, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequirePositive(limit, nameof(limit));
        ArgumentGuard.RequireNonNegative(offset, nameof(offset));
        ArgumentGuard.RequireDefined(sortDirection, nameof(sortDirection));
        if (sortField is not null)
        {
            ArgumentGuard.RequireDefined(sortField.Value, nameof(sortField));
        }

        return SendAsJsonAsync(BuildScreenerPath(filters, sortField, sortDirection, limit, offset), cancellationToken);
    }

    /// <summary>Downloads ETF holdings.</summary>
    public Task<Result<IReadOnlyList<EtfHolding>>> GetEtfHoldingsAsync(string etfSymbol, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(etfSymbol, nameof(etfSymbol));
        return SendAsync($"etf/holdings/{QueryBuilder.EscapePath(etfSymbol)}?fmt=json", (json, status) => ResponseParsers.ParseEtfHoldings(json, status), cancellationToken);
    }

    /// <summary>Downloads ETF holdings as raw JSON.</summary>
    public Task<Result<string>> GetEtfHoldingsAsJsonAsync(string etfSymbol, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(etfSymbol, nameof(etfSymbol));
        return SendAsJsonAsync($"etf/holdings/{QueryBuilder.EscapePath(etfSymbol)}?fmt=json", cancellationToken);
    }

    /// <summary>Downloads a macroeconomic indicator series.</summary>
    public Task<Result<IReadOnlyList<MacroIndicator>>> GetMacroIndicatorAsync(string country, string indicator, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(country, nameof(country));
        ArgumentGuard.RequireString(indicator, nameof(indicator));
        return SendAsync($"macro-indicator/{QueryBuilder.EscapePath(country)}?indicator={Uri.EscapeDataString(indicator)}&fmt=json", (json, status) => Result<IReadOnlyList<MacroIndicator>>.Ok(ResponseParsers.ParseMacro(json, country, indicator), status), cancellationToken);
    }

    /// <summary>Downloads a macroeconomic indicator series as raw JSON.</summary>
    public Task<Result<string>> GetMacroIndicatorAsJsonAsync(string country, string indicator, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(country, nameof(country));
        ArgumentGuard.RequireString(indicator, nameof(indicator));
        return SendAsJsonAsync($"macro-indicator/{QueryBuilder.EscapePath(country)}?indicator={Uri.EscapeDataString(indicator)}&fmt=json", cancellationToken);
    }

    /// <summary>Downloads the exchange list.</summary>
    public Task<Result<IReadOnlyList<Exchange>>> GetExchangesAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        return SendAsync("exchanges-list?fmt=json", (json, status) => Result<IReadOnlyList<Exchange>>.Ok(ResponseParsers.DeserializeList<Exchange>(json, _jsonOptions), status), cancellationToken);
    }

    /// <summary>Downloads the exchange list as raw JSON.</summary>
    public Task<Result<string>> GetExchangesAsJsonAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        return SendAsJsonAsync("exchanges-list?fmt=json", cancellationToken);
    }

    /// <summary>Searches tickers.</summary>
    public Task<Result<IReadOnlyList<SearchResult>>> SearchAsync(string query, int? limit = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(query, nameof(query));
        ArgumentGuard.RequirePositive(limit, nameof(limit));
        return SendAsync(BuildSearchPath(query, limit), (json, status) => Result<IReadOnlyList<SearchResult>>.Ok(ResponseParsers.DeserializeList<SearchResult>(json, _jsonOptions), status), cancellationToken);
    }

    /// <summary>Searches tickers and returns raw JSON.</summary>
    public Task<Result<string>> SearchAsJsonAsync(string query, int? limit = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(query, nameof(query));
        ArgumentGuard.RequirePositive(limit, nameof(limit));
        return SendAsJsonAsync(BuildSearchPath(query, limit), cancellationToken);
    }

    /// <summary>Downloads account usage information.</summary>
    public Task<Result<UserInfo>> GetUserInfoAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        return SendAsync("user?fmt=json", (json, status) => Result<UserInfo>.Ok(ResponseParsers.Deserialize<UserInfo>(json, _jsonOptions), status), cancellationToken);
    }

    /// <summary>Downloads account usage information as raw JSON.</summary>
    public Task<Result<string>> GetUserInfoAsJsonAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        return SendAsJsonAsync("user?fmt=json", cancellationToken);
    }

    #region private
    private static string BuildEndOfDayPath(string symbol, DateOnly? from, DateOnly? to, EodPeriod period)
    {
        return new QueryBuilder($"eod/{QueryBuilder.EscapePath(symbol)}")
            .Add("period", PeriodWire(period))
            .AddDate("from", from)
            .AddDate("to", to)
            .Build();
    }

    private static string BuildIntradayPath(string symbol, IntradayInterval interval, DateTime? from, DateTime? to)
    {
        return new QueryBuilder($"intraday/{QueryBuilder.EscapePath(symbol)}")
            .Add("interval", IntervalWire(interval))
            .AddUnix("from", from)
            .AddUnix("to", to)
            .Build();
    }

    private static string BuildLiveQuotesPath(IReadOnlyList<string> symbols)
    {
        var path = $"real-time/{QueryBuilder.EscapePath(symbols[0])}";
        if (symbols.Count == 1)
        {
            return path + "?fmt=json";
        }

        return path + "?s=" + string.Join(",", symbols.Skip(1).Select(QueryBuilder.EscapePath)) + "&fmt=json";
    }

    private static string BuildTicksPath(string symbol, long fromUnix, long toUnix, int? limit)
    {
        var path = $"ticks/?s={Uri.EscapeDataString(symbol)}&from={fromUnix}&to={toUnix}";
        if (limit is not null)
        {
            path += "&limit=" + limit.Value;
        }

        return path + "&fmt=json";
    }

    private static string BuildDatedSymbolPath(string endpoint, string symbol, DateOnly? from, DateOnly? to)
    {
        return new QueryBuilder($"{endpoint}/{QueryBuilder.EscapePath(symbol)}")
            .AddDate("from", from)
            .AddDate("to", to)
            .Build();
    }

    private static string BuildFundamentalsPath(string symbol, FundamentalsSection[]? sections)
    {
        var builder = new QueryBuilder($"fundamentals/{QueryBuilder.EscapePath(symbol)}");
        var filter = FundamentalsFilter.Build(sections);
        if (!string.IsNullOrEmpty(filter))
        {
            builder.Add("filter", filter);
        }

        return builder.Build();
    }

    private static string BuildCalendarPath(string endpoint, DateOnly? from, DateOnly? to)
    {
        return new QueryBuilder(endpoint).AddDate("from", from).AddDate("to", to).Build();
    }

    private static string BuildNewsPath(string? symbol, DateOnly? from, DateOnly? to, int? limit)
    {
        return new QueryBuilder("news")
            .Add("s", symbol)
            .AddDate("from", from)
            .AddDate("to", to)
            .Add("limit", limit)
            .Build();
    }

    private static string BuildSentimentsPath(string symbol, DateOnly? from, DateOnly? to)
    {
        return new QueryBuilder("sentiments")
            .Add("s", symbol)
            .AddDate("from", from)
            .AddDate("to", to)
            .Build();
    }

    private static string BuildTechnicalPath(string symbol, TechnicalFunction function, int? period, DateOnly? from, DateOnly? to)
    {
        return new QueryBuilder($"technical/{QueryBuilder.EscapePath(symbol)}")
            .Add("function", TechnicalWire(function))
            .Add("period", period)
            .AddDate("from", from)
            .AddDate("to", to)
            .Build();
    }

    private static string BuildScreenerPath(IEnumerable<ScreenerFilter>? filters, ScreenerSortField? sortField, SortDirection sortDirection, int limit, int offset)
    {
        var builder = new QueryBuilder("screener")
            .Add("limit", limit)
            .Add("offset", offset);
        if (filters is not null)
        {
            builder.Add("filters", ScreenerFilterBuilder.ToJson(filters));
        }

        if (sortField is not null)
        {
            builder.Add("sort", ScreenerFilterBuilder.SortString(sortField.Value, sortDirection));
        }

        return builder.Build();
    }

    private static string BuildSearchPath(string query, int? limit)
    {
        return new QueryBuilder($"search/{Uri.EscapeDataString(query)}").Add("limit", limit).Build();
    }
    #endregion
}
