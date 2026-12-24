using System.Text.Json.Serialization;

namespace EODHDLibrary.Models;

/// <summary>Central-bank policy rate observation.</summary>
/// <param name="Date">Observation date.</param>
/// <param name="Code">Rate code.</param>
/// <param name="Country">Country.</param>
/// <param name="CentralBank">Central bank code.</param>
/// <param name="Rate">Rate value.</param>
/// <param name="Source">Source name.</param>
/// <param name="SourceSeriesId">Source series identifier.</param>
public sealed record PolicyRate(
    DateOnly Date,
    string Code,
    string? Country,
    [property: JsonPropertyName("central_bank")] string? CentralBank,
    decimal Rate,
    string? Source,
    [property: JsonPropertyName("source_series_id")] string? SourceSeriesId);

/// <summary>NY Fed reference-rate percentiles.</summary>
/// <param name="P1">1st percentile.</param>
/// <param name="P25">25th percentile.</param>
/// <param name="P75">75th percentile.</param>
/// <param name="P99">99th percentile.</param>
public sealed record ReferenceRatePercentiles(
    decimal? P1,
    decimal? P25,
    decimal? P75,
    decimal? P99);

/// <summary>Reference rate observation.</summary>
/// <param name="Date">Observation date.</param>
/// <param name="Code">Rate code.</param>
/// <param name="Currency">Currency.</param>
/// <param name="RateType">Rate type.</param>
/// <param name="Rate">Rate value.</param>
/// <param name="Source">Source name.</param>
/// <param name="SourceSeriesId">Source series identifier.</param>
/// <param name="Percentiles">NY Fed percentiles, when present.</param>
/// <param name="VolumeBillionUsd">Volume in billions of USD.</param>
public sealed record ReferenceRate(
    DateOnly Date,
    string Code,
    string? Currency,
    [property: JsonPropertyName("rate_type")] string? RateType,
    decimal Rate,
    string? Source,
    [property: JsonPropertyName("source_series_id")] string? SourceSeriesId,
    ReferenceRatePercentiles? Percentiles,
    [property: JsonPropertyName("volume_billion_usd")] decimal? VolumeBillionUsd);

/// <summary>Funding-stress spread observation.</summary>
/// <param name="Date">Observation date.</param>
/// <param name="Code">Spread code.</param>
/// <param name="ValueBps">Spread in basis points.</param>
/// <param name="Formula">Spread formula.</param>
/// <param name="LegA">First leg code.</param>
/// <param name="LegB">Second leg code.</param>
/// <param name="LegARate">First leg rate.</param>
/// <param name="LegBRate">Second leg rate.</param>
public sealed record FundingStressSpread(
    DateOnly Date,
    string Code,
    [property: JsonPropertyName("value_bps")] decimal ValueBps,
    string? Formula,
    [property: JsonPropertyName("leg_a")] string? LegA,
    [property: JsonPropertyName("leg_b")] string? LegB,
    [property: JsonPropertyName("leg_a_rate")] decimal? LegARate,
    [property: JsonPropertyName("leg_b_rate")] decimal? LegBRate);

/// <summary>Upcoming calendar dividend.</summary>
/// <param name="Symbol">Ticker symbol.</param>
/// <param name="Date">Dividend date.</param>
public sealed record CalendarDividendEvent(
    string Symbol,
    DateOnly Date);

/// <summary>Upcoming calendar split.</summary>
/// <param name="Symbol">Ticker symbol.</param>
/// <param name="SplitDate">Split date.</param>
/// <param name="IsOptionable">Whether the symbol is optionable.</param>
/// <param name="OldShares">Old share count.</param>
/// <param name="NewShares">New share count.</param>
public sealed record CalendarSplitEvent(
    string Symbol,
    DateOnly SplitDate,
    bool? IsOptionable,
    decimal? OldShares,
    decimal? NewShares);

/// <summary>Flattened calendar earnings-trend row.</summary>
/// <param name="Symbol">Ticker symbol.</param>
/// <param name="Trend">Trend entry.</param>
public sealed record CalendarEarningsTrend(
    string Symbol,
    EarningsTrendEntry Trend);

