using ShopApi.Features.Orders.Domain;
using ShopApi.Shared;

namespace ShopApi.Tests;

/* Aggregate Order: tên khách bắt buộc (dùng để nhận diện khách VIP). */
public class OrderTests
{
    /* Tên khách trống thì không tạo được đơn. */
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_BlankCustomerName_IsRejected(string name)
    {
        // Arrange
        var items = new[] { new OrderItem(1, "Máy ảnh", 1_000_000, 1) };

        // Act
        var error = Record.Exception(() =>
            Order.Create(name, items, null, 1_000_000, 100_000, 0, 1_100_000, DateTime.UtcNow));

        // Assert
        Assert.IsType<DomainException>(error);
    }
}
