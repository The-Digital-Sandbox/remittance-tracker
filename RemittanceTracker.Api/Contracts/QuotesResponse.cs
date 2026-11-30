using RemittanceTracker.Api.Domain;

namespace RemittanceTracker.Api.Contracts;

public record QuotesResponse(decimal MidMarketRate, DateOnly RateDate, string RateSource, IEnumerable<Quote> Quotes);