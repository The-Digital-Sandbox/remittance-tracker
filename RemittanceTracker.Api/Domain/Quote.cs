namespace RemittanceTracker.Api.Domain;

public record ProviderOffer(string Provider, decimal Fee, decimal Rate);

public record Quote(string Provider, decimal SendAmount, decimal Fee, decimal ProviderRate, decimal MidMarketRate)
{
    public decimal AmountReceived => SendAmount * ProviderRate;
    public decimal FxMarginPercent => (MidMarketRate - ProviderRate) / MidMarketRate * 100;
    public decimal TotalCost => Fee + SendAmount * (MidMarketRate - ProviderRate) / MidMarketRate;
    public decimal TotalCostPercent => TotalCost / SendAmount * 100;
}

