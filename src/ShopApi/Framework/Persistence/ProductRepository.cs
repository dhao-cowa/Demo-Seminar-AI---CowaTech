using ShopApi.Features.Products.Application;

namespace ShopApi.Framework.Persistence;

/// Cài cổng IProductRepository (product) trên phần "Products" của file dữ liệu.
internal sealed class ProductRepository(JsonFileStore store) : IProductRepository
{
    private const string Section = "Products";

    public IReadOnlyList<ProductData> GetAll() => store.ReadList<ProductData>(Section);

    public int GetNextId()
    {
        var all = GetAll();
        return all.Count == 0 ? 1 : all.Max(stored => stored.Id) + 1;
    }

    public void Add(ProductData product)
    {
        var products = GetAll().Append(product);
        Update(products);
    }

    public void Update(IEnumerable<ProductData> products)
    {
        var changed = products.ToDictionary(product => product.Id);
        var kept = GetAll().Where(stored => !changed.ContainsKey(stored.Id));
        var merged = kept.Concat(changed.Values).OrderBy(product => product.Id);
        store.WriteList(Section, merged);
    }
}

/// Lần chạy đầu (chưa có file dữ liệu): tạo sẵn vài mặt hàng mẫu qua IProductServices.Create.
internal sealed class ProductSeeder(JsonFileStore store, IServiceScopeFactory scopes) : IHostedService
{
    public Task StartAsync(CancellationToken cancellation_token)
    {
        if (store.HasDataFile)
            return Task.CompletedTask;

        using var scope = scopes.CreateScope();
        var products = scope.ServiceProvider.GetRequiredService<IProductServices>();
        products.Create("Bàn phím cơ", 850_000, 10);
        products.Create("Chuột không dây", 320_000, 20);
        products.Create("Tai nghe", 540_000, 15);
        products.Create("Lót chuột", 90_000, 50);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellation_token) => Task.CompletedTask;
}
