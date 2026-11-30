using System.Net.Http.Json;
using RemittanceTracker.Api.Data;

namespace RemittanceTracker.Api.Rates;

public class FrankfurterClient(HttpClient http)
{
    public async Task<ExchangeRate> GetLatestAsync(string from, string to, CancellationToken cancellationToken = default)
    {
        var response = await http.GetFromJsonAsync<FrankfurterResponse>(
            $"v1/latest?base={from}&symbols={to}", cancellationToken)
            ?? throw new InvalidOperationException("Frankfurter returned an empty response.");

        return new ExchangeRate
        {
            BaseCurrency = from,
            QuoteCurrency = to,
            Rate = response.Rates[to],
            RateDate = response.Date,
            Source = "European Central Bank via Frankfurter",
            FetchedAtUtc = DateTime.UtcNow,
        };
    }

    private record FrankfurterResponse(DateOnly Date, Dictionary<string, decimal> Rates);
}