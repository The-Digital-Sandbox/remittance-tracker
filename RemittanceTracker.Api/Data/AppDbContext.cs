using Microsoft.EntityFrameworkCore;
using RemittanceTracker.Api.Domain;

namespace RemittanceTracker.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Offer> Offers => Set<Offer>();
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DeliveryMethod>().HaveConversion<string>();
    }
    public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();
}

