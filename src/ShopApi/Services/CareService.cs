using ShopApi.Data;
using ShopApi.Models;

namespace ShopApi.Services;

/// Dữ liệu cho bộ phận chăm sóc khách hàng: đơn bị đánh dấu lỗi và danh sách khách VIP.
public class CareService
{
    private readonly JsonFileStore _store;
    private readonly TimeProvider _clock;

    public CareService(JsonFileStore store, TimeProvider clock)
    {
        _store = store;
        _clock = clock;
    }

    /// Các đơn bị đánh dấu lỗi, mới nhất trước.
    public List<Order> ErrorOrders()
        => _store.Load().Orders
            .Where(o => o.Status == OrderStatus.Error)
            .OrderByDescending(o => o.CreatedAt)
            .ToList();

    public IReadOnlyList<VipCustomer> VipCustomers()
        => VipRules.Find(_store.Load().Orders, _clock.GetUtcNow().UtcDateTime);

    /// Đánh dấu lỗi một đơn đã nhận (ví dụ kho báo số liệu thực tế lệch với phần mềm).
    /// Trả null nếu không có đơn. Đơn đã ở trạng thái lỗi thì ném ArgumentException.
    public Order? ReportError(Guid orderId, string reason)
    {
        var data = _store.Load();
        var order = data.Orders.FirstOrDefault(o => o.Id == orderId);
        if (order is null)
            return null;
        if (order.Status == OrderStatus.Error)
            throw new ArgumentException("Đơn đã được đánh dấu lỗi trước đó");

        order.Status = OrderStatus.Error;
        order.ErrorReason = reason.Trim();
        _store.Save(data);
        return order;
    }
}
