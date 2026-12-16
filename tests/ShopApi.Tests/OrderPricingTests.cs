using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Tests;

/*
 * Công thức giá hoá đơn: tổng thanh toán = tiền hàng + thuế − giảm giá.
 *   - Thuế = 10% của tiền hàng (tổng tiền chưa giảm giá), làm tròn đến đồng, 0,5 làm tròn lên.
 *   - Giảm giá theo % tính trên số tiền đã áp thuế (tiền hàng + thuế), làm tròn đến đồng, rồi chặn bởi giảm tối đa.
 *   - Giảm giá số tiền là đúng số tiền của voucher.
 *   - Giảm giá không vượt quá số tiền đã áp thuế, nên tổng thanh toán không âm.
 */
public class OrderPricingTests
{
    private static Voucher PercentVoucher(decimal percent, decimal? maxDiscount = null) => new()
    {
        Code = "TEST", Type = VoucherType.Percent, Value = percent, MaxDiscount = maxDiscount, Quantity = 10
    };

    private static Voucher FixedVoucher(decimal amount) => new()
    {
        Code = "TEST", Type = VoucherType.Fixed, Value = amount, Quantity = 10
    };

    /* Không dùng voucher: chỉ cộng thuế 10%, thuế lẻ làm tròn đến đồng (0,5 làm tròn lên). */
    [Theory]
    [InlineData(1_000_000, 100_000)]
    [InlineData(20_000, 2_000)]
    [InlineData(12_345, 1_235)] // 1.234,5 làm tròn lên
    [InlineData(14, 1)]         // 1,4 làm tròn xuống
    [InlineData(15, 2)]         // 1,5 làm tròn lên
    [InlineData(0, 0)]
    public void Calculate_WithoutVoucher_AddsTaxRoundedToWholeDong(int subtotal, int expectedTax)
    {
        // Arrange: không có voucher

        // Act
        var price = OrderPricing.Calculate(subtotal, null);

        // Assert
        Assert.Equal(subtotal, price.Subtotal);
        Assert.Equal(expectedTax, price.Tax);
        Assert.Equal(0, price.Discount);
        Assert.Equal(subtotal + expectedTax, price.Total);
    }

    /* Giảm theo %: tính trên tiền hàng + thuế, chặn bởi giảm tối đa nếu có. */
    [Theory]
    [InlineData(1_000_000, 10, null, 110_000, 990_000)]      // 10% của 1.100.000
    [InlineData(1_000_000, 10, 50_000, 50_000, 1_050_000)]   // bị chặn bởi giảm tối đa
    [InlineData(1_000_000, 10, 500_000, 110_000, 990_000)]   // giảm tối đa lớn hơn mức giảm thật
    [InlineData(1_000_000, 100, null, 1_100_000, 0)]         // giảm 100% thì tổng bằng 0
    [InlineData(10_005, 10, null, 1_101, 9_905)]             // thuế 1.001; 10% của 11.006 = 1.100,6 làm tròn lên
    [InlineData(20_000, 50, 5_000, 5_000, 17_000)]
    public void Calculate_PercentVoucher_DiscountsTaxedAmountUpToMaxDiscount(
        int subtotal, int percent, int? maxDiscount, int expectedDiscount, int expectedTotal)
    {
        // Arrange
        var voucher = PercentVoucher(percent, maxDiscount);

        // Act
        var price = OrderPricing.Calculate(subtotal, voucher);

        // Assert
        Assert.Equal(expectedDiscount, price.Discount);
        Assert.Equal(expectedTotal, price.Total);
    }

    /* Giảm số tiền: trừ đúng số tiền của voucher, nhưng không vượt quá số tiền đã áp thuế. */
    [Theory]
    [InlineData(1_000_000, 50_000, 50_000, 1_050_000)]
    [InlineData(20_000, 50_000, 22_000, 0)]       // voucher lớn hơn đơn: chỉ giảm bằng 22.000 (20.000 + thuế 2.000)
    [InlineData(20_000, 22_000, 22_000, 0)]       // đúng bằng số tiền đã áp thuế
    [InlineData(20_000, 21_999, 21_999, 1)]
    public void Calculate_FixedVoucher_DiscountsUpToTaxedAmount(
        int subtotal, int amount, int expectedDiscount, int expectedTotal)
    {
        // Arrange
        var voucher = FixedVoucher(amount);

        // Act
        var price = OrderPricing.Calculate(subtotal, voucher);

        // Assert
        Assert.Equal(expectedDiscount, price.Discount);
        Assert.Equal(expectedTotal, price.Total);
    }

    /* Công thức luôn thoả: tổng = tiền hàng + thuế − giảm giá, với bất kỳ voucher nào. */
    [Theory]
    [InlineData(1_000_000, 10)]
    [InlineData(12_345, 33)]
    [InlineData(999_999, 7)]
    public void Calculate_Always_TotalEqualsSubtotalPlusTaxMinusDiscount(int subtotal, int percent)
    {
        // Arrange
        var voucher = PercentVoucher(percent);

        // Act
        var price = OrderPricing.Calculate(subtotal, voucher);

        // Assert
        Assert.Equal(price.Subtotal + price.Tax - price.Discount, price.Total);
        Assert.True(price.Total >= 0);
    }
}
