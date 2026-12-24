using System.Text.Json.Serialization;

namespace EODHDLibrary.Models;

/// <summary>Company fundamentals covering all 13 typed sections.</summary>
/// <param name="General">General company information.</param>
/// <param name="Highlights">Highlight metrics.</param>
/// <param name="Valuation">Valuation metrics.</param>
/// <param name="SharesStats">Share statistics.</param>
/// <param name="Technicals">Technical metrics.</param>
/// <param name="SplitsDividends">Splits and dividends.</param>
/// <param name="AnalystRatings">Analyst ratings.</param>
/// <param name="Holders">Holders.</param>
/// <param name="InsiderTransactions">Insider transactions keyed by index.</param>
/// <param name="ESGScores">ESG scores.</param>
/// <param name="OutstandingShares">Outstanding shares.</param>
/// <param name="Earnings">Earnings.</param>
/// <param name="Financials">Financial statements.</param>
public sealed record Fundamentals(
    FundamentalsGeneral? General,
    FundamentalsHighlights? Highlights,
    FundamentalsValuation? Valuation,
    FundamentalsSharesStats? SharesStats,
    FundamentalsTechnicals? Technicals,
    FundamentalsSplitsDividends? SplitsDividends,
    FundamentalsAnalystRatings? AnalystRatings,
    FundamentalsHolders? Holders,
    IReadOnlyDictionary<string, InsiderTransaction>? InsiderTransactions,
    FundamentalsEsgScores? ESGScores,
    [property: JsonPropertyName("outstandingShares")]
    FundamentalsOutstandingShares? OutstandingShares,
    FundamentalsEarnings? Earnings,
    FundamentalsFinancials? Financials);

/// <summary>General company information.</summary>
public sealed record FundamentalsGeneral
{
    /// <summary>Ticker code.</summary>
    public string? Code { get; init; }
    /// <summary>Instrument type.</summary>
    public string? Type { get; init; }
    /// <summary>Company name.</summary>
    public string? Name { get; init; }
    /// <summary>Exchange.</summary>
    public string? Exchange { get; init; }
    /// <summary>Operating MIC.</summary>
    public string? OperatingMIC { get; init; }
    /// <summary>Currency code.</summary>
    public string? CurrencyCode { get; init; }
    /// <summary>Currency name.</summary>
    public string? CurrencyName { get; init; }
    /// <summary>Currency symbol.</summary>
    public string? CurrencySymbol { get; init; }
    /// <summary>Country name.</summary>
    public string? CountryName { get; init; }
    /// <summary>Country ISO code.</summary>
    public string? CountryISO { get; init; }
    /// <summary>OpenFIGI identifier.</summary>
    public string? OpenFigi { get; init; }
    /// <summary>ISIN.</summary>
    public string? ISIN { get; init; }
    /// <summary>LEI.</summary>
    public string? LEI { get; init; }
    /// <summary>Primary ticker.</summary>
    public string? PrimaryTicker { get; init; }
    /// <summary>CUSIP.</summary>
    public string? CUSIP { get; init; }
    /// <summary>CIK.</summary>
    public string? CIK { get; init; }
    /// <summary>Employer identification number.</summary>
    public string? EmployerIdNumber { get; init; }
    /// <summary>Fiscal year end.</summary>
    public string? FiscalYearEnd { get; init; }
    /// <summary>IPO date.</summary>
    public DateOnly? IPODate { get; init; }
    /// <summary>International or domestic classification.</summary>
    public string? InternationalDomestic { get; init; }
    /// <summary>Sector.</summary>
    public string? Sector { get; init; }
    /// <summary>Industry.</summary>
    public string? Industry { get; init; }
    /// <summary>GICS sector.</summary>
    public string? GicSector { get; init; }
    /// <summary>GICS group.</summary>
    public string? GicGroup { get; init; }
    /// <summary>GICS industry.</summary>
    public string? GicIndustry { get; init; }
    /// <summary>GICS sub-industry.</summary>
    public string? GicSubIndustry { get; init; }
    /// <summary>Home category.</summary>
    public string? HomeCategory { get; init; }
    /// <summary>Whether the instrument is delisted.</summary>
    public bool? IsDelisted { get; init; }
    /// <summary>Delisting date.</summary>
    public DateOnly? DelistedDate { get; init; }
    /// <summary>Company description.</summary>
    public string? Description { get; init; }
    /// <summary>Address string.</summary>
    public string? Address { get; init; }
    /// <summary>Structured address.</summary>
    public FundamentalsAddress? AddressData { get; init; }
    /// <summary>Listings keyed by index.</summary>
    public IReadOnlyDictionary<string, FundamentalsListing>? Listings { get; init; }
    /// <summary>Officers keyed by index.</summary>
    public IReadOnlyDictionary<string, FundamentalsOfficer>? Officers { get; init; }
    /// <summary>Phone number.</summary>
    public string? Phone { get; init; }
    /// <summary>Website URL.</summary>
    public string? WebURL { get; init; }
    /// <summary>Logo URL.</summary>
    public string? LogoURL { get; init; }
    /// <summary>Full-time employee count.</summary>
    public int? FullTimeEmployees { get; init; }
    /// <summary>Last update date.</summary>
    public DateOnly? UpdatedAt { get; init; }
}

