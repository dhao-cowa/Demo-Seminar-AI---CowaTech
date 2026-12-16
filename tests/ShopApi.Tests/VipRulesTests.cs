using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Tests;

/*
 * Luật khách VIP (các quy ước còn cần BA xác nhận):
 *   - Trong 30 ngày gần nhất tính lùi từ "bây giờ" (đúng 30 ngày trước vẫn được tính).
 *   - Phải thoả cả hai: hơn 10 hoá đơn VÀ tổng tiền hơn 1 tỷ đồng.
 *   - Chỉ tính đơn được nhận (đơn bị đánh dấu lỗi không tính), dùng tổng thanh toán của đơn.
 *   - Khách nhận diện theo tên, không phân biệt hoa thường và khoảng trắng hai đầu.
 */
public class VipRulesTests
{
    private static readonly DateTime Now = new(2030, 6, 1, 10, 0, 0, DateTimeKind.Utc);

    private static List<Order> OrdersOf(
        string customer, int count, decimal totalEach, double daysAgo = 1, OrderStatus status = OrderStatus.Received)
        => Enumerable.Range(0, count).Select(_ => new Order
        {
            Id = Guid.NewGuid(),
            CustomerName = customer,
            Total = totalEach,
            CreatedAt = Now.AddDays(-daysAgo),
            Status = status
        }).ToList();

    /* 11 hoá đơn, tổng 1,1 tỷ, trong 30 ngày thì là khách VIP, kèm số đơn và tổng tiền. */
    [Fact]
    public void Find_ElevenOrdersOverOneBillion_ReturnsCustomerWithTotals()
    {
        // Arrange
        var orders = OrdersOf("An", 11, 100_000_000);

        // Act
        var vip = VipRules.Find(orders, Now);

        // Assert
        var customer = Assert.Single(vip);
        Assert.Equal("An", customer.CustomerName);
        Assert.Equal(11, customer.OrderCount);
        Assert.Equal(1_100_000_000, customer.TotalAmount);
    }

    /* Đúng 10 hoá đơn chưa phải VIP (phải hơn 10), dù tổng tiền vượt 1 tỷ. */
    [Fact]
    public void Find_ExactlyTenOrders_ReturnsNobody()
    {
        // Arrange
        var orders = OrdersOf("An", 10, 200_000_000);

        // Act
        var vip = VipRules.Find(orders, Now);

        // Assert
        Assert.Empty(vip);
    }

    /* Ranh giới tổng tiền: 999.999.990 chưa đủ, 1.000.000.001 là đủ (phải hơn 1 tỷ). */
    [Theory]
    [InlineData(90_909_090, false)]  // 11 × = 999.999.990
    [InlineData(90_909_091, true)]   // 11 × = 1.000.000.001
    public void Find_ElevenOrders_RespectsOneBillionBoundary(int totalEach, bool expectedVip)
    {
        // Arrange
        var orders = OrdersOf("An", 11, totalEach);

        // Act
        var vip = VipRules.Find(orders, Now);

        // Assert
        Assert.Equal(expectedVip, vip.Count == 1);
    }

    /* Ranh giới 30 ngày: 29 ngày và đúng 30 ngày trước thì tính, 31 ngày trước thì không. */
    [Theory]
    [InlineData(29, true)]
    [InlineData(30, true)]
    [InlineData(31, false)]
    public void Find_OrdersAtWindowEdge_AreCountedOnlyWithinThirtyDays(double daysAgo, bool expectedVip)
    {
        // Arrange
        var orders = OrdersOf("An", 11, 100_000_000, daysAgo);

        // Act
        var vip = VipRules.Find(orders, Now);

        // Assert
        Assert.Equal(expectedVip, vip.Count == 1);
    }

    /* Đơn bị đánh dấu lỗi không được tính: 10 đơn nhận + 1 đơn lỗi thì chỉ còn 10 đơn. */
    [Fact]
    public void Find_ErrorOrders_AreIgnored()
    {
        // Arrange
        var orders = OrdersOf("An", 10, 100_000_000)
            .Concat(OrdersOf("An", 1, 100_000_000, status: OrderStatus.Error))
            .ToList();

        // Act
        var vip = VipRules.Find(orders, Now);

        // Assert
        Assert.Empty(vip);
    }

    /* Đơn của các khách khác nhau không cộng dồn cho nhau. */
    [Fact]
    public void Find_OrdersOfDifferentCustomers_AreNotCombined()
    {
        // Arrange
        var orders = OrdersOf("An", 6, 100_000_000).Concat(OrdersOf("Bình", 6, 100_000_000)).ToList();

        // Act
        var vip = VipRules.Find(orders, Now);

        // Assert
        Assert.Empty(vip);
    }

    /* Tên khách không phân biệt hoa thường và khoảng trắng hai đầu: "An" và " an " là một khách. */
    [Fact]
    public void Find_SameNameWithDifferentCaseAndSpaces_IsOneCustomer()
    {
        // Arrange
        var orders = OrdersOf("An", 6, 100_000_000).Concat(OrdersOf(" an ", 5, 100_000_000)).ToList();

        // Act
        var vip = VipRules.Find(orders, Now);

        // Assert
        var customer = Assert.Single(vip);
        Assert.Equal(11, customer.OrderCount);
    }

    /* Nhiều khách VIP thì xếp theo tổng tiền giảm dần. */
    [Fact]
    public void Find_SeveralVipCustomers_AreSortedByTotalDescending()
    {
        // Arrange
        var orders = OrdersOf("An", 11, 100_000_000).Concat(OrdersOf("Bình", 11, 200_000_000)).ToList();

        // Act
        var vip = VipRules.Find(orders, Now);

        // Assert
        Assert.Equal(new[] { "Bình", "An" }, vip.Select(c => c.CustomerName));
    }
}
