using EODHDLibrary.Enums;
using EODHDLibrary.Internal;
using EODHDLibrary.Models;

namespace EODHDLibrary;

public sealed partial class EodhdClient
{
    /// <summary>Downloads policy rates across all pages.</summary>
    public Task<Result<IReadOnlyList<PolicyRate>>> GetPolicyRatesAsync(string? code = null, string? country = null, string? centralBank = null, DateOnly? from = null, DateOnly? to = null, int? limit = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ValidatePolicyOrReference(code, country, centralBank, from, to, limit, offset: null, requireOffset: false);
        return SendPagedAsync(BuildPolicyRatesPath(code, country, centralBank, from, to, limit, offset: null), (json, status) => ResponseParsers.ParseDataPage<PolicyRate>(json, _jsonOptions, status), cancellationToken);
    }

    /// <summary>Downloads one raw policy-rates page.</summary>
    public Task<Result<string>> GetPolicyRatesAsJsonAsync(string? code = null, string? country = null, string? centralBank = null, DateOnly? from = null, DateOnly? to = null, int? limit = null, int? offset = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ValidatePolicyOrReference(code, country, centralBank, from, to, limit, offset, requireOffset: true);
        return SendAsJsonAsync(BuildPolicyRatesPath(code, country, centralBank, from, to, limit, offset), cancellationToken);
    }

    /// <summary>Downloads reference rates across all pages.</summary>
    public Task<Result<IReadOnlyList<ReferenceRate>>> GetReferenceRatesAsync(string? code = null, string? currency = null, DateOnly? from = null, DateOnly? to = null, int? limit = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireOptionalString(code, nameof(code));
        ArgumentGuard.RequireOptionalString(currency, nameof(currency));
        ArgumentGuard.RequireDateRange(from, to);
        ArgumentGuard.RequireLimitMax(limit, 100);
        return SendPagedAsync(BuildReferenceRatesPath(code, currency, from, to, limit, offset: null), (json, status) => ResponseParsers.ParseDataPage<ReferenceRate>(json, _jsonOptions, status), cancellationToken);
    }

    /// <summary>Downloads one raw reference-rates page.</summary>
    public Task<Result<string>> GetReferenceRatesAsJsonAsync(string? code = null, string? currency = null, DateOnly? from = null, DateOnly? to = null, int? limit = null, int? offset = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireOptionalString(code, nameof(code));
        ArgumentGuard.RequireOptionalString(currency, nameof(currency));
        ArgumentGuard.RequireDateRange(from, to);
        ArgumentGuard.RequireLimitMax(limit, 100);
        ArgumentGuard.RequireNonNegative(offset, nameof(offset));
        return SendAsJsonAsync(BuildReferenceRatesPath(code, currency, from, to, limit, offset), cancellationToken);
    }

    /// <summary>Downloads funding-stress spreads across all pages.</summary>
    public Task<Result<IReadOnlyList<FundingStressSpread>>> GetFundingStressSpreadsAsync(string? code = null, DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireOptionalString(code, nameof(code));
        ArgumentGuard.RequireDateRange(from, to);
        return SendPagedAsync(BuildFundingStressPath(code, from, to), (json, status) => ResponseParsers.ParseDataPage<FundingStressSpread>(json, _jsonOptions, status), cancellationToken);
    }

    /// <summary>Downloads funding-stress spreads as raw JSON.</summary>
    public Task<Result<string>> GetFundingStressSpreadsAsJsonAsync(string? code = null, DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireOptionalString(code, nameof(code));
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsJsonAsync(BuildFundingStressPath(code, from, to), cancellationToken);
    }

    /// <summary>Downloads upcoming calendar dividends across all pages.</summary>
    public Task<Result<IReadOnlyList<CalendarDividendEvent>>> GetUpcomingDividendsAsync(string? symbol = null, DateOnly? dateEq = null, DateOnly? dateFrom = null, DateOnly? dateTo = null, int? limit = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ValidateUpcomingDividends(symbol, dateEq, dateFrom, dateTo, limit, offset: null, requireOffset: false);
        return SendPagedAsync(BuildUpcomingDividendsPath(symbol, dateEq, dateFrom, dateTo, limit, offset: null), (json, status) => ResponseParsers.ParseDataPage<CalendarDividendEvent>(json, _jsonOptions, status), cancellationToken);
    }

