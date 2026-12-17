using ShopApi.Features.Products.Domain;

namespace ShopApi.Features.Products.Application;

/// Mặt hàng trả ra ngoài feature (vòng ngoài, feature khác).
public sealed record ProductView(int Id, string Name, decimal Price, int Stock);

/// Dữ liệu lưu trữ của một mặt hàng (snapshot), dùng ở cổng repository.
public sealed record ProductData(int Id, string Name, decimal Price, int Stock);

/// Cổng đọc / ghi dữ liệu mặt hàng. Vòng ngoài cài đặt; feature tự đổi dữ liệu ↔ aggregate.
public interface IProductRepository
{
    IReadOnlyList<ProductData> GetAll();
    int GetNextId();
    void Add(ProductData product);
    void Update(IEnumerable<ProductData> products);
}

/// Đổi dữ liệu lưu trữ ↔ aggregate Product (chỉ trong feature).
internal static class ProductMapping
{
    public static ProductView ToView(this Product product) => new(product.Id, product.Name, product.Price, product.Stock);

    public static Product ToDomain(this ProductData data) => Product.Restore(data.Id, data.Name, data.Price, data.Stock);

    public static ProductData ToData(this Product product) => new(product.Id, product.Name, product.Price, product.Stock);
}
