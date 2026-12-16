using ShopApi.Models;

namespace ShopApi.Services;

public record PriceBreakdown(decimal Subtotal, decimal Tax, decimal Discount, decimal Total);

/// Công thức tính giá hoá đơn: tổng thanh toán = tiền hàng + thuế − giảm giá.
///  - Thuế = 10% tiền hàng (tổng tiền chưa giảm giá), làm tròn đến đồng.
///  - Giảm theo %: tính trên số tiền đã áp thuế (tiền hàng + thuế), làm tròn đến đồng, chặn bởi giảm tối đa.
///  - Giảm theo số tiền: đúng số tiền của voucher.
///  - Giảm giá không vượt quá số tiền đã áp thuế nên tổng thanh toán không âm.
public static class OrderPricing
{
    public const decimal TaxRate = 0.10m;

    public static PriceBreakdown Calculate(decimal subtotal, Voucher? voucher)
    {
        var tax = ToWholeDong(subtotal * TaxRate);
        var taxedAmount = subtotal + tax;

        var discount = voucher is null ? 0m : DiscountOf(voucher, taxedAmount);
        discount = Math.Min(discount, taxedAmount);

        return new PriceBreakdown(subtotal, tax, discount, taxedAmount - discount);
    }

    private static decimal DiscountOf(Voucher voucher, decimal taxedAmount) => voucher.Type switch
    {
        VoucherType.Percent => Math.Min(
            ToWholeDong(taxedAmount * voucher.Value / 100),
            voucher.MaxDiscount ?? decimal.MaxValue),
        VoucherType.Fixed => voucher.Value,
        _ => 0m
    };

    /// Làm tròn đến đồng, 0,5 làm tròn lên.
    private static decimal ToWholeDong(decimal amount) => Math.Round(amount, 0, MidpointRounding.AwayFromZero);
}
