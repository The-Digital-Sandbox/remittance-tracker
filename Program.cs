var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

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

app.MapGet("/corridors", () => corridors);

app.Run();

record Corridor(string FromCountry, string ToCountry, string SendCurrency, string ReceiveCurrency);
