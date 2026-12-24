using System.Text.Json.Serialization;

namespace EODHDLibrary.Models;

/// <summary>Balance sheet entry. Numeric fields may be string-encoded in EODHD JSON.</summary>
public sealed record BalanceSheetEntry
{
    /// <summary>Statement date.</summary>
    public DateOnly? Date { get; init; }
    /// <summary>Filing date.</summary>
    [JsonPropertyName("filing_date")]
    public DateOnly? FilingDate { get; init; }
    /// <summary>Currency symbol.</summary>
    [JsonPropertyName("currency_symbol")]
    public string? CurrencySymbol { get; init; }
    /// <summary>Total assets.</summary>
    public decimal? TotalAssets { get; init; }
    /// <summary>Intangible assets.</summary>
    public decimal? IntangibleAssets { get; init; }
    /// <summary>Earning assets.</summary>
    public decimal? EarningAssets { get; init; }
    /// <summary>Other current assets.</summary>
    public decimal? OtherCurrentAssets { get; init; }
    /// <summary>Total liabilities.</summary>
    public decimal? TotalLiab { get; init; }
    /// <summary>Total stockholder equity.</summary>
    public decimal? TotalStockholderEquity { get; init; }
    /// <summary>Deferred long-term liabilities.</summary>
    public decimal? DeferredLongTermLiab { get; init; }
    /// <summary>Other current liabilities.</summary>
    public decimal? OtherCurrentLiab { get; init; }
    /// <summary>Common stock.</summary>
    public decimal? CommonStock { get; init; }
    /// <summary>Capital stock.</summary>
    public decimal? CapitalStock { get; init; }
    /// <summary>Retained earnings.</summary>
    public decimal? RetainedEarnings { get; init; }
    /// <summary>Other liabilities.</summary>
    public decimal? OtherLiab { get; init; }
    /// <summary>Goodwill.</summary>
    public decimal? GoodWill { get; init; }
    /// <summary>Other assets.</summary>
    public decimal? OtherAssets { get; init; }
    /// <summary>Cash.</summary>
    public decimal? Cash { get; init; }
    /// <summary>Cash and equivalents.</summary>
    public decimal? CashAndEquivalents { get; init; }
    /// <summary>Total current liabilities.</summary>
    public decimal? TotalCurrentLiabilities { get; init; }
    /// <summary>Current deferred revenue.</summary>
    public decimal? CurrentDeferredRevenue { get; init; }
    /// <summary>Net debt.</summary>
    public decimal? NetDebt { get; init; }
    /// <summary>Short-term debt.</summary>
    public decimal? ShortTermDebt { get; init; }
    /// <summary>Short and long-term debt.</summary>
    public decimal? ShortLongTermDebt { get; init; }
    /// <summary>Short and long-term debt total.</summary>
    public decimal? ShortLongTermDebtTotal { get; init; }
    /// <summary>Other stockholder equity.</summary>
    public decimal? OtherStockholderEquity { get; init; }
    /// <summary>Property, plant, and equipment.</summary>
    public decimal? PropertyPlantEquipment { get; init; }
    /// <summary>Total current assets.</summary>
    public decimal? TotalCurrentAssets { get; init; }
    /// <summary>Long-term investments.</summary>
    public decimal? LongTermInvestments { get; init; }
    /// <summary>Net tangible assets.</summary>
    public decimal? NetTangibleAssets { get; init; }
    /// <summary>Short-term investments.</summary>
    public decimal? ShortTermInvestments { get; init; }
    /// <summary>Net receivables.</summary>
    public decimal? NetReceivables { get; init; }
    /// <summary>Long-term debt.</summary>
    public decimal? LongTermDebt { get; init; }
    /// <summary>Inventory.</summary>
    public decimal? Inventory { get; init; }
    /// <summary>Accounts payable.</summary>
    public decimal? AccountsPayable { get; init; }
    /// <summary>Total permanent equity.</summary>
    public decimal? TotalPermanentEquity { get; init; }
    /// <summary>Noncontrolling interest in consolidated entity.</summary>
    public decimal? NoncontrollingInterestInConsolidatedEntity { get; init; }
    /// <summary>Temporary equity redeemable noncontrolling interests.</summary>
    public decimal? TemporaryEquityRedeemableNoncontrollingInterests { get; init; }
    /// <summary>Accumulated other comprehensive income.</summary>
    public decimal? AccumulatedOtherComprehensiveIncome { get; init; }
    /// <summary>Additional paid-in capital.</summary>
    public decimal? AdditionalPaidInCapital { get; init; }
    /// <summary>Common stock total equity.</summary>
    public decimal? CommonStockTotalEquity { get; init; }
    /// <summary>Preferred stock total equity.</summary>
    public decimal? PreferredStockTotalEquity { get; init; }
    /// <summary>Retained earnings total equity.</summary>
    public decimal? RetainedEarningsTotalEquity { get; init; }
    /// <summary>Treasury stock.</summary>
    public decimal? TreasuryStock { get; init; }
    /// <summary>Accumulated amortization.</summary>
    public decimal? AccumulatedAmortization { get; init; }
    /// <summary>Non-current assets other. Wire name is the EODHD spelling <c>nonCurrrentAssetsOther</c>.</summary>
    [JsonPropertyName("nonCurrrentAssetsOther")]
    public decimal? NonCurrentAssetsOther { get; init; }
    /// <summary>Deferred long-term asset charges.</summary>
    public decimal? DeferredLongTermAssetCharges { get; init; }
    /// <summary>Non-current assets total.</summary>
    public decimal? NonCurrentAssetsTotal { get; init; }
    /// <summary>Capital lease obligations.</summary>
    public decimal? CapitalLeaseObligations { get; init; }
    /// <summary>Long-term debt total.</summary>
    public decimal? LongTermDebtTotal { get; init; }
    /// <summary>Non-current liabilities other.</summary>
    public decimal? NonCurrentLiabilitiesOther { get; init; }
    /// <summary>Non-current liabilities total.</summary>
    public decimal? NonCurrentLiabilitiesTotal { get; init; }
    /// <summary>Negative goodwill.</summary>
    public decimal? NegativeGoodwill { get; init; }
    /// <summary>Warrants.</summary>
    public decimal? Warrants { get; init; }
    /// <summary>Preferred stock redeemable.</summary>
    public decimal? PreferredStockRedeemable { get; init; }
    /// <summary>Capital surplus. Wire name is the EODHD spelling <c>capitalSurpluse</c>.</summary>
    [JsonPropertyName("capitalSurpluse")]
    public decimal? CapitalSurplus { get; init; }
    /// <summary>Liabilities and stockholders equity.</summary>
    public decimal? LiabilitiesAndStockholdersEquity { get; init; }
    /// <summary>Cash and short-term investments.</summary>
    public decimal? CashAndShortTermInvestments { get; init; }
    /// <summary>Gross property, plant, and equipment.</summary>
    public decimal? PropertyPlantEquipmentGross { get; init; }
    /// <summary>Net property, plant, and equipment.</summary>
    public decimal? PropertyPlantEquipmentNet { get; init; }
    /// <summary>Accumulated depreciation.</summary>
    public decimal? AccumulatedDepreciation { get; init; }
    /// <summary>Net working capital.</summary>
    public decimal? NetWorkingCapital { get; init; }
    /// <summary>Net invested capital.</summary>
    public decimal? NetInvestedCapital { get; init; }
    /// <summary>Common stock shares outstanding.</summary>
    public decimal? CommonStockSharesOutstanding { get; init; }
}