    /// <summary>Downloads one raw upcoming-dividends page.</summary>
    public Task<Result<string>> GetUpcomingDividendsAsJsonAsync(string? symbol = null, DateOnly? dateEq = null, DateOnly? dateFrom = null, DateOnly? dateTo = null, int? limit = null, int? offset = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ValidateUpcomingDividends(symbol, dateEq, dateFrom, dateTo, limit, offset, requireOffset: true);
        return SendAsJsonAsync(BuildUpcomingDividendsPath(symbol, dateEq, dateFrom, dateTo, limit, offset), cancellationToken);
    }

    /// <summary>Downloads upcoming calendar splits.</summary>
    public Task<Result<IReadOnlyList<CalendarSplitEvent>>> GetUpcomingSplitsAsync(IEnumerable<string>? symbols = null, DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireOptionalSymbols(symbols, nameof(symbols));
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsync(BuildUpcomingSplitsPath(symbols, from, to), (json, status) => Result<IReadOnlyList<CalendarSplitEvent>>.Ok(ResponseParsers.ParseCalendarSplits(json), status), cancellationToken);
    }

    /// <summary>Downloads upcoming calendar splits as raw JSON.</summary>
    public Task<Result<string>> GetUpcomingSplitsAsJsonAsync(IEnumerable<string>? symbols = null, DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireOptionalSymbols(symbols, nameof(symbols));
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsJsonAsync(BuildUpcomingSplitsPath(symbols, from, to), cancellationToken);
    }

    /// <summary>Downloads earnings trends.</summary>
    public Task<Result<IReadOnlyList<CalendarEarningsTrend>>> GetEarningsTrendsAsync(IEnumerable<string> symbols, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        var list = ArgumentGuard.RequireSymbols(symbols, nameof(symbols));
        return SendAsync($"calendar/trends?symbols={string.Join(",", list.Select(QueryBuilder.EscapePath))}&fmt=json", (json, status) => Result<IReadOnlyList<CalendarEarningsTrend>>.Ok(ResponseParsers.ParseEarningsTrends(json, _jsonOptions), status), cancellationToken);
    }

    /// <summary>Downloads earnings trends as raw JSON.</summary>
    public Task<Result<string>> GetEarningsTrendsAsJsonAsync(IEnumerable<string> symbols, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        var list = ArgumentGuard.RequireSymbols(symbols, nameof(symbols));
        return SendAsJsonAsync($"calendar/trends?symbols={string.Join(",", list.Select(QueryBuilder.EscapePath))}&fmt=json", cancellationToken);
    }

    /// <summary>Downloads congressional trades across all pages.</summary>
    public Task<Result<IReadOnlyList<CongressionalTrade>>> GetCongressionalTradesAsync(string? symbol = null, string? chamber = null, string? bioguideId = null, string? transactionType = null, DateOnly? transactionDateFrom = null, DateOnly? transactionDateTo = null, DateOnly? disclosureDateFrom = null, DateOnly? disclosureDateTo = null, int? limit = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ValidateCongressional(symbol, chamber, bioguideId, transactionType, transactionDateFrom, transactionDateTo, disclosureDateFrom, disclosureDateTo, limit, offset: null, requireOffset: false);
        return SendPagedAsync(BuildCongressionalPath(symbol, chamber, bioguideId, transactionType, transactionDateFrom, transactionDateTo, disclosureDateFrom, disclosureDateTo, limit, offset: null), (json, status) => ResponseParsers.ParseCongressionalPage(json, status), cancellationToken);
    }

    /// <summary>Downloads one raw congressional-trades page.</summary>
    public Task<Result<string>> GetCongressionalTradesAsJsonAsync(string? symbol = null, string? chamber = null, string? bioguideId = null, string? transactionType = null, DateOnly? transactionDateFrom = null, DateOnly? transactionDateTo = null, DateOnly? disclosureDateFrom = null, DateOnly? disclosureDateTo = null, int? limit = null, int? offset = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ValidateCongressional(symbol, chamber, bioguideId, transactionType, transactionDateFrom, transactionDateTo, disclosureDateFrom, disclosureDateTo, limit, offset, requireOffset: true);
        return SendAsJsonAsync(BuildCongressionalPath(symbol, chamber, bioguideId, transactionType, transactionDateFrom, transactionDateTo, disclosureDateFrom, disclosureDateTo, limit, offset), cancellationToken);
    }

