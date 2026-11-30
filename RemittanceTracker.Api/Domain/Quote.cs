namespace RemittanceTracker.Api.Domain;

public record ProviderOffer(string Provider, decimal Fee, decimal Rate);

public record Quote(string Provider, decimal SendAmount, decimal Fee, decimal ProviderRate, decimal MidMarketRate)
{
    public decimal AmountReceived => Round(SendAmount * ProviderRate);
    public decimal FxMarginPercent => Round((MidMarketRate - ProviderRate) / MidMarketRate * 100);
    public decimal TotalCost => Round(RawTotalCost);
    public decimal TotalCostPercent => Round(RawTotalCost / SendAmount * 100);

    private decimal RawTotalCost => Fee + SendAmount * (MidMarketRate - ProviderRate) / MidMarketRate;

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}

