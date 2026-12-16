using ShopApi.Models;

namespace ShopApi.Services;

public class ProductCatalog
{
    private static readonly List<Product> Products = new()
    {
        new() { Id = 1, Name = "Bàn phím cơ", Price = 850_000 },
        new() { Id = 2, Name = "Chuột không dây", Price = 320_000 },
        new() { Id = 3, Name = "Tai nghe", Price = 540_000 },
        new() { Id = 4, Name = "Lót chuột", Price = 90_000 },
    };

    public List<Product> All() => Products;

    public Product? Find(int id) => Products.FirstOrDefault(p => p.Id == id);
}
