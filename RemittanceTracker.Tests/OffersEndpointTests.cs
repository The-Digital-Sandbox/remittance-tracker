using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using RemittanceTracker.Api.Data;


namespace RemittanceTracker.Tests;

public class OffersEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task PostOffer_Valid_Returns201AndCanBeFetched()
    {
        var response = await _client.PostAsJsonAsync("/offers", new
        {
            provider = "Test Provider",
            sendCurrency = "gbp",
            receiveCurrency = "usd",
            fee = 2.5m,
            rate = 1.24m,
            deliveryMethod = "CashPickup",
            quotedAmount = 200m,
            sourceUrl = "https://example.com/quote",
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var fetched = await _client.GetAsync(response.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
    }

    [Fact]
    public async Task PostOffer_Invalid_Returns400WithEveryError()
    {
        var response = await _client.PostAsJsonAsync("/offers", new
        {
            provider = "",
            sendCurrency = "pounds",
            receiveCurrency = "usd",
            fee = -1m,
            rate = 0m,
            quotedAmount = 0m,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("provider", body);
        Assert.Contains("sendCurrency", body);
        Assert.Contains("fee", body);
        Assert.Contains("rate", body);
        Assert.Contains("deliveryMethod", body);
        Assert.Contains("quotedAmount", body);
    }

    [Fact]
    public async Task PostOffer_WithRate_StoresBenchmark()
    {
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.ExchangeRates.Add(new ExchangeRate
            {
                BaseCurrency = "GBP",
                QuoteCurrency = "USD",
                Rate = 1.2345m,
                RateDate = new DateOnly(2026, 12, 3),
                Source = "Test",
                FetchedAtUtc = DateTime.UtcNow,
            });
            await db.SaveChangesAsync(); 
        }

        var response = await _client.PostAsJsonAsync("/offers", new
        {
            provider = "Test Provider",
            sendCurrency = "gbp",
            receiveCurrency = "usd",
            fee = 2.5m, 
            rate = 1.24m, 
            deliveryMethod = "CashPickup",
            quotedAmount = 200m,
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var offer = await response.Content.ReadFromJsonAsync<OfferBenchmarkResponse>();
        Assert.NotNull(offer);
        Assert.Equal(1.2345m, offer.BenchmarkRate);
        Assert.Equal(new DateOnly(2026, 12, 3), offer.BenchmarkRateDate);
        Assert.Equal("Test", offer.BenchmarkSource);
    }

    [Fact]
    public async Task PostOffer_NoRateForCorridor_StoresNullBenchmark()
    {
        var response = await _client.PostAsJsonAsync("/offers", new
        {
            provider = "Test Provider",
            sendCurrency = "gbp",
            receiveCurrency = "lbp",
            fee = 2.5m, 
            rate = 1.24m, 
            deliveryMethod = "CashPickup",
            quotedAmount = 200m,
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var offer = await response.Content.ReadFromJsonAsync<OfferBenchmarkResponse>();
        Assert.NotNull(offer);
        Assert.Null(offer.BenchmarkRate);
        Assert.Null(offer.BenchmarkRateDate);
        Assert.Null(offer.BenchmarkSource);
    }

    public record OfferBenchmarkResponse(
        decimal? BenchmarkRate,
        DateOnly? BenchmarkRateDate,
        string? BenchmarkSource);
}