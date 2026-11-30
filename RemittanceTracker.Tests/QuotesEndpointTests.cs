using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using RemittanceTracker.Api.Contracts;
using RemittanceTracker.Api.Data;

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
                BaseCurrency = "GBP", QuoteCurrency = "USD", Rate = 1.30m,
                RateDate = new DateOnly(2026, 11, 30), Source = "Test", FetchedAtUtc = DateTime.UtcNow,
            });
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
}