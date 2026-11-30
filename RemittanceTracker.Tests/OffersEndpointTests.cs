using System.Net;
using System.Net.Http.Json;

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
}