    /// <summary>Downloads commodity historical prices across all pages.</summary>
    public Task<Result<IReadOnlyList<CommodityPrice>>> GetCommodityPricesAsync(string code, CommodityInterval interval = CommodityInterval.Monthly, int? limit = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(code, nameof(code));
        ArgumentGuard.RequireDefined(interval, nameof(interval));
        ArgumentGuard.RequirePositive(limit, nameof(limit));
        return SendPagedAsync(BuildCommodityPath(code, interval, limit, offset: null), (json, status) => ResponseParsers.ParseCommodityPage(json, status), cancellationToken);
    }

    /// <summary>Downloads one raw commodity-prices page.</summary>
    public Task<Result<string>> GetCommodityPricesAsJsonAsync(string code, CommodityInterval interval = CommodityInterval.Monthly, int? limit = null, int? offset = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(code, nameof(code));
        ArgumentGuard.RequireDefined(interval, nameof(interval));
        ArgumentGuard.RequirePositive(limit, nameof(limit));
        ArgumentGuard.RequireNonNegative(offset, nameof(offset));
        return SendAsJsonAsync(BuildCommodityPath(code, interval, limit, offset), cancellationToken);
    }

    /// <summary>Downloads US Treasury rates across all pages.</summary>
    public Task<Result<IReadOnlyList<TreasuryRate>>> GetTreasuryRatesAsync(TreasuryRateSeries series, DateOnly? from = null, DateOnly? to = null, int? year = null, int? limit = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireDefined(series, nameof(series));
        ArgumentGuard.RequireDateRange(from, to);
        ArgumentGuard.RequirePositive(year, nameof(year));
        ArgumentGuard.RequirePositive(limit, nameof(limit));
        return SendPagedAsync(BuildTreasuryPath(series, from, to, year, limit, offset: null), (json, status) => ResponseParsers.ParseTreasuryPage(json, series, status), cancellationToken);
    }

    /// <summary>Downloads one raw US Treasury rates page.</summary>
    public Task<Result<string>> GetTreasuryRatesAsJsonAsync(TreasuryRateSeries series, DateOnly? from = null, DateOnly? to = null, int? year = null, int? limit = null, int? offset = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireDefined(series, nameof(series));
        ArgumentGuard.RequireDateRange(from, to);
        ArgumentGuard.RequirePositive(year, nameof(year));
        ArgumentGuard.RequirePositive(limit, nameof(limit));
        ArgumentGuard.RequireNonNegative(offset, nameof(offset));
        return SendAsJsonAsync(BuildTreasuryPath(series, from, to, year, limit, offset), cancellationToken);
    }

    /// <summary>Downloads economic events.</summary>
    public Task<Result<IReadOnlyList<EconomicEvent>>> GetEconomicEventsAsync(DateOnly? from = null, DateOnly? to = null, string? country = null, string? comparison = null, string? type = null, int? limit = null, int? offset = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ValidateEconomicEvents(from, to, country, comparison, type, limit, offset);
        return SendAsync(BuildEconomicEventsPath(from, to, country, comparison, type, limit, offset), (json, status) => Result<IReadOnlyList<EconomicEvent>>.Ok(ResponseParsers.ParseEconomicEvents(json), status), cancellationToken);
    }

    /// <summary>Downloads economic events as raw JSON.</summary>
    public Task<Result<string>> GetEconomicEventsAsJsonAsync(DateOnly? from = null, DateOnly? to = null, string? country = null, string? comparison = null, string? type = null, int? limit = null, int? offset = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ValidateEconomicEvents(from, to, country, comparison, type, limit, offset);
        return SendAsJsonAsync(BuildEconomicEventsPath(from, to, country, comparison, type, limit, offset), cancellationToken);
    }

    /// <summary>Downloads symbols for an exchange.</summary>
    public Task<Result<IReadOnlyList<SymbolInfo>>> GetExchangeSymbolsAsync(string exchange, bool includeDelisted = false, string? type = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(exchange, nameof(exchange));
        ArgumentGuard.RequireOptionalString(type, nameof(type));
        return SendAsync(BuildExchangeSymbolsPath(exchange, includeDelisted, type), (json, status) => Result<IReadOnlyList<SymbolInfo>>.Ok(ResponseParsers.ParseExchangeSymbols(json), status), cancellationToken);
    }

    /// <summary>Downloads symbols for an exchange as raw JSON.</summary>
    public Task<Result<string>> GetExchangeSymbolsAsJsonAsync(string exchange, bool includeDelisted = false, string? type = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(exchange, nameof(exchange));
        ArgumentGuard.RequireOptionalString(type, nameof(type));
        return SendAsJsonAsync(BuildExchangeSymbolsPath(exchange, includeDelisted, type), cancellationToken);
    }

