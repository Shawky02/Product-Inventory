using LuftBorn.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LuftBorn.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken = default)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);

        if (await dbContext.Products.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTime.UtcNow;

        var peripherals = new Category { Name = "Peripherals", CreatedAtUtc = now };
        var displays = new Category { Name = "Displays", CreatedAtUtc = now };
        var accessories = new Category { Name = "Accessories", CreatedAtUtc = now };

        var seedProducts = new List<Product>
        {
            new() { Name = "Mechanical Keyboard", Category = peripherals, Price = 89.99m, StockQuantity = 40, CreatedAtUtc = now },
            new() { Name = "27\" 4K Monitor", Category = displays, Price = 329.00m, StockQuantity = 15, CreatedAtUtc = now },
            new() { Name = "USB-C Docking Station", Category = accessories, Price = 149.50m, StockQuantity = 25, CreatedAtUtc = now }
        };

        await dbContext.Products.AddRangeAsync(seedProducts, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