/// <summary>Structured company address.</summary>
public sealed record FundamentalsAddress
{
    /// <summary>Street.</summary>
    public string? Street { get; init; }
    /// <summary>City.</summary>
    public string? City { get; init; }
    /// <summary>State.</summary>
    public string? State { get; init; }
    /// <summary>Country.</summary>
    public string? Country { get; init; }
    /// <summary>ZIP code.</summary>
    public string? ZIP { get; init; }
}

/// <summary>Secondary listing.</summary>
public sealed record FundamentalsListing
{
    /// <summary>Ticker code.</summary>
    public string? Code { get; init; }
    /// <summary>Exchange.</summary>
    public string? Exchange { get; init; }
    /// <summary>Name.</summary>
    public string? Name { get; init; }
}

/// <summary>Company officer.</summary>
public sealed record FundamentalsOfficer
{
    /// <summary>Officer name.</summary>
    public string? Name { get; init; }
    /// <summary>Title.</summary>
    public string? Title { get; init; }
    /// <summary>Year born.</summary>
    public string? YearBorn { get; init; }
}

/// <summary>Highlight metrics.</summary>
public sealed record FundamentalsHighlights
{
    /// <summary>Market capitalization.</summary>
    public decimal? MarketCapitalization { get; init; }
    /// <summary>Market capitalization in millions.</summary>
    public decimal? MarketCapitalizationMln { get; init; }
    /// <summary>EBITDA.</summary>
    public decimal? EBITDA { get; init; }
    /// <summary>PE ratio.</summary>
    public decimal? PERatio { get; init; }
    /// <summary>PEG ratio.</summary>
    public decimal? PEGRatio { get; init; }
    /// <summary>Wall Street target price.</summary>
    public decimal? WallStreetTargetPrice { get; init; }
    /// <summary>Book value.</summary>
    public decimal? BookValue { get; init; }
    /// <summary>Dividend per share.</summary>
    public decimal? DividendShare { get; init; }
    /// <summary>Dividend yield.</summary>
    public decimal? DividendYield { get; init; }
    /// <summary>Earnings per share.</summary>
    public decimal? EarningsShare { get; init; }
    /// <summary>EPS estimate for the current year.</summary>
    public decimal? EPSEstimateCurrentYear { get; init; }
    /// <summary>EPS estimate for the next year.</summary>
    public decimal? EPSEstimateNextYear { get; init; }
    /// <summary>EPS estimate for the next quarter.</summary>
    public decimal? EPSEstimateNextQuarter { get; init; }
    /// <summary>EPS estimate for the current quarter.</summary>
    public decimal? EPSEstimateCurrentQuarter { get; init; }
    /// <summary>Most recent quarter.</summary>
    public DateOnly? MostRecentQuarter { get; init; }
    /// <summary>Profit margin.</summary>
    public decimal? ProfitMargin { get; init; }
    /// <summary>Operating margin TTM.</summary>
    public decimal? OperatingMarginTTM { get; init; }
    /// <summary>Return on assets TTM.</summary>
    public decimal? ReturnOnAssetsTTM { get; init; }
    /// <summary>Return on equity TTM.</summary>
    public decimal? ReturnOnEquityTTM { get; init; }
    /// <summary>Revenue TTM.</summary>
    public decimal? RevenueTTM { get; init; }
    /// <summary>Revenue per share TTM.</summary>
    public decimal? RevenuePerShareTTM { get; init; }
    /// <summary>Quarterly revenue growth year over year.</summary>
    public decimal? QuarterlyRevenueGrowthYOY { get; init; }
    /// <summary>Gross profit TTM.</summary>
    public decimal? GrossProfitTTM { get; init; }
    /// <summary>Diluted EPS TTM.</summary>
    public decimal? DilutedEpsTTM { get; init; }
    /// <summary>Quarterly earnings growth year over year.</summary>
    public decimal? QuarterlyEarningsGrowthYOY { get; init; }
}