    /// <summary>Downloads exchange details, trading hours, and holidays.</summary>
    public Task<Result<ExchangeDetails>> GetExchangeDetailsAsync(string exchange, DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(exchange, nameof(exchange));
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsync(BuildExchangeDetailsPath(exchange, from, to), (json, status) => Result<ExchangeDetails>.Ok(ResponseParsers.ParseExchangeDetails(json), status), cancellationToken);
    }

    /// <summary>Downloads exchange details as raw JSON.</summary>
    public Task<Result<string>> GetExchangeDetailsAsJsonAsync(string exchange, DateOnly? from = null, DateOnly? to = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentGuard.RequireString(exchange, nameof(exchange));
        ArgumentGuard.RequireDateRange(from, to);
        return SendAsJsonAsync(BuildExchangeDetailsPath(exchange, from, to), cancellationToken);
    }

    #region private
    private static void ValidatePolicyOrReference(string? code, string? country, string? centralBank, DateOnly? from, DateOnly? to, int? limit, int? offset, bool requireOffset)
    {
        ArgumentGuard.RequireOptionalString(code, nameof(code));
        ArgumentGuard.RequireOptionalString(country, nameof(country));
        ArgumentGuard.RequireOptionalString(centralBank, nameof(centralBank));
        ArgumentGuard.RequireDateRange(from, to);
        ArgumentGuard.RequireLimitMax(limit, 100);
        if (requireOffset)
        {
            ArgumentGuard.RequireNonNegative(offset, nameof(offset));
        }
    }

    private static void ValidateUpcomingDividends(string? symbol, DateOnly? dateEq, DateOnly? dateFrom, DateOnly? dateTo, int? limit, int? offset, bool requireOffset)
    {
        ArgumentGuard.RequireOptionalString(symbol, nameof(symbol));
        if (string.IsNullOrWhiteSpace(symbol) && dateEq is null)
        {
            throw new ArgumentException("At least symbol or dateEq must be provided.");
        }

        ArgumentGuard.RequireDateRange(dateFrom, dateTo);
        ArgumentGuard.RequireLimitMax(limit, 1000);
        if (requireOffset)
        {
            ArgumentGuard.RequireNonNegative(offset, nameof(offset));
        }
    }

    private static void ValidateCongressional(string? symbol, string? chamber, string? bioguideId, string? transactionType, DateOnly? transactionDateFrom, DateOnly? transactionDateTo, DateOnly? disclosureDateFrom, DateOnly? disclosureDateTo, int? limit, int? offset, bool requireOffset)
    {
        ArgumentGuard.RequireOptionalString(symbol, nameof(symbol));
        ArgumentGuard.RequireOptionalString(chamber, nameof(chamber));
        ArgumentGuard.RequireOptionalString(bioguideId, nameof(bioguideId));
        ArgumentGuard.RequireOptionalString(transactionType, nameof(transactionType));
        ArgumentGuard.RequireDateRange(transactionDateFrom, transactionDateTo);
        ArgumentGuard.RequireDateRange(disclosureDateFrom, disclosureDateTo);
        ArgumentGuard.RequirePositive(limit, nameof(limit));
        if (requireOffset)
        {
            ArgumentGuard.RequireNonNegative(offset, nameof(offset));
        }
    }

    private static void ValidateEconomicEvents(DateOnly? from, DateOnly? to, string? country, string? comparison, string? type, int? limit, int? offset)
    {
        ArgumentGuard.RequireDateRange(from, to);
        ArgumentGuard.RequireOptionalString(country, nameof(country));
        ArgumentGuard.RequireOptionalString(comparison, nameof(comparison));
        ArgumentGuard.RequireOptionalString(type, nameof(type));
        ArgumentGuard.RequireLimitMax(limit, 1000);
        ArgumentGuard.RequireOffsetMax(offset, 1000);
    }

    private static string BuildPolicyRatesPath(string? code, string? country, string? centralBank, DateOnly? from, DateOnly? to, int? limit, int? offset)
    {
        return new QueryBuilder("rates/policy-rates")
            .Add("filter[code]", code)
            .Add("filter[country]", country)
            .Add("filter[central_bank]", centralBank)
            .AddDate("filter[from]", from)
            .AddDate("filter[to]", to)
            .Add("page[limit]", limit)
            .Add("page[offset]", offset)
            .Build();
    }