/// <summary>Cash flow entry. Numeric fields may be string-encoded in EODHD JSON.</summary>
public sealed record CashFlowEntry
{
    /// <summary>Statement date.</summary>
    public DateOnly? Date { get; init; }
    /// <summary>Filing date.</summary>
    [JsonPropertyName("filing_date")]
    public DateOnly? FilingDate { get; init; }
    /// <summary>Currency symbol.</summary>
    [JsonPropertyName("currency_symbol")]
    public string? CurrencySymbol { get; init; }
    /// <summary>Investments.</summary>
    public decimal? Investments { get; init; }
    /// <summary>Change to liabilities.</summary>
    public decimal? ChangeToLiabilities { get; init; }
    /// <summary>Total cash flows from investing activities.</summary>
    public decimal? TotalCashflowsFromInvestingActivities { get; init; }
    /// <summary>Net borrowings.</summary>
    public decimal? NetBorrowings { get; init; }
    /// <summary>Total cash from financing activities.</summary>
    public decimal? TotalCashFromFinancingActivities { get; init; }
    /// <summary>Change to operating activities.</summary>
    public decimal? ChangeToOperatingActivities { get; init; }
    /// <summary>Net income.</summary>
    public decimal? NetIncome { get; init; }
    /// <summary>Change in cash.</summary>
    public decimal? ChangeInCash { get; init; }
    /// <summary>Begin period cash flow.</summary>
    public decimal? BeginPeriodCashFlow { get; init; }
    /// <summary>End period cash flow.</summary>
    public decimal? EndPeriodCashFlow { get; init; }
    /// <summary>Total cash from operating activities.</summary>
    public decimal? TotalCashFromOperatingActivities { get; init; }
    /// <summary>Issuance of capital stock.</summary>
    public decimal? IssuanceOfCapitalStock { get; init; }
    /// <summary>Depreciation.</summary>
    public decimal? Depreciation { get; init; }
    /// <summary>Other cash flows from investing activities.</summary>
    public decimal? OtherCashflowsFromInvestingActivities { get; init; }
    /// <summary>Dividends paid.</summary>
    public decimal? DividendsPaid { get; init; }
    /// <summary>Change to inventory.</summary>
    public decimal? ChangeToInventory { get; init; }
    /// <summary>Change to account receivables.</summary>
    public decimal? ChangeToAccountReceivables { get; init; }
    /// <summary>Sale or purchase of stock.</summary>
    public decimal? SalePurchaseOfStock { get; init; }
    /// <summary>Other cash flows from financing activities.</summary>
    public decimal? OtherCashflowsFromFinancingActivities { get; init; }
    /// <summary>Change to net income.</summary>
    public decimal? ChangeToNetincome { get; init; }
    /// <summary>Capital expenditures.</summary>
    public decimal? CapitalExpenditures { get; init; }
    /// <summary>Change in receivables.</summary>
    public decimal? ChangeReceivables { get; init; }
    /// <summary>Other operating cash flows.</summary>
    public decimal? CashFlowsOtherOperating { get; init; }
    /// <summary>Exchange rate changes.</summary>
    public decimal? ExchangeRateChanges { get; init; }
    /// <summary>Cash and cash equivalents changes.</summary>
    public decimal? CashAndCashEquivalentsChanges { get; init; }
    /// <summary>Change in working capital.</summary>
    public decimal? ChangeInWorkingCapital { get; init; }
    /// <summary>Stock-based compensation.</summary>
    public decimal? StockBasedCompensation { get; init; }
    /// <summary>Other non-cash items.</summary>
    public decimal? OtherNonCashItems { get; init; }
    /// <summary>Free cash flow.</summary>
    public decimal? FreeCashFlow { get; init; }
}

