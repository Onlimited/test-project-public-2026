using Microsoft.EntityFrameworkCore;

namespace StoreApp.Products;

internal static class ProductApi
{
    public static RouteGroupBuilder MapProductEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/products");

        group.WithTags("Products");

        group.MapGet("/",
            async (StoreDbContext db) =>
            {
                return await db.Products
                    .Select(t => t.AsProductDto())
                    .AsNoTracking()
                    .ToListAsync();
            });

        return group;
    }
}
