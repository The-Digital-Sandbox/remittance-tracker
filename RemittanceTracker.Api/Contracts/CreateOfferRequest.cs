using RemittanceTracker.Api.Domain;

namespace RemittanceTracker.Api.Contracts;

public record CreateOfferRequest(
    string Provider,
    string SendCurrency,
    string ReceiveCurrency,
    decimal Fee,
    decimal Rate,
    DeliveryMethod? DeliveryMethod,
    decimal QuotedAmount,
    string? SourceUrl)
{
    public Dictionary<string, string[]> Validate()
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(Provider))
            errors["provider"] = ["Provider is required."];
        if (SendCurrency is not { Length: 3 } || !SendCurrency.All(char.IsAsciiLetter))
            errors["sendCurrency"] = ["Use a 3-letter currency code, such as GBP."];
        if (ReceiveCurrency is not { Length: 3 } || !ReceiveCurrency.All(char.IsAsciiLetter))
            errors["receiveCurrency"] = ["Use a 3-letter currency code, such as USD."];
        if (Fee < 0)
            errors["fee"] = ["Fee cannot be negative."];
        if (Rate <= 0)
            errors["rate"] = ["Rate must be greater than zero."];
        if (DeliveryMethod is null)
            errors["deliveryMethod"] = ["Choose BankAccount, CashPickup or MobileWallet."];
        if (QuotedAmount <= 0)
            errors["quotedAmount"] = ["Quoted amount must be greater than zero."];
        if (SourceUrl is not null &&
            !(Uri.TryCreate(SourceUrl, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps))
            errors["sourceUrl"] = ["Source must be a full https:// link."];

        return errors;
    }
}