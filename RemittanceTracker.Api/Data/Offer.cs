namespace RemittanceTracker.Api.Data;

public class Offer
{
    public int Id { get; set; }
    public required string Provider { get; set; }
    public required string SendCurrency { get; set; }
    public required string ReceiveCurrency { get; set; }
    public decimal Fee { get; set; }
    public decimal Rate { get; set; }
    public DateTime ObservedAtUtc { get; set; }
}