using System.Text.Json.Serialization;

namespace RemittanceTracker.Api.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<DeliveryMethod>))]
public enum DeliveryMethod
{
    BankAccount,
    CashPickup,
    MobileWallet,
}