/// <summary>Valuation metrics.</summary>
public sealed record FundamentalsValuation
{
    /// <summary>Trailing PE.</summary>
    public decimal? TrailingPE { get; init; }
    /// <summary>Forward PE.</summary>
    public decimal? ForwardPE { get; init; }
    /// <summary>Price to sales TTM.</summary>
    public decimal? PriceSalesTTM { get; init; }
    /// <summary>Price to book MRQ.</summary>
    public decimal? PriceBookMRQ { get; init; }
    /// <summary>Enterprise value.</summary>
    public decimal? EnterpriseValue { get; init; }
    /// <summary>Enterprise value to revenue.</summary>
    public decimal? EnterpriseValueRevenue { get; init; }
    /// <summary>Enterprise value to EBITDA.</summary>
    public decimal? EnterpriseValueEbitda { get; init; }
}

/// <summary>Share statistics.</summary>
public sealed record FundamentalsSharesStats
{
    /// <summary>Shares outstanding.</summary>
    public long? SharesOutstanding { get; init; }
    /// <summary>Shares float.</summary>
    public long? SharesFloat { get; init; }
    /// <summary>Percent held by insiders.</summary>
    public decimal? PercentInsiders { get; init; }
    /// <summary>Percent held by institutions.</summary>
    public decimal? PercentInstitutions { get; init; }
    /// <summary>Shares short.</summary>
    public long? SharesShort { get; init; }
    /// <summary>Shares short in the prior month.</summary>
    public long? SharesShortPriorMonth { get; init; }
    /// <summary>Short ratio.</summary>
    public decimal? ShortRatio { get; init; }
    /// <summary>Short percent of shares outstanding.</summary>
    public decimal? ShortPercentOutstanding { get; init; }
    /// <summary>Short percent of float.</summary>
    public decimal? ShortPercentFloat { get; init; }
}

/// <summary>Technical metrics.</summary>
public sealed record FundamentalsTechnicals
{
    /// <summary>Beta.</summary>
    public decimal? Beta { get; init; }
    /// <summary>52-week high.</summary>
    [JsonPropertyName("52WeekHigh")]
    public decimal? Week52High { get; init; }
    /// <summary>52-week low.</summary>
    [JsonPropertyName("52WeekLow")]
    public decimal? Week52Low { get; init; }
    /// <summary>50-day moving average.</summary>
    [JsonPropertyName("50DayMA")]
    public decimal? Day50Ma { get; init; }
    /// <summary>200-day moving average.</summary>
    [JsonPropertyName("200DayMA")]
    public decimal? Day200Ma { get; init; }
    /// <summary>Shares short.</summary>
    public long? SharesShort { get; init; }
    /// <summary>Shares short in the prior month.</summary>
    public long? SharesShortPriorMonth { get; init; }
    /// <summary>Short ratio.</summary>
    public decimal? ShortRatio { get; init; }
    /// <summary>Short percent.</summary>
    public decimal? ShortPercent { get; init; }
}

