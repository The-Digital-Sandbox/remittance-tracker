namespace RemittanceTracker.Api.Data;
using RemittanceTracker.Api.Domain;

public class Offer
{
    public int Id { get; set; }
    public required string Provider { get; set; }
    public required string SendCurrency { get; set; }
    public required string ReceiveCurrency { get; set; }
    public decimal Fee { get; set; }
    public decimal Rate { get; set; }
    public DateTime ObservedAtUtc { get; set; }
    public DeliveryMethod DeliveryMethod { get; set; }
    public decimal QuotedAmount { get; set; }
    public string? SourceUrl { get; set; }
    public decimal? BenchmarkRate { get; set;}
    public string? BenchmarkSource { get; set; }
    public DateOnly? BenchmarkRateDate { get; set; }
}