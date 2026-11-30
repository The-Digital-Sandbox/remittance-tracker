using RemittanceTracker.Api.Domain;
using Microsoft.EntityFrameworkCore;
using RemittanceTracker.Api.Data;  
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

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

const decimal midRate = 1.27m;
var offers = new List<ProviderOffer>
{
    new("Provider A", 1.99m, 1.25m),
    new("Provider B", 0m, 1.21m),
    new("Provider C", 4.99m, 1.26m),
};

app.MapGet("/quotes", (decimal amount) =>
    offers
        .Select(o => new Quote(o.Provider, amount, o.Fee, o.Rate, midRate))
        .OrderBy(q => q.TotalCost));

app.MapGet("/corridors", () => corridors);

app.Run();

