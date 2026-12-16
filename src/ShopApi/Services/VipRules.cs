using ShopApi.Models;

namespace ShopApi.Services;

public record VipCustomer(string CustomerName, int OrderCount, decimal TotalAmount);

/// Luật khách VIP: trong 30 ngày gần nhất có hơn 10 hoá đơn VÀ tổng tiền hơn 1 tỷ đồng.
public static class VipRules
{
    public const int MinOrderCountExclusive = 10;
    public const decimal MinTotalExclusive = 1_000_000_000m;
    public const int WindowDays = 30;

    public static IReadOnlyList<VipCustomer> Find(IEnumerable<Order> orders, DateTime now)
        => throw new NotImplementedException(); // STUB (bước RED)
}
