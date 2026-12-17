using ShopApi.Features.Orders.Domain;

namespace ShopApi.Features.Orders.Application;

public sealed record OrderItemView(int ProductId, string Name, decimal UnitPrice, int Quantity);

/// Đơn trả ra ngoài feature. Status là "Received" hoặc "Error".
public sealed record OrderView(
    Guid Id, string CustomerName, IReadOnlyList<OrderItemView> Items, string? VoucherCode,
    decimal Subtotal, decimal Tax, decimal Discount, decimal Total, DateTime CreatedAt,
    string Status, string? ErrorReason);

/// Dữ liệu lưu trữ của một dòng đơn (snapshot).
public sealed record OrderItemData(int ProductId, string Name, decimal UnitPrice, int Quantity);

/// Dữ liệu lưu trữ của một đơn (snapshot), dùng ở cổng repository. Status là "Received" hoặc "Error".
public sealed record OrderData(
    Guid Id, string CustomerName, IReadOnlyList<OrderItemData> Items, string? VoucherCode,
    decimal Subtotal, decimal Tax, decimal Discount, decimal Total, DateTime CreatedAt,
    string Status, string? ErrorReason);

/// Cổng đọc / ghi dữ liệu đơn. Vòng ngoài cài đặt; feature tự đổi dữ liệu ↔ aggregate.
public interface IOrderRepository
{
    IReadOnlyList<OrderData> GetAll();
    OrderData? Find(Guid id);
    void Add(OrderData order);
    void Update(OrderData order);
}

/// Đổi dữ liệu lưu trữ ↔ aggregate Order (chỉ trong feature).
internal static class OrderMapping
{
    public static OrderView ToView(this Order order)
    {
        var items = order.Items.Select(item => new OrderItemView(item.ProductId, item.Name, item.UnitPrice, item.Quantity)).ToList();
        var status = order.Status.ToString();
        return new OrderView(order.Id, order.CustomerName, items, order.VoucherCode,
            order.Subtotal, order.Tax, order.Discount, order.Total, order.CreatedAt, status, order.ErrorReason);
    }

    public static Order ToDomain(this OrderData data)
    {
        var stored_items = data.Items ?? Array.Empty<OrderItemData>();
        var items = stored_items.Select(item => new OrderItem(item.ProductId, item.Name, item.UnitPrice, item.Quantity));
        var status = Enum.Parse<OrderStatus>(data.Status);
        return Order.Restore(data.Id, data.CustomerName, items, data.VoucherCode,
            data.Subtotal, data.Tax, data.Discount, data.Total, data.CreatedAt, status, data.ErrorReason);
    }

    public static OrderData ToData(this Order order)
    {
        var items = order.Items.Select(item => new OrderItemData(item.ProductId, item.Name, item.UnitPrice, item.Quantity)).ToList();
        var status = order.Status.ToString();
        return new OrderData(order.Id, order.CustomerName, items, order.VoucherCode,
            order.Subtotal, order.Tax, order.Discount, order.Total, order.CreatedAt, status, order.ErrorReason);
    }
}