/// <summary>Splits and dividends.</summary>
public sealed record FundamentalsSplitsDividends
{
    /// <summary>Forward annual dividend rate.</summary>
    public decimal? ForwardAnnualDividendRate { get; init; }
    /// <summary>Forward annual dividend yield.</summary>
    public decimal? ForwardAnnualDividendYield { get; init; }
    /// <summary>Payout ratio.</summary>
    public decimal? PayoutRatio { get; init; }
    /// <summary>Dividend date.</summary>
    public DateOnly? DividendDate { get; init; }
    /// <summary>Ex-dividend date.</summary>
    public DateOnly? ExDividendDate { get; init; }
    /// <summary>Last split factor.</summary>
    public string? LastSplitFactor { get; init; }
    /// <summary>Last split date.</summary>
    public DateOnly? LastSplitDate { get; init; }
    /// <summary>Dividend counts by year.</summary>
    public IReadOnlyDictionary<string, DividendYearCount>? NumberDividendsByYear { get; init; }
}

/// <summary>Dividend count for a year.</summary>
public sealed record DividendYearCount
{
    /// <summary>Year.</summary>
    public int? Year { get; init; }
    /// <summary>Count.</summary>
    public int? Count { get; init; }
}

/// <summary>Analyst ratings.</summary>
public sealed record FundamentalsAnalystRatings
{
    /// <summary>Rating.</summary>
    public decimal? Rating { get; init; }
    /// <summary>Target price.</summary>
    public decimal? TargetPrice { get; init; }
    /// <summary>Strong buy count.</summary>
    public int? StrongBuy { get; init; }
    /// <summary>Buy count.</summary>
    public int? Buy { get; init; }
    /// <summary>Hold count.</summary>
    public int? Hold { get; init; }
    /// <summary>Sell count.</summary>
    public int? Sell { get; init; }
    /// <summary>Strong sell count.</summary>
    public int? StrongSell { get; init; }
}

/// <summary>Institutional and fund holders.</summary>
public sealed record FundamentalsHolders
{
    /// <summary>Institutional holders.</summary>
    public IReadOnlyDictionary<string, HolderEntry>? Institutions { get; init; }
    /// <summary>Fund holders.</summary>
    public IReadOnlyDictionary<string, HolderEntry>? Funds { get; init; }
}

/// <summary>Holder entry.</summary>
public sealed record HolderEntry
{
    /// <summary>Holder name.</summary>
    public string? Name { get; init; }
    /// <summary>Report date.</summary>
    public DateOnly? Date { get; init; }
    /// <summary>Total shares percent.</summary>
    public decimal? TotalShares { get; init; }
    /// <summary>Total assets percent.</summary>
    public decimal? TotalAssets { get; init; }
    /// <summary>Current shares.</summary>
    public long? CurrentShares { get; init; }
    /// <summary>Share change.</summary>
    public long? Change { get; init; }
    /// <summary>Percent change.</summary>
    [JsonPropertyName("change_p")]
    public decimal? ChangePercent { get; init; }
}

/// <summary>Insider transaction.</summary>
public sealed record InsiderTransaction
{
    /// <summary>Filing date.</summary>
    public DateOnly? Date { get; init; }
    /// <summary>Owner CIK.</summary>
    public string? OwnerCik { get; init; }
    /// <summary>Owner name.</summary>
    public string? OwnerName { get; init; }
    /// <summary>Transaction date.</summary>
    public DateOnly? TransactionDate { get; init; }
    /// <summary>Transaction code.</summary>
    public string? TransactionCode { get; init; }
    /// <summary>Transaction amount.</summary>
    public long? TransactionAmount { get; init; }
    /// <summary>Transaction price.</summary>
    public decimal? TransactionPrice { get; init; }
    /// <summary>Acquired or disposed flag.</summary>
    public string? TransactionAcquiredDisposed { get; init; }
    /// <summary>Post-transaction amount.</summary>
    public long? PostTransactionAmount { get; init; }
    /// <summary>SEC link.</summary>
    public string? SecLink { get; init; }
}

