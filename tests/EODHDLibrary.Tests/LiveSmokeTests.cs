using EODHDLibrary.Enums;

namespace EODHDLibrary.Tests;

public sealed class LiveSmokeTests
{
    [Fact]
    [Trait("Category", "Live")]
    public async Task T24_LiveSmokeEndOfDayAndFundamentals()
    {
        var apiKey = Environment.GetEnvironmentVariable("EODHD_API_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            apiKey = "demo";
        }

        using var client = new EodhdClient(apiKey);
        var eod = await client.GetEndOfDayAsync("AAPL.US");
        Assert.True(eod.IsSuccess, eod.Error);
        Assert.NotEmpty(eod.Value!);

        var fundamentals = await client.GetFundamentalsAsync("AAPL.US", [FundamentalsSection.General, FundamentalsSection.Valuation]);
        Assert.True(fundamentals.IsSuccess, fundamentals.Error);
        Assert.NotNull(fundamentals.Value!.General);
        Assert.NotNull(fundamentals.Value.Valuation);
    }
}
