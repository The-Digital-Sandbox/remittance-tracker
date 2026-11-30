using RemittanceTracker.Api.Domain;

namespace RemittanceTracker.Api.Contracts;

public record ProviderQuote(
    string Provider,
    DeliveryMethod DeliveryMethod,
    decimal Fee,
    decimal ProviderRate,
    decimal AmountReceived,
    decimal FxMarginPercent,
    decimal TotalCost,
    decimal TotalCostPercent,
    string? SourceUrl,
    DateTime ObservedAtUtc);