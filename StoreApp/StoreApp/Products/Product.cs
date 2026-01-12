using System.ComponentModel.DataAnnotations;
using StoreApp.Ingredients;

namespace StoreApp.Products;

public class Product
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = null!;
}

public record CreateUpdateProductDto
{
    [Required] public string Name { get; set; } = null!;
}

public record ProductDto
{
    public int Id { get; init; }
    public string Name { get; init; } = null!;

    public bool Available { get; init; }
}

public static class ProductMappingExtensions
{
    public static ProductDto AsProductDto(this Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name
        };
    }
}
