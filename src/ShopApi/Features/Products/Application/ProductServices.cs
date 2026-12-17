using ShopApi.Features.Products.Domain;

namespace ShopApi.Features.Products.Application;

/// Giá và tồn hiện tại của một mặt hàng.
public sealed record ProductStock(int ProductId, string Name, decimal Price, int Stock);

/// Một dòng cần trừ tồn.
public sealed record StockDeduction(int ProductId, int Quantity);

/// Service của feature product: cửa vào duy nhất cho vòng ngoài và feature khác.
public interface IProductServices
{
    /// Danh sách mặt hàng kèm tồn.
    IReadOnlyList<ProductView> List();

    /// Thêm mặt hàng (tự cấp Id); tên rỗng thì ném DomainException.
    ProductView Create(string name, decimal price, int stock);

    /// Giá và tồn của các mặt hàng có thật trong danh sách; mã không có thì không trả về. (cho checkout)
    IReadOnlyList<ProductStock> GetStock(IEnumerable<int> product_ids);

    /// Trừ tồn cho từng dòng; Product tự kiểm tồn không âm. (cho checkout)
    void DeductStock(IEnumerable<StockDeduction> lines);
}

internal sealed class ProductServices(IProductRepository products) : IProductServices
{
    public IReadOnlyList<ProductView> List() => products.GetAll().Select(data => data.ToDomain()).Select(product => product.ToView()).ToList();

    public ProductView Create(string name, decimal price, int stock)
    {
        var id = products.GetNextId();
        var product = Product.Create(id, name, price, stock);
        var data = product.ToData();
        products.Add(data);
        return product.ToView();
    }

    public IReadOnlyList<ProductStock> GetStock(IEnumerable<int> product_ids)
    {
        var wanted = product_ids.ToHashSet();
        return products.GetAll()
            .Where(data => wanted.Contains(data.Id))
            .Select(data => new ProductStock(data.Id, data.Name, data.Price, data.Stock))
            .ToList();
    }

    public void DeductStock(IEnumerable<StockDeduction> lines)
    {
        var all = products.GetAll().Select(data => data.ToDomain()).ToDictionary(aggregate => aggregate.Id);
        foreach (var line in lines)
        {
            if (!all.TryGetValue(line.ProductId, out var product))
                throw new Shared.DomainException("Sản phẩm không tồn tại");
            product.DeductStock(line.Quantity);
        }

        var updated = all.Values.Select(aggregate => aggregate.ToData());
        products.Update(updated);
    }
}
