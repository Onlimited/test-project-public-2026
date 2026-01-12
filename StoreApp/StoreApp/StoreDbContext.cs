using Microsoft.EntityFrameworkCore;
using StoreApp.Ingredients;
using StoreApp.Products;

namespace StoreApp;

public class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
    }
}
