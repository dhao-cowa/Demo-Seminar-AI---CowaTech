using ShopApi.Data;
using ShopApi.Models;

namespace ShopApi.Services;

public class ProductService
{
    private readonly JsonFileStore _store;

    public ProductService(JsonFileStore store) => _store = store;

    public List<Product> List() => _store.Load().Products;

    public Product Create(CreateProductRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Name))
            throw new ArgumentException("Thiếu tên mặt hàng");

        var data = _store.Load();
        var product = new Product
        {
            Id = data.Products.Count == 0 ? 1 : data.Products.Max(p => p.Id) + 1,
            Name = req.Name,
            Price = req.Price,
            Stock = req.Stock
        };
        data.Products.Add(product);
        _store.Save(data);
        return product;
    }
}
