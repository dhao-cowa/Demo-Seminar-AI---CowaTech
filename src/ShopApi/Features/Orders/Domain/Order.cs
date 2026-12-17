using ShopApi.Shared;

namespace ShopApi.Features.Orders.Domain;

public enum OrderStatus
{
    Received, // đơn được nhận bình thường
    Error     // đơn bị đánh dấu lỗi, chờ bộ phận chăm sóc khách hàng liên hệ
}

/// Một dòng của đơn: lưu tên và đơn giá tại thời điểm đặt.
public sealed record OrderItem(int ProductId, string Name, decimal UnitPrice, int Quantity);

/// Aggregate đơn hàng. Trạng thái chỉ đổi qua MarkError.
public sealed class Order
{
    private readonly List<OrderItem> _items;

    public Guid Id { get; }
    public string CustomerName { get; }
    public IReadOnlyList<OrderItem> Items => _items;
    public string? VoucherCode { get; }
    public decimal Subtotal { get; }
    public decimal Tax { get; }
    public decimal Discount { get; }
    public decimal Total { get; }
    public DateTime CreatedAt { get; }
    public OrderStatus Status { get; private set; }
    public string? ErrorReason { get; private set; }

    private Order(Guid id, string customer_name, IEnumerable<OrderItem> items, string? voucher_code,
        decimal subtotal, decimal tax, decimal discount, decimal total, DateTime created_at,
        OrderStatus status, string? error_reason)
    {
        Id = id;
        CustomerName = customer_name;
        _items = items.ToList();
        VoucherCode = voucher_code;
        Subtotal = subtotal;
        Tax = tax;
        Discount = discount;
        Total = total;
        CreatedAt = created_at;
        Status = status;
        ErrorReason = error_reason;
    }

    /// Tạo đơn ở trạng thái được nhận. Tên khách bắt buộc vì dùng để nhận diện khách.
    public static Order Create(string customer_name, IEnumerable<OrderItem> items, string? voucher_code,
        decimal subtotal, decimal tax, decimal discount, decimal total, DateTime created_at)
    {
        if (string.IsNullOrWhiteSpace(customer_name))
            throw new DomainException("Thiếu tên khách");

        var id = Guid.NewGuid();
        var name = customer_name.Trim();
        return new Order(id, name, items, voucher_code,
            subtotal, tax, discount, total, created_at, OrderStatus.Received, error_reason: null);
    }

    /// Dựng lại từ dữ liệu đã lưu (không kiểm tra lại luật tạo).
    public static Order Restore(Guid id, string customer_name, IEnumerable<OrderItem> items, string? voucher_code,
        decimal subtotal, decimal tax, decimal discount, decimal total, DateTime created_at,
        OrderStatus status, string? error_reason)
        => new(id, customer_name, items, voucher_code, subtotal, tax, discount, total, created_at, status, error_reason);

    /// Đánh dấu lỗi (thiếu hàng lúc đặt, hoặc kho báo lệch sau đó). Đơn đã lỗi thì không đánh dấu lại.
    public void MarkError(string reason)
    {
        if (Status == OrderStatus.Error)
            throw new DomainException("Đơn đã được đánh dấu lỗi trước đó");
        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Thiếu lý do báo lỗi");

        Status = OrderStatus.Error;
        ErrorReason = reason.Trim();
    }
}
