using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RemittanceTracker.Api.Data;

namespace RemittanceTracker.Tests;

public class AppDbContextTests
{
    [Fact]
    public async Task Dates_ReadBackFromTheDatabase_AreUtc()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;

        await using (var db = new AppDbContext(options))
        {
            db.Database.EnsureCreated();
            db.Offers.Add(new Offer
            {
                Provider = "Test", SendCurrency = "GBP", ReceiveCurrency = "USD",
                Fee = 1m, Rate = 1.2m, ObservedAtUtc = DateTime.UtcNow,
            });
            await db.SaveChangesAsync();
        }

        await using (var db = new AppDbContext(options))
        {
            var offer = await db.Offers.SingleAsync();
            Assert.Equal(DateTimeKind.Utc, offer.ObservedAtUtc.Kind);
        }
    }
}