/// <summary>Congressional trade.</summary>
/// <param name="Symbol">Asset symbol. May be <see langword="null"/>.</param>
/// <param name="Representative">Member full name.</param>
/// <param name="TransactionDate">Transaction date.</param>
/// <param name="TransactionType">Transaction type.</param>
/// <param name="AmountRange">Disclosed amount range.</param>
/// <param name="Chamber">Chamber.</param>
/// <param name="DisclosureDate">Disclosure date.</param>
/// <param name="Party">Party.</param>
/// <param name="State">State.</param>
/// <param name="FilingUrl">Filing URL.</param>
public sealed record CongressionalTrade(
    string? Symbol,
    string Representative,
    DateOnly TransactionDate,
    string TransactionType,
    string? AmountRange,
    string? Chamber = null,
    DateOnly? DisclosureDate = null,
    string? Party = null,
    string? State = null,
    string? FilingUrl = null);

/// <summary>Commodity historical price.</summary>
/// <param name="Date">Observation date.</param>
/// <param name="Price">Price.</param>
public sealed record CommodityPrice(
    DateOnly Date,
    decimal Price);

/// <summary>US Treasury rate for one date and tenor.</summary>
/// <param name="Date">Observation date.</param>
/// <param name="Maturity">Tenor or rate type.</param>
/// <param name="Yield">Yield or rate.</param>
public sealed record TreasuryRate(
    DateOnly Date,
    string Maturity,
    decimal Yield);

/// <summary>Economic calendar event.</summary>
/// <param name="Date">Event date.</param>
/// <param name="Country">Country code.</param>
/// <param name="Event">Event name.</param>
/// <param name="Actual">Actual value.</param>
/// <param name="Forecast">Forecast value.</param>
/// <param name="Previous">Previous value.</param>
/// <param name="Comparison">Comparison basis.</param>
/// <param name="Period">Period label.</param>
/// <param name="Change">Change.</param>
/// <param name="ChangePercentage">Change percentage.</param>
public sealed record EconomicEvent(
    DateOnly Date,
    string Country,
    string Event,
    decimal? Actual,
    decimal? Forecast,
    decimal? Previous,
    string? Comparison = null,
    string? Period = null,
    decimal? Change = null,
    decimal? ChangePercentage = null);

/// <summary>Exchange symbol.</summary>
/// <param name="Code">Ticker code.</param>
/// <param name="Name">Instrument name.</param>
/// <param name="Exchange">Exchange code.</param>
/// <param name="Type">Instrument type.</param>
/// <param name="Isin">ISIN. <c>n/a</c> is mapped to <see langword="null"/>.</param>
/// <param name="Country">Country.</param>
/// <param name="Currency">Currency.</param>
public sealed record SymbolInfo(
    string Code,
    string Name,
    string? Exchange,
    string? Type,
    string? Isin,
    string? Country = null,
    string? Currency = null);

/// <summary>Exchange trading hours.</summary>
/// <param name="Exchange">Exchange code.</param>
/// <param name="Open">Open time.</param>
/// <param name="Close">Close time.</param>
/// <param name="Timezone">IANA timezone.</param>
public sealed record TradingHours(
    string Exchange,
    TimeOnly? Open,
    TimeOnly? Close,
    string? Timezone);

/// <summary>Exchange holiday or early-close day.</summary>
/// <param name="Name">Holiday name.</param>
/// <param name="Date">Holiday date.</param>
/// <param name="Type">Holiday type.</param>
/// <param name="CloseTime">Early-close time as <c>HH:mm</c>, or <see langword="null"/> for a full holiday.</param>
public sealed record ExchangeHoliday(
    string Name,
    DateOnly Date,
    string? Type,
    string? CloseTime = null);

/// <summary>Exchange details, trading hours, and holidays.</summary>
/// <param name="Code">Exchange code.</param>
/// <param name="Name">Exchange name.</param>
/// <param name="OperatingMic">Operating MIC.</param>
/// <param name="Country">Country.</param>
/// <param name="Currency">Currency.</param>
/// <param name="Timezone">IANA timezone.</param>
/// <param name="IsOpen">Whether the exchange is currently open.</param>
/// <param name="TradingHours">Trading hours.</param>
/// <param name="Holidays">Holidays.</param>
/// <param name="EarlyCloseDays">Early-close days.</param>
/// <param name="ActiveTickers">Active ticker count.</param>
/// <param name="UpdatedTickers">Updated ticker count.</param>
public sealed record ExchangeDetails(
    string Code,
    string Name,
    string? OperatingMic,
    string? Country,
    string? Currency,
    string? Timezone,
    bool? IsOpen,
    TradingHours? TradingHours,
    IReadOnlyList<ExchangeHoliday> Holidays,
    IReadOnlyList<ExchangeHoliday> EarlyCloseDays,
    int? ActiveTickers,
    int? UpdatedTickers);
