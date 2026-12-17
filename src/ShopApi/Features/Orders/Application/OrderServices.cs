using ShopApi.Features.Orders.Domain;

namespace ShopApi.Features.Orders.Application;

public sealed record OrderLineRecord(int ProductId, string Name, decimal UnitPrice, int Quantity);

/// Kết quả checkout đưa sang để ghi đơn. ErrorReason khác null nghĩa là đơn bị đánh dấu lỗi ngay khi ghi.
public sealed record OrderRecord(
    string CustomerName, IReadOnlyList<OrderLineRecord> Items, string? VoucherCode,
    decimal Subtotal, decimal Tax, decimal Discount, decimal Total, DateTime CreatedAt, string? ErrorReason);

/// Service của feature order: cửa vào duy nhất cho vòng ngoài và feature khác.
public interface IOrderServices
{
    /// Danh sách đơn, mới nhất trước.
    IReadOnlyList<OrderView> List();

    /// Kho báo số liệu thực tế lệch: đánh dấu lỗi một đơn đã nhận. Trả null khi không có đơn.
    OrderView? ReportError(Guid order_id, string reason);

    /// Tạo và lưu đơn từ kết quả checkout; Order tự kiểm tên khách. (cho checkout)
    OrderView Record(OrderRecord record);

    /// Đơn bị đánh dấu lỗi, mới nhất trước. (cho customer-care)
    IReadOnlyList<OrderView> GetErrorOrders();

    /// Đơn tạo trong khoảng [from, to], tính cả hai đầu. (cho customer-care)
    IReadOnlyList<OrderView> GetCreatedBetween(DateTime from, DateTime to);
}

internal sealed class OrderServices(IOrderRepository orders) : IOrderServices
{
    public IReadOnlyList<OrderView> List()
        => orders.GetAll().Select(order => order.ToDomain()).OrderByDescending(order => order.CreatedAt).Select(order => order.ToView()).ToList();

    public OrderView? ReportError(Guid order_id, string reason)
    {
        var order = orders.Find(order_id)?.ToDomain();
        if (order is null)
            return null;

        order.MarkError(reason);
        var data = order.ToData();
        orders.Update(data);
        return order.ToView();
    }

    public OrderView Record(OrderRecord record)
    {
        var items = record.Items.Select(item => new OrderItem(item.ProductId, item.Name, item.UnitPrice, item.Quantity));
        var order = Order.Create(record.CustomerName, items, record.VoucherCode,
            record.Subtotal, record.Tax, record.Discount, record.Total, record.CreatedAt);

        if (record.ErrorReason is not null)
            order.MarkError(record.ErrorReason);

        var data = order.ToData();
        orders.Add(data);
        return order.ToView();
    }

    public IReadOnlyList<OrderView> GetErrorOrders()
        => orders.GetAll().Select(order => order.ToDomain())
            .Where(order => order.Status == OrderStatus.Error)
            .OrderByDescending(order => order.CreatedAt)
            .Select(order => order.ToView())
            .ToList();

    public IReadOnlyList<OrderView> GetCreatedBetween(DateTime from, DateTime to)
        => orders.GetAll().Select(order => order.ToDomain())
            .Where(order => order.CreatedAt >= from && order.CreatedAt <= to)
            .Select(order => order.ToView())
            .ToList();
}
