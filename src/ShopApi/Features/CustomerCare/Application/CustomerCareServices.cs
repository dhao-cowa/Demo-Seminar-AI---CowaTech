using ShopApi.Features.CustomerCare.Domain;
using ShopApi.Features.Orders.Application;

namespace ShopApi.Features.CustomerCare.Application;

public sealed record VipCustomerView(string CustomerName, int OrderCount, decimal TotalAmount);

/// Service của feature customer-care (chỉ đọc): cửa vào duy nhất cho vòng ngoài.
public interface ICustomerCareServices
{
    /// Đơn bị đánh dấu lỗi để chăm sóc khách hàng liên hệ riêng với khách.
    IReadOnlyList<OrderView> GetErrorOrders();

    /// Khách thuộc diện theo dõi VIP tại thời điểm hiện tại (tính lại mỗi lần xem, không lưu).
    IReadOnlyList<VipCustomerView> GetVipCustomers();
}

internal sealed class CustomerCareServices(IOrderServices orders, TimeProvider clock) : ICustomerCareServices
{
    public IReadOnlyList<OrderView> GetErrorOrders() => orders.GetErrorOrders();

    public IReadOnlyList<VipCustomerView> GetVipCustomers()
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var days_back = -VipRules.WindowDays;
        var window_start = now.AddDays(days_back);
        var summaries = orders.GetCreatedBetween(window_start, now).Select(ToSummary);

        return VipRules.Find(summaries, now)
            .Select(customer => new VipCustomerView(customer.CustomerName, customer.OrderCount, customer.TotalAmount))
            .ToList();
    }

    private static OrderSummary ToSummary(OrderView order)
    {
        var is_received = order.Status == "Received";
        return new OrderSummary(order.CustomerName, order.Total, order.CreatedAt, is_received);
    }
}
