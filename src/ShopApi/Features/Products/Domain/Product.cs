using ShopApi.Shared;

namespace ShopApi.Features.Products.Domain;

/// Aggregate mặt hàng: tên, giá, tồn kho. Tồn kho chỉ giảm qua DeductStock và không bao giờ âm.
public sealed class Product
{
    public int Id { get; }
    public string Name { get; }
    public decimal Price { get; }
    public int Stock { get; private set; }

    private Product(int id, string name, decimal price, int stock)
    {
        Id = id;
        Name = name;
        Price = price;
        Stock = stock;
    }

    /// Thêm mặt hàng mới. Tên không được rỗng.
    public static Product Create(int id, string name, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Thiếu tên mặt hàng");

        return new Product(id, name, price, stock);
    }

    /// Dựng lại từ dữ liệu đã lưu (không kiểm tra lại luật tạo).
    public static Product Restore(int id, string name, decimal price, int stock) => new(id, name, price, stock);

    /// Trừ tồn khi một đơn được nhận.
    public void DeductStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Số lượng trừ tồn phải lớn hơn 0");
        if (quantity > Stock)
        {
            var message = $"Kho không đủ hàng: {Name} (cần {quantity}, còn {Stock})";
            throw new DomainException(message);
        }

        Stock -= quantity;
    }
}