/// <summary>Income statement entry. Numeric fields may be string-encoded in EODHD JSON.</summary>
public sealed record IncomeStatementEntry
{
    /// <summary>Statement date.</summary>
    public DateOnly? Date { get; init; }
    /// <summary>Filing date.</summary>
    [JsonPropertyName("filing_date")]
    public DateOnly? FilingDate { get; init; }
    /// <summary>Currency symbol.</summary>
    [JsonPropertyName("currency_symbol")]
    public string? CurrencySymbol { get; init; }
    /// <summary>Research and development.</summary>
    public decimal? ResearchDevelopment { get; init; }
    /// <summary>Effect of accounting charges.</summary>
    public decimal? EffectOfAccountingCharges { get; init; }
    /// <summary>Income before tax.</summary>
    public decimal? IncomeBeforeTax { get; init; }
    /// <summary>Minority interest.</summary>
    public decimal? MinorityInterest { get; init; }
    /// <summary>Net income.</summary>
    public decimal? NetIncome { get; init; }
    /// <summary>Selling, general, and administrative.</summary>
    public decimal? SellingGeneralAdministrative { get; init; }
    /// <summary>Selling and marketing expenses.</summary>
    public decimal? SellingAndMarketingExpenses { get; init; }
    /// <summary>Gross profit.</summary>
    public decimal? GrossProfit { get; init; }
    /// <summary>Reconciled depreciation.</summary>
    public decimal? ReconciledDepreciation { get; init; }
    /// <summary>EBIT.</summary>
    public decimal? Ebit { get; init; }
    /// <summary>EBITDA.</summary>
    public decimal? Ebitda { get; init; }
    /// <summary>Depreciation and amortization.</summary>
    public decimal? DepreciationAndAmortization { get; init; }
    /// <summary>Non-operating income net other.</summary>
    public decimal? NonOperatingIncomeNetOther { get; init; }
    /// <summary>Operating income.</summary>
    public decimal? OperatingIncome { get; init; }
    /// <summary>Other operating expenses.</summary>
    public decimal? OtherOperatingExpenses { get; init; }
    /// <summary>Interest expense.</summary>
    public decimal? InterestExpense { get; init; }
    /// <summary>Tax provision.</summary>
    public decimal? TaxProvision { get; init; }
    /// <summary>Interest income.</summary>
    public decimal? InterestIncome { get; init; }
    /// <summary>Net interest income.</summary>
    public decimal? NetInterestIncome { get; init; }
    /// <summary>Extraordinary items.</summary>
    public decimal? ExtraordinaryItems { get; init; }
    /// <summary>Non-recurring items.</summary>
    public decimal? NonRecurring { get; init; }
    /// <summary>Other items.</summary>
    public decimal? OtherItems { get; init; }
    /// <summary>Income tax expense.</summary>
    public decimal? IncomeTaxExpense { get; init; }
    /// <summary>Total revenue.</summary>
    public decimal? TotalRevenue { get; init; }
    /// <summary>Total operating expenses.</summary>
    public decimal? TotalOperatingExpenses { get; init; }
    /// <summary>Cost of revenue.</summary>
    public decimal? CostOfRevenue { get; init; }
    /// <summary>Total other income expense net.</summary>
    public decimal? TotalOtherIncomeExpenseNet { get; init; }
    /// <summary>Discontinued operations.</summary>
    public decimal? DiscontinuedOperations { get; init; }
    /// <summary>Net income from continuing operations.</summary>
    public decimal? NetIncomeFromContinuingOps { get; init; }
    /// <summary>Net income applicable to common shares.</summary>
    public decimal? NetIncomeApplicableToCommonShares { get; init; }
    /// <summary>Preferred stock and other adjustments.</summary>
    public decimal? PreferredStockAndOtherAdjustments { get; init; }
}
