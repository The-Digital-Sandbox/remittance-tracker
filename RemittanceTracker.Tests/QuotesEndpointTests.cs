using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using RemittanceTracker.Api.Contracts;
using RemittanceTracker.Api.Data;
using RemittanceTracker.Api.Domain;

namespace RemittanceTracker.Tests;

public class QuotesEndpointTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public QuotesEndpointTests(ApiFactory factory)
    {
        _client = factory.CreateClient();

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (!db.ExchangeRates.Any())
        {
            db.ExchangeRates.Add(new ExchangeRate
            {
                BaseCurrency = "GBP",
                QuoteCurrency = "USD",
                Rate = 1.30m,
                RateDate = new DateOnly(2026, 11, 30),
                Source = "Test",
                FetchedAtUtc = DateTime.UtcNow,
            });
            db.Offers.AddRange(
    TestOffer("Provider A", 1.99m, 1.25m),
    TestOffer("Provider B", 0m, 1.21m),
    TestOffer("Provider C", 4.99m, 1.26m));
            db.SaveChanges();
        }
    }

    [Fact]
    public async Task GetQuotes_UsesStoredRateAndSortsCheapestFirst()
    {
        var response = await _client.GetFromJsonAsync<QuotesResponse>("/quotes?amount=200");

        Assert.NotNull(response);
        Assert.Equal(1.30m, response.MidMarketRate);
        var quotes = response.Quotes.ToList();
        Assert.Equal(3, quotes.Count);
        Assert.Equal("Provider A", quotes[0].Provider);
        Assert.Equal("Provider B", quotes[^1].Provider);
    }

    [Fact]
    public async Task GetQuotes_WithoutAmount_Returns400()
    {
        var response = await _client.GetAsync("/quotes");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetQuotes_ForAnAmountWithNoQuotes_ReturnsEmptyList()
    {
        var response = await _client.GetFromJsonAsync<QuotesResponse>("/quotes?amount=500");

        Assert.NotNull(response);
        Assert.Empty(response.Quotes);
    }

    private static Offer TestOffer(string provider, decimal fee, decimal rate) => new()
    {
        Provider = provider,
        SendCurrency = "GBP",
        ReceiveCurrency = "USD",
        Fee = fee,
        Rate = rate,
        DeliveryMethod = DeliveryMethod.BankAccount,
        QuotedAmount = 200m,
        ObservedAtUtc = DateTime.UtcNow,
    };
}