/// <summary>ESG scores.</summary>
public sealed record FundamentalsEsgScores
{
    /// <summary>Disclaimer.</summary>
    public string? Disclaimer { get; init; }
    /// <summary>Rating date.</summary>
    public DateOnly? RatingDate { get; init; }
    /// <summary>Total ESG score.</summary>
    public decimal? TotalEsg { get; init; }
    /// <summary>Total ESG percentile.</summary>
    public decimal? TotalEsgPercentile { get; init; }
    /// <summary>Environment score.</summary>
    public decimal? EnvironmentScore { get; init; }
    /// <summary>Environment score percentile.</summary>
    public decimal? EnvironmentScorePercentile { get; init; }
    /// <summary>Social score.</summary>
    public decimal? SocialScore { get; init; }
    /// <summary>Social score percentile.</summary>
    public decimal? SocialScorePercentile { get; init; }
    /// <summary>Governance score.</summary>
    public decimal? GovernanceScore { get; init; }
    /// <summary>Governance score percentile.</summary>
    public decimal? GovernanceScorePercentile { get; init; }
    /// <summary>Controversy level.</summary>
    public int? ControversyLevel { get; init; }
    /// <summary>Activity involvement keyed by index.</summary>
    public IReadOnlyDictionary<string, EsgActivityInvolvement>? ActivitiesInvolvement { get; init; }
}

/// <summary>ESG activity involvement.</summary>
public sealed record EsgActivityInvolvement
{
    /// <summary>Activity name.</summary>
    public string? Activity { get; init; }
    /// <summary>Involvement flag.</summary>
    public string? Involvement { get; init; }
}

/// <summary>Outstanding shares history.</summary>
public sealed record FundamentalsOutstandingShares
{
    /// <summary>Annual entries.</summary>
    public IReadOnlyDictionary<string, OutstandingSharesEntry>? Annual { get; init; }
    /// <summary>Quarterly entries.</summary>
    public IReadOnlyDictionary<string, OutstandingSharesEntry>? Quarterly { get; init; }
}

/// <summary>Outstanding shares entry.</summary>
public sealed record OutstandingSharesEntry
{
    /// <summary>Date label.</summary>
    public string? Date { get; init; }
    /// <summary>Formatted date.</summary>
    public DateOnly? DateFormatted { get; init; }
    /// <summary>Shares in millions.</summary>
    public decimal? SharesMln { get; init; }
    /// <summary>Share count.</summary>
    public long? Shares { get; init; }
}

/// <summary>Earnings history, trend, and annual figures.</summary>
public sealed record FundamentalsEarnings
{
    /// <summary>Earnings history.</summary>
    public IReadOnlyDictionary<string, EarningsHistoryEntry>? History { get; init; }
    /// <summary>Earnings trend.</summary>
    public IReadOnlyDictionary<string, EarningsTrendEntry>? Trend { get; init; }
    /// <summary>Annual earnings.</summary>
    public IReadOnlyDictionary<string, EarningsAnnualEntry>? Annual { get; init; }
}

/// <summary>Earnings history entry.</summary>
public sealed record EarningsHistoryEntry
{
    /// <summary>Report date.</summary>
    public DateOnly? ReportDate { get; init; }
    /// <summary>Period date.</summary>
    public DateOnly? Date { get; init; }
    /// <summary>Before or after market flag.</summary>
    public string? BeforeAfterMarket { get; init; }
    /// <summary>Currency.</summary>
    public string? Currency { get; init; }
    /// <summary>Actual EPS.</summary>
    public decimal? EpsActual { get; init; }
    /// <summary>Estimated EPS.</summary>
    public decimal? EpsEstimate { get; init; }
    /// <summary>EPS difference.</summary>
    public decimal? EpsDifference { get; init; }
    /// <summary>Surprise percent.</summary>
    public decimal? SurprisePercent { get; init; }
}