    private static string BuildReferenceRatesPath(string? code, string? currency, DateOnly? from, DateOnly? to, int? limit, int? offset)
    {
        return new QueryBuilder("rates/reference-rates")
            .Add("filter[code]", code)
            .Add("filter[currency]", currency)
            .AddDate("filter[from]", from)
            .AddDate("filter[to]", to)
            .Add("page[limit]", limit)
            .Add("page[offset]", offset)
            .Build();
    }

    private static string BuildFundingStressPath(string? code, DateOnly? from, DateOnly? to)
    {
        return new QueryBuilder("spreads/funding-stress")
            .Add("filter[code]", code)
            .AddDate("filter[from]", from)
            .AddDate("filter[to]", to)
            .Build();
    }

    private static string BuildUpcomingDividendsPath(string? symbol, DateOnly? dateEq, DateOnly? dateFrom, DateOnly? dateTo, int? limit, int? offset)
    {
        return new QueryBuilder("calendar/dividends")
            .Add("filter[symbol]", symbol)
            .AddDate("filter[date_eq]", dateEq)
            .AddDate("filter[date_from]", dateFrom)
            .AddDate("filter[date_to]", dateTo)
            .Add("page[limit]", limit)
            .Add("page[offset]", offset)
            .Build();
    }

    private static string BuildUpcomingSplitsPath(IEnumerable<string>? symbols, DateOnly? from, DateOnly? to)
    {
        var builder = new QueryBuilder("calendar/splits");
        if (symbols is not null)
        {
            builder.Add("symbols", string.Join(",", symbols));
        }

        return builder.AddDate("from", from).AddDate("to", to).Build();
    }

    private static string BuildCongressionalPath(string? symbol, string? chamber, string? bioguideId, string? transactionType, DateOnly? transactionDateFrom, DateOnly? transactionDateTo, DateOnly? disclosureDateFrom, DateOnly? disclosureDateTo, int? limit, int? offset)
    {
        return new QueryBuilder("congressional-trades")
            .Add("symbol", symbol)
            .Add("chamber", chamber)
            .Add("bioguide_id", bioguideId)
            .Add("transaction_type", transactionType)
            .AddDate("transaction_date_from", transactionDateFrom)
            .AddDate("transaction_date_to", transactionDateTo)
            .AddDate("disclosure_date_from", disclosureDateFrom)
            .AddDate("disclosure_date_to", disclosureDateTo)
            .Add("page[limit]", limit)
            .Add("page[offset]", offset)
            .Build();
    }

    private static string BuildCommodityPath(string code, CommodityInterval interval, int? limit, int? offset)
    {
        return new QueryBuilder($"commodities/historical/{QueryBuilder.EscapePath(code)}")
            .Add("interval", CommodityWire(interval))
            .Add("page[limit]", limit)
            .Add("page[offset]", offset)
            .Build();
    }

    private static string BuildTreasuryPath(TreasuryRateSeries series, DateOnly? from, DateOnly? to, int? year, int? limit, int? offset)
    {
        return new QueryBuilder(TreasuryPath(series))
            .AddDate("from", from)
            .AddDate("to", to)
            .Add("filter[year]", year)
            .Add("page[limit]", limit)
            .Add("page[offset]", offset)
            .Build();
    }

    private static string BuildEconomicEventsPath(DateOnly? from, DateOnly? to, string? country, string? comparison, string? type, int? limit, int? offset)
    {
        return new QueryBuilder("economic-events")
            .AddDate("from", from)
            .AddDate("to", to)
            .Add("country", country)
            .Add("comparison", comparison)
            .Add("type", type)
            .Add("limit", limit)
            .Add("offset", offset)
            .Build();
    }

    private static string BuildExchangeSymbolsPath(string exchange, bool includeDelisted, string? type)
    {
        var builder = new QueryBuilder($"exchange-symbol-list/{QueryBuilder.EscapePath(exchange)}");
        if (includeDelisted)
        {
            builder.Add("delisted", "1");
        }

        return builder.Add("type", type).Build();
    }

    private static string BuildExchangeDetailsPath(string exchange, DateOnly? from, DateOnly? to)
    {
        return new QueryBuilder($"exchange-details/{QueryBuilder.EscapePath(exchange)}")
            .AddDate("from", from)
            .AddDate("to", to)
            .Build();
    }
    #endregion
}
