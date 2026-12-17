namespace ShopApi.Features.CustomerCare.Domain;

/// Thông tin của một đơn cần cho việc xét khách VIP.
public sealed record OrderSummary(string CustomerName, decimal Total, DateTime CreatedAt, bool IsReceived);

public sealed record VipCustomer(string CustomerName, int OrderCount, decimal TotalAmount);

/// Luật khách VIP: trong 30 ngày gần nhất (tính lùi từ "bây giờ", đúng 30 ngày trước vẫn tính)
/// có hơn 10 hoá đơn VÀ tổng tiền hơn 1 tỷ đồng.
///  - Chỉ tính đơn được nhận; đơn bị đánh dấu lỗi không tính.
///  - Số tiền là tổng thanh toán của đơn.
///  - Khách nhận diện theo tên, không phân biệt hoa thường và khoảng trắng hai đầu.
///  - Danh sách xếp theo tổng tiền giảm dần.
public static class VipRules
{
    public const int MinOrderCountExclusive = 10;
    public const decimal MinTotalExclusive = 1_000_000_000m;
    public const int WindowDays = 30;

    public static IReadOnlyList<VipCustomer> Find(IEnumerable<OrderSummary> orders, DateTime now)
    {
        var days_back = -WindowDays;
        var window_start = now.AddDays(days_back);

        return orders
            .Where(order => order.IsReceived && order.CreatedAt >= window_start && order.CreatedAt <= now)
            .GroupBy(order => order.CustomerName.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(ToVipCustomer)
            .Where(customer => customer.OrderCount > MinOrderCountExclusive && customer.TotalAmount > MinTotalExclusive)
            .OrderByDescending(customer => customer.TotalAmount)
            .ToList();
    }

    /// Gộp các đơn của một khách: tên (bỏ khoảng trắng hai đầu), số đơn, tổng tiền.
    private static VipCustomer ToVipCustomer(IGrouping<string, OrderSummary> customer_orders)
    {
        var name = customer_orders.First().CustomerName.Trim();
        var order_count = customer_orders.Count();
        var total_amount = customer_orders.Sum(order => order.Total);
        return new VipCustomer(name, order_count, total_amount);
    }
}
