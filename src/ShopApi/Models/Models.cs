namespace ShopApi.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
}

public enum VoucherType
{
    Percent, // Value = % giảm
    Fixed    // Value = số tiền giảm
}

// Module "nông": mọi trường đều public set, luật nằm rải ở các service.
public class Voucher
{
    public string Code { get; set; } = "";
    public VoucherType Type { get; set; }
    public decimal Value { get; set; }
    public decimal MinOrder { get; set; }
    public decimal? MaxDiscount { get; set; }
    public int Quantity { get; set; }
    public int Used { get; set; }
    public DateTime? ExpiresAt { get; set; }
}

public class OrderItem
{
    public int ProductId { get; set; }
    public string Name { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}

public class Order
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = "";
    public List<OrderItem> Items { get; set; } = new();
    public string? VoucherCode { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Tax { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; }

    /// Received: đơn được nhận bình thường. Error: đơn bị đánh dấu lỗi, chờ bộ phận chăm sóc khách hàng liên hệ.
    public OrderStatus Status { get; set; } = OrderStatus.Received;
    public string? ErrorReason { get; set; }
}

public enum OrderStatus
{
    Received,
    Error
}

// Toàn bộ dữ liệu lưu trong một file JSON.
public class ShopData
{
    public List<Product> Products { get; set; } = new();
    public List<Voucher> Vouchers { get; set; } = new();
    public List<Order> Orders { get; set; } = new();
}