/// <summary>Earnings trend entry. EODHD encodes many numeric fields as strings.</summary>
public sealed record EarningsTrendEntry
{
    /// <summary>Period date.</summary>
    public DateOnly? Date { get; init; }
    /// <summary>Period label.</summary>
    public string? Period { get; init; }
    /// <summary>Growth.</summary>
    public decimal? Growth { get; init; }
    /// <summary>Average earnings estimate.</summary>
    public decimal? EarningsEstimateAvg { get; init; }
    /// <summary>Low earnings estimate.</summary>
    public decimal? EarningsEstimateLow { get; init; }
    /// <summary>High earnings estimate.</summary>
    public decimal? EarningsEstimateHigh { get; init; }
    /// <summary>Year-ago EPS for the earnings estimate.</summary>
    public decimal? EarningsEstimateYearAgoEps { get; init; }
    /// <summary>Number of analysts for the earnings estimate.</summary>
    public decimal? EarningsEstimateNumberOfAnalysts { get; init; }
    /// <summary>Earnings estimate growth.</summary>
    public decimal? EarningsEstimateGrowth { get; init; }
    /// <summary>Average revenue estimate.</summary>
    public decimal? RevenueEstimateAvg { get; init; }
    /// <summary>Low revenue estimate.</summary>
    public decimal? RevenueEstimateLow { get; init; }
    /// <summary>High revenue estimate.</summary>
    public decimal? RevenueEstimateHigh { get; init; }
    /// <summary>Year-ago EPS for the revenue estimate.</summary>
    public decimal? RevenueEstimateYearAgoEps { get; init; }
    /// <summary>Number of analysts for the revenue estimate.</summary>
    public decimal? RevenueEstimateNumberOfAnalysts { get; init; }
    /// <summary>Revenue estimate growth.</summary>
    public decimal? RevenueEstimateGrowth { get; init; }
    /// <summary>Current EPS trend.</summary>
    public decimal? EpsTrendCurrent { get; init; }
    /// <summary>EPS trend 7 days ago.</summary>
    public decimal? EpsTrend7daysAgo { get; init; }
    /// <summary>EPS trend 30 days ago.</summary>
    public decimal? EpsTrend30daysAgo { get; init; }
    /// <summary>EPS trend 60 days ago.</summary>
    public decimal? EpsTrend60daysAgo { get; init; }
    /// <summary>EPS trend 90 days ago.</summary>
    public decimal? EpsTrend90daysAgo { get; init; }
    /// <summary>Upward EPS revisions in the last 7 days.</summary>
    public decimal? EpsRevisionsUpLast7days { get; init; }
    /// <summary>Upward EPS revisions in the last 30 days.</summary>
    public decimal? EpsRevisionsUpLast30days { get; init; }
    /// <summary>Downward EPS revisions in the last 7 days.</summary>
    public decimal? EpsRevisionsDownLast7days { get; init; }
    /// <summary>Downward EPS revisions in the last 30 days.</summary>
    public decimal? EpsRevisionsDownLast30days { get; init; }
}

/// <summary>Annual earnings entry.</summary>
public sealed record EarningsAnnualEntry
{
    /// <summary>Period date.</summary>
    public DateOnly? Date { get; init; }
    /// <summary>Actual EPS.</summary>
    public decimal? EpsActual { get; init; }
}

/// <summary>Financial statements.</summary>
public sealed record FundamentalsFinancials
{
    /// <summary>Balance sheet.</summary>
    [JsonPropertyName("Balance_Sheet")]
    public FinancialStatementGroup<BalanceSheetEntry>? BalanceSheet { get; init; }
    /// <summary>Cash flow statement.</summary>
    [JsonPropertyName("Cash_Flow")]
    public FinancialStatementGroup<CashFlowEntry>? CashFlow { get; init; }
    /// <summary>Income statement.</summary>
    [JsonPropertyName("Income_Statement")]
    public FinancialStatementGroup<IncomeStatementEntry>? IncomeStatement { get; init; }
}

/// <summary>Quarterly and yearly financial statement group.</summary>
/// <typeparam name="T">Statement entry type.</typeparam>
public sealed record FinancialStatementGroup<T>
{
    /// <summary>Currency symbol.</summary>
    [JsonPropertyName("currency_symbol")]
    public string? CurrencySymbol { get; init; }
    /// <summary>Quarterly entries.</summary>
    public IReadOnlyDictionary<string, T>? Quarterly { get; init; }
    /// <summary>Yearly entries.</summary>
    public IReadOnlyDictionary<string, T>? Yearly { get; init; }
}
