using System.Net;
using System.Net.Http.Json;
using RemittanceTracker.Api.Domain;

namespace RemittanceTracker.Tests;

public class QuotesEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetQuotes_ReturnsAllOffersCheapestFirst()
    {
        var quotes = await _client.GetFromJsonAsync<List<Quote>>("/quotes?amount=200");

        Assert.NotNull(quotes);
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