namespace RemittanceTracker.Api.Data;

public class ExchangeRate
{
    public int Id { get; set; }
    public required string BaseCurrency { get; set; }
    public required string QuoteCurrency { get; set; }
    public decimal Rate { get; set; }
    public DateOnly RateDate { get; set; }
    public required string Source { get; set; }
    public DateTime FetchedAtUtc { get; set; }
}