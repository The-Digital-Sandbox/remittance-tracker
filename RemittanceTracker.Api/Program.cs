using RemittanceTracker.Api.Contracts;
using RemittanceTracker.Api.Domain;
using Microsoft.EntityFrameworkCore;
using RemittanceTracker.Api.Data;
using RemittanceTracker.Api.Rates;
using System.Text.Json.Serialization;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddHttpClient<FrankfurterClient>(client =>
    client.BaseAddress = new Uri("https://api.frankfurter.dev/"));
builder.Services.AddHostedService<ExchangeRateRefresher>();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var corridors = new List<Corridor>
{
    new("GB", "LB", "GBP", "USD"),
    new("GB", "LB", "GBP", "LBP"),
};

app.MapGet("/quotes", async (decimal amount, AppDbContext db) =>
{
    var midRate = await db.ExchangeRates
        .Where(r => r.BaseCurrency == "GBP" && r.QuoteCurrency == "USD")
        .OrderByDescending(r => r.RateDate)
        .FirstOrDefaultAsync();

    if (midRate is null)
        return Results.Problem("No exchange rate is available yet. Try again shortly.", statusCode: 503);

    var offers = await db.Offers
        .Where(o => o.SendCurrency == "GBP" && o.ReceiveCurrency == "USD")
        .ToListAsync();

    var quotes = offers
        .Where(o => o.QuotedAmount == amount)
        .Select(o => (Offer: o, Quote: new Quote(o.Provider, amount, o.Fee, o.Rate, midRate.Rate)))
        .OrderBy(x => x.Quote.TotalCost)
        .Select(x => new ProviderQuote(
            x.Offer.Provider, x.Offer.DeliveryMethod, x.Offer.Fee, x.Offer.Rate,
            x.Quote.AmountReceived, x.Quote.FxMarginPercent, x.Quote.TotalCost, x.Quote.TotalCostPercent,
            x.Offer.SourceUrl, x.Offer.ObservedAtUtc));

    return Results.Ok(new QuotesResponse(midRate.Rate, midRate.RateDate, midRate.Source, quotes));
});

app.MapGet("/corridors", () => corridors);

app.MapPost("/offers", async (CreateOfferRequest request, AppDbContext db) =>
{
    var errors = request.Validate();
    if (errors.Count > 0)
        return Results.ValidationProblem(errors);

    var sendCurrency = request.SendCurrency.ToUpperInvariant();
    var receiveCurrency = request.ReceiveCurrency.ToUpperInvariant();

    var benchmark = await db.ExchangeRates
        .Where(r => r.BaseCurrency == sendCurrency && r.QuoteCurrency == receiveCurrency)
        .OrderByDescending(r => r.RateDate)
        .FirstOrDefaultAsync();

    var offer = new Offer
    {
        Provider = request.Provider.Trim(),
        SendCurrency = sendCurrency,
        ReceiveCurrency = receiveCurrency,
        Fee = request.Fee,
        Rate = request.Rate,
        ObservedAtUtc = DateTime.UtcNow,
        DeliveryMethod = request.DeliveryMethod!.Value,
        QuotedAmount = request.QuotedAmount,
        SourceUrl = request.SourceUrl,
        BenchmarkRate = benchmark?.Rate,
        BenchmarkRateDate = benchmark?.RateDate,
        BenchmarkSource = benchmark?.Source, 
    };

    db.Offers.Add(offer);
    await db.SaveChangesAsync();

    return Results.Created($"/offers/{offer.Id}", offer);
});

app.MapGet("/offers/{id:int}", async (int id, AppDbContext db) =>
    await db.Offers.FindAsync(id) is { } offer
        ? Results.Ok(offer)
        : Results.NotFound());

app.Run();

