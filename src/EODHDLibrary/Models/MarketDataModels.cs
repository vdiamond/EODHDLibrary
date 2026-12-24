using System.Text.Json.Serialization;

namespace EODHDLibrary.Models;

/// <summary>End-of-day price bar.</summary>
/// <param name="Date">Trading date.</param>
/// <param name="Open">Open price.</param>
/// <param name="High">High price.</param>
/// <param name="Low">Low price.</param>
/// <param name="Close">Close price.</param>
/// <param name="AdjustedClose">Close adjusted for corporate actions.</param>
/// <param name="Volume">Volume.</param>
public sealed record EodPrice(
    DateOnly Date,
    decimal Open,
    decimal High,
    decimal Low,
    decimal Close,
    [property: JsonPropertyName("adjusted_close")] decimal AdjustedClose,
    long Volume);

/// <summary>Intraday price bar.</summary>
/// <param name="Timestamp">Bar timestamp in UTC.</param>
/// <param name="Open">Open price.</param>
/// <param name="High">High price.</param>
/// <param name="Low">Low price.</param>
/// <param name="Close">Close price.</param>
/// <param name="Volume">Volume. JSON <c>null</c> or omitted volume is coerced to 0.</param>
public sealed record IntradayBar(
    DateTime Timestamp,
    decimal Open,
    decimal High,
    decimal Low,
    decimal Close,
    long Volume);

/// <summary>Live or delayed quote.</summary>
/// <param name="Code">Ticker code.</param>
/// <param name="Open">Open price.</param>
/// <param name="High">High price.</param>
/// <param name="Low">Low price.</param>
/// <param name="Close">Last or close price.</param>
/// <param name="PreviousClose">Previous close.</param>
/// <param name="Change">Absolute change.</param>
/// <param name="ChangePercent">Percent change.</param>
/// <param name="Volume">Volume.</param>
/// <param name="Timestamp">Quote timestamp in UTC.</param>
public sealed record LiveQuote(
    string Code,
    decimal? Open,
    decimal? High,
    decimal? Low,
    decimal? Close,
    [property: JsonPropertyName("previousClose")] decimal? PreviousClose,
    decimal? Change,
    [property: JsonPropertyName("change_p")] decimal? ChangePercent,
    long? Volume,
    DateTime? Timestamp);

/// <summary>US extended-hours quote.</summary>
/// <param name="Symbol">Ticker symbol.</param>
/// <param name="Last">Last trade price.</param>
/// <param name="Bid">Bid price.</param>
/// <param name="Ask">Ask price.</param>
/// <param name="BidSize">Bid size.</param>
/// <param name="AskSize">Ask size.</param>
/// <param name="Change">Absolute change.</param>
/// <param name="ChangePercent">Percent change.</param>
/// <param name="High52Week">52-week high.</param>
/// <param name="Low52Week">52-week low.</param>
/// <param name="MarketCap">Market capitalization.</param>
/// <param name="Timestamp">Quote timestamp in UTC.</param>
public sealed record ExtendedQuote(
    string Symbol,
    decimal? Last,
    decimal? Bid,
    decimal? Ask,
    long? BidSize,
    long? AskSize,
    decimal? Change,
    decimal? ChangePercent,
    decimal? High52Week,
    decimal? Low52Week,
    long? MarketCap,
    DateTime? Timestamp);

/// <summary>US tick.</summary>
/// <param name="TimestampMs">Tick timestamp in Unix milliseconds.</param>
/// <param name="Price">Trade price.</param>
/// <param name="Size">Trade size in shares.</param>
/// <param name="ExchangeOrVenue">Exchange or venue code.</param>
public sealed record Tick(
    long TimestampMs,
    decimal Price,
    long Size,
    string? ExchangeOrVenue);

/// <summary>Dividend event.</summary>
/// <param name="Date">Ex-dividend date.</param>
/// <param name="Value">Dividend amount.</param>
/// <param name="Currency">Currency code.</param>
/// <param name="DeclarationDate">Declaration date.</param>
/// <param name="RecordDate">Record date.</param>
/// <param name="PaymentDate">Payment date.</param>
public sealed record Dividend(
    DateOnly Date,
    decimal Value,
    string? Currency,
    DateOnly? DeclarationDate,
    DateOnly? RecordDate,
    DateOnly? PaymentDate);

/// <summary>Split event.</summary>
/// <param name="Date">Split date.</param>
/// <param name="SplitRatio">Split ratio string.</param>
public sealed record Split(
    DateOnly Date,
    [property: JsonPropertyName("split")] string SplitRatio);

