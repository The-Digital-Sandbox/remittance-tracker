using RemittanceTracker.Api.Domain;

namespace RemittanceTracker.Tests;

public class QuoteTests
{
    [Fact]
    public void TotalCost_IncludesFeeAndExchangeRateMargin()
    {
        var quote = new Quote("A", 200m, 1.99m, 1.25m, 1.27m);

        Assert.Equal(5.14m, quote.TotalCost);
        Assert.Equal(2.57m, quote.TotalCostPercent);
    }

    [Fact]
    public void ZeroFeeTransfer_CanCostMoreThanAPaidOne()
    {
        var zeroFee = new Quote("B", 200m, 0m, 1.21m, 1.27m);
        var paidFee = new Quote("A", 200m, 1.99m, 1.25m, 1.27m);

        Assert.True(zeroFee.TotalCost > paidFee.TotalCost);
    }
}