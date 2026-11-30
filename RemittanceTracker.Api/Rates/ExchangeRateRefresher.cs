using Microsoft.EntityFrameworkCore;
using RemittanceTracker.Api.Data;

namespace RemittanceTracker.Api.Rates;

public class ExchangeRateRefresher(IServiceScopeFactory scopes, ILogger<ExchangeRateRefresher> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(6));
        do
        {
            try
            {
                using var scope = scopes.CreateScope();
                var client = scope.ServiceProvider.GetRequiredService<FrankfurterClient>();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var rate = await client.GetLatestAsync("GBP", "USD", stoppingToken);
                var alreadyStored = await db.ExchangeRates.AnyAsync(r =>
                    r.BaseCurrency == rate.BaseCurrency &&
                    r.QuoteCurrency == rate.QuoteCurrency &&
                    r.RateDate == rate.RateDate, stoppingToken);

                if (!alreadyStored)
                {
                    db.ExchangeRates.Add(rate);
                    await db.SaveChangesAsync(stoppingToken);
                }

                logger.LogInformation("GBP/USD is {Rate} for {Date}", rate.Rate, rate.RateDate);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Could not refresh the exchange rate");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}