using ShopApi.Models;

namespace ShopApi.Services;

public record VipCustomer(string CustomerName, int OrderCount, decimal TotalAmount);

/// Luật khách VIP: trong 30 ngày gần nhất (tính lùi từ "bây giờ", đúng 30 ngày trước vẫn tính)
/// có hơn 10 hoá đơn VÀ tổng tiền hơn 1 tỷ đồng.
///  - Chỉ tính đơn được nhận; đơn bị đánh dấu lỗi không tính.
///  - Số tiền là tổng thanh toán của đơn.
///  - Khách nhận diện theo tên, không phân biệt hoa thường và khoảng trắng hai đầu.
public static class VipRules
{
    public const int MinOrderCountExclusive = 10;
    public const decimal MinTotalExclusive = 1_000_000_000m;
    public const int WindowDays = 30;

    public static IReadOnlyList<VipCustomer> Find(IEnumerable<Order> orders, DateTime now)
    {
        var windowStart = now.AddDays(-WindowDays);

        return orders
            .Where(o => o.Status == OrderStatus.Received && o.CreatedAt >= windowStart && o.CreatedAt <= now)
            .GroupBy(o => o.CustomerName.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(g => new VipCustomer(g.First().CustomerName.Trim(), g.Count(), g.Sum(o => o.Total)))
            .Where(c => c.OrderCount > MinOrderCountExclusive && c.TotalAmount > MinTotalExclusive)
            .OrderByDescending(c => c.TotalAmount)
            .ToList();
    }
}
