namespace EODHDLibrary.Enums;

/// <summary>End-of-day bar period.</summary>
public enum EodPeriod
{
    /// <summary>Daily bars (<c>d</c>).</summary>
    Daily,

    /// <summary>Weekly bars (<c>w</c>).</summary>
    Weekly,

    /// <summary>Monthly bars (<c>m</c>).</summary>
    Monthly,
}

/// <summary>Intraday bar interval.</summary>
public enum IntradayInterval
{
    /// <summary>One-minute bars (<c>1m</c>).</summary>
    OneMinute,

    /// <summary>Five-minute bars (<c>5m</c>).</summary>
    FiveMinutes,

    /// <summary>One-hour bars (<c>1h</c>).</summary>
    OneHour,
}

/// <summary>Technical indicator function.</summary>
public enum TechnicalFunction
{
    /// <summary>Simple moving average (<c>sma</c>).</summary>
    Sma,

    /// <summary>Exponential moving average (<c>ema</c>).</summary>
    Ema,

    /// <summary>Relative strength index (<c>rsi</c>).</summary>
    Rsi,

    /// <summary>Moving average convergence/divergence (<c>macd</c>).</summary>
    Macd,

    /// <summary>Bollinger bands (<c>bbands</c>).</summary>
    BollingerBands,
}

/// <summary>Fundamentals response section.</summary>
public enum FundamentalsSection
{
    /// <summary>General company information.</summary>
    General,

    /// <summary>Highlight metrics.</summary>
    Highlights,

    /// <summary>Valuation metrics.</summary>
    Valuation,

    /// <summary>Share statistics.</summary>
    SharesStats,

    /// <summary>Technical metrics.</summary>
    Technicals,

    /// <summary>Splits and dividends.</summary>
    SplitsDividends,

    /// <summary>Analyst ratings.</summary>
    AnalystRatings,

    /// <summary>Institutional and fund holders.</summary>
    Holders,

    /// <summary>Insider transactions.</summary>
    InsiderTransactions,

    /// <summary>ESG scores.</summary>
    ESGScores,

    /// <summary>Outstanding shares. Wire name is <c>outstandingShares</c>.</summary>
    OutstandingShares,

    /// <summary>Earnings history, trend, and annual figures.</summary>
    Earnings,

    /// <summary>Financial statements.</summary>
    Financials,
}

/// <summary>Stock screener sort field.</summary>
public enum ScreenerSortField
{
    /// <summary>Market capitalization (<c>market_capitalization</c>).</summary>
    MarketCapitalization,

    /// <summary>Earnings per share (<c>earnings_share</c>).</summary>
    EarningsShare,

    /// <summary>Dividend yield (<c>dividend_yield</c>).</summary>
    DividendYield,

    /// <summary>One-day refund percent (<c>refund_1d_p</c>).</summary>
    Refund1dPercent,

    /// <summary>Five-day refund percent (<c>refund_5d_p</c>).</summary>
    Refund5dPercent,

    /// <summary>Adjusted close (<c>adjusted_close</c>).</summary>
    AdjustedClose,

    /// <summary>One-day average volume (<c>avgvol_1d</c>).</summary>
    AvgVol1d,

    /// <summary>200-day average volume (<c>avgvol_200d</c>).</summary>
    AvgVol200d,
}

/// <summary>Sort direction.</summary>
public enum SortDirection
{
    /// <summary>Ascending (<c>asc</c>).</summary>
    Asc,

    /// <summary>Descending (<c>desc</c>).</summary>
    Desc,
}

/// <summary>Stock screener filter field.</summary>
public enum ScreenerField
{
    /// <summary>Market capitalization (<c>market_capitalization</c>).</summary>
    MarketCapitalization,

    /// <summary>Earnings per share (<c>earnings_share</c>).</summary>
    EarningsShare,

    /// <summary>Dividend yield (<c>dividend_yield</c>).</summary>
    DividendYield,

    /// <summary>One-day refund percent (<c>refund_1d_p</c>).</summary>
    Refund1dPercent,

    /// <summary>Five-day refund percent (<c>refund_5d_p</c>).</summary>
    Refund5dPercent,

    /// <summary>Adjusted close (<c>adjusted_close</c>).</summary>
    AdjustedClose,

    /// <summary>One-day average volume (<c>avgvol_1d</c>).</summary>
    AvgVol1d,

    /// <summary>200-day average volume (<c>avgvol_200d</c>).</summary>
    AvgVol200d,

    /// <summary>Ticker code (<c>code</c>).</summary>
    Code,

    /// <summary>Instrument name (<c>name</c>).</summary>
    Name,

    /// <summary>Exchange code (<c>exchange</c>).</summary>
    Exchange,

    /// <summary>Sector (<c>sector</c>).</summary>
    Sector,

    /// <summary>Industry (<c>industry</c>).</summary>
    Industry,
}

/// <summary>Stock screener comparison operator.</summary>
public enum FilterOperator
{
    /// <summary>Equal (<c>=</c>).</summary>
    Equal,

    /// <summary>Not equal (<c>!=</c>).</summary>
    NotEqual,

    /// <summary>Greater than (<c>&gt;</c>).</summary>
    GreaterThan,

    /// <summary>Greater than or equal (<c>&gt;=</c>).</summary>
    GreaterOrEqual,

    /// <summary>Less than (<c>&lt;</c>).</summary>
    LessThan,

    /// <summary>Less than or equal (<c>&lt;=</c>).</summary>
    LessOrEqual,

    /// <summary>Match (<c>match</c>).</summary>
    Match,
}

/// <summary>Commodity historical price interval.</summary>
public enum CommodityInterval
{
    /// <summary>Daily (<c>daily</c>).</summary>
    Daily,

    /// <summary>Weekly (<c>weekly</c>).</summary>
    Weekly,

    /// <summary>Monthly (<c>monthly</c>).</summary>
    Monthly,

    /// <summary>Quarterly (<c>quarterly</c>).</summary>
    Quarterly,

    /// <summary>Annual (<c>annual</c>).</summary>
    Annual,
}

/// <summary>US Treasury rate series.</summary>
public enum TreasuryRateSeries
{
    /// <summary>Bill rates (<c>ust/bill-rates</c>).</summary>
    BillRates,

    /// <summary>Nominal yield curve (<c>ust/yield-rates</c>).</summary>
    YieldCurve,

    /// <summary>Long-term rates (<c>ust/long-term-rates</c>).</summary>
    LongTermRates,

    /// <summary>Real yield curve (<c>ust/real-yield-rates</c>).</summary>
    RealYieldCurve,
}
