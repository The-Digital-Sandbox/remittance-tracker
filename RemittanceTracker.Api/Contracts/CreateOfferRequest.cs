namespace RemittanceTracker.Api.Contracts;

public record CreateOfferRequest(string Provider, string SendCurrency, string ReceiveCurrency, decimal Fee, decimal Rate)
{
    public Dictionary<string, string[]> Validate()
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(Provider))
            errors["provider"] = ["Provider is required."];
        if (SendCurrency is not { Length: 3 })
            errors["sendCurrency"] = ["Use a 3-letter currency code, such as GBP."];
        if (ReceiveCurrency is not { Length: 3 })
            errors["receiveCurrency"] = ["Use a 3-letter currency code, such as USD."];
        if (Fee < 0)
            errors["fee"] = ["Fee cannot be negative."];
        if (Rate <= 0)
            errors["rate"] = ["Rate must be greater than zero."];

        return errors;
    }
}