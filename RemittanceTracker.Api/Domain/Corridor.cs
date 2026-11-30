namespace RemittanceTracker.Api.Domain;

public record Corridor(string FromCountry, string ToCountry, string SendCurrency, string ReceiveCurrency);