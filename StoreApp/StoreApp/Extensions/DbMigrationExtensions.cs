using Microsoft.EntityFrameworkCore;
using StoreApp.Ingredients;
using StoreApp.Products;

namespace StoreApp.Extensions;

public static class DbMigrationExtensions
{
    private const int RetryAttempts = 5;
    private const int RetryDelayMs = 2000;

    private static StoreDbContext Context = null!;

    public static async Task MigrateDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        Context = scope.ServiceProvider.GetRequiredService<StoreDbContext>();

        // Make retries to apply migrations in case of transient errors or database not ready
        for (var i = 0; i < RetryAttempts; i++)
        {
            try
            {
                await Context.Database.MigrateAsync();
                break;
            }
            catch (Exception) when (i < RetryAttempts - 1)
            {
                Thread.Sleep(RetryDelayMs);
            }
        }

        await SeedDatabase();
    }

    private static async Task SeedDatabase()
    {
        //TODO: Seed database with ingredients

        if (!await Context.Products.AnyAsync())
        {
            Context.Products.AddRange(
                new Product { Name = "Chocolate Cake"},
                new Product { Name = "Vanilla Ice Cream"},
                new Product { Name = "Strawberry Smoothie"},
                new Product { Name = "Fruit Salad"}
            );
            await Context.SaveChangesAsync();
        }
    }
}