/// <summary>Upcoming earnings event.</summary>
/// <param name="Symbol">Ticker symbol.</param>
/// <param name="Date">Report date.</param>
/// <param name="Estimate">Estimated EPS.</param>
/// <param name="Actual">Actual EPS.</param>
public sealed record EarningsEvent(
    string Symbol,
    DateOnly Date,
    decimal? Estimate,
    decimal? Actual);

/// <summary>Upcoming IPO event.</summary>
/// <param name="Symbol">Ticker symbol.</param>
/// <param name="Name">Company name.</param>
/// <param name="Date">IPO start date.</param>
/// <param name="Exchange">Exchange code.</param>
public sealed record IpoEvent(
    string Symbol,
    string? Name,
    DateOnly? Date,
    string? Exchange);

/// <summary>Financial news article.</summary>
/// <param name="Date">Publication timestamp.</param>
/// <param name="Title">Headline.</param>
/// <param name="Content">Article body.</param>
/// <param name="Link">Article URL.</param>
/// <param name="Symbols">Related symbols.</param>
/// <param name="SentimentScore">Sentiment polarity.</param>
public sealed record NewsArticle(
    DateTime Date,
    string Title,
    string? Content,
    string? Link,
    string[]? Symbols,
    decimal? SentimentScore);

/// <summary>Daily sentiment score for a symbol.</summary>
/// <param name="Symbol">Ticker symbol.</param>
/// <param name="Date">Score date.</param>
/// <param name="Score">Normalized sentiment score.</param>
/// <param name="Count">Article count.</param>
public sealed record SentimentScore(
    string Symbol,
    DateOnly Date,
    decimal Score,
    int Count);

/// <summary>Technical indicator value.</summary>
/// <param name="Date">Value date.</param>
/// <param name="Value">Primary indicator value.</param>
/// <param name="Signal">MACD signal line.</param>
/// <param name="Divergence">MACD divergence.</param>
/// <param name="UpperBand">Bollinger upper band.</param>
/// <param name="MiddleBand">Bollinger middle band.</param>
/// <param name="LowerBand">Bollinger lower band.</param>
public sealed record TechnicalValue(
    DateOnly Date,
    decimal? Value,
    decimal? Signal = null,
    decimal? Divergence = null,
    decimal? UpperBand = null,
    decimal? MiddleBand = null,
    decimal? LowerBand = null);

/// <summary>Stock screener row.</summary>
/// <param name="Code">Ticker code.</param>
/// <param name="Name">Instrument name.</param>
/// <param name="Exchange">Exchange code.</param>
/// <param name="MarketCapitalization">Market capitalization.</param>
/// <param name="PeRatio">Price/earnings ratio.</param>
/// <param name="DividendYield">Dividend yield.</param>
public sealed record ScreenerResult(
    string Code,
    string? Name,
    string? Exchange,
    [property: JsonPropertyName("market_capitalization")] decimal? MarketCapitalization,
    [property: JsonPropertyName("pe_ratio")] decimal? PeRatio,
    [property: JsonPropertyName("dividend_yield")] decimal? DividendYield);

/// <summary>ETF holding.</summary>
/// <param name="Symbol">Holding ticker. May be <see langword="null"/>.</param>
/// <param name="Name">Holding name.</param>
/// <param name="Weight">Portfolio weight percent.</param>
/// <param name="Shares">Share count. May be fractional.</param>
/// <param name="MarketValue">Market value in USD.</param>
public sealed record EtfHolding(
    string? Symbol,
    string? Name,
    decimal? Weight,
    decimal? Shares,
    decimal? MarketValue);

/// <summary>Macroeconomic indicator observation.</summary>
/// <param name="Date">Observation date.</param>
/// <param name="Value">Observation value.</param>
/// <param name="Country">Country code.</param>
/// <param name="Indicator">Indicator name.</param>
public sealed record MacroIndicator(
    DateOnly Date,
    decimal Value,
    string Country,
    string Indicator);

/// <summary>Exchange listing.</summary>
/// <param name="Code">Exchange code.</param>
/// <param name="Name">Exchange name.</param>
/// <param name="Country">Country.</param>
/// <param name="Currency">Currency.</param>
public sealed record Exchange(
    string Code,
    string Name,
    string? Country,
    string? Currency);

/// <summary>Ticker search hit.</summary>
/// <param name="Code">Ticker code.</param>
/// <param name="Name">Instrument name.</param>
/// <param name="Exchange">Exchange code.</param>
/// <param name="Type">Instrument type.</param>
public sealed record SearchResult(
    string Code,
    string Name,
    string? Exchange,
    string? Type);

/// <summary>EODHD account usage.</summary>
/// <param name="Name">Account name.</param>
/// <param name="ApiRequests">API requests used.</param>
/// <param name="DailyRateLimit">Daily request limit.</param>
public sealed record UserInfo(
    string Name,
    int ApiRequests,
    int DailyRateLimit);
