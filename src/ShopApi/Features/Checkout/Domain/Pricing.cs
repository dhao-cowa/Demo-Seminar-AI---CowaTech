namespace ShopApi.Features.Checkout.Domain;

public enum DiscountType
{
    Percent,
    Fixed
}

/// Điều khoản giảm giá của voucher dùng để tính tiền.
public sealed record VoucherDiscount(DiscountType Type, decimal Value, decimal? MaxDiscount);

public sealed record PriceBreakdown(decimal Subtotal, decimal Tax, decimal Discount, decimal Total);

/// Công thức tính giá hoá đơn: tổng thanh toán = tiền hàng + thuế − giảm giá.
///  - Thuế = 10% tiền hàng (tổng tiền chưa giảm giá), làm tròn đến đồng.
///  - Giảm theo %: tính trên số tiền đã áp thuế (tiền hàng + thuế), làm tròn đến đồng, chặn bởi giảm tối đa.
///  - Giảm theo số tiền: đúng số tiền của voucher.
///  - Giảm giá không vượt quá số tiền đã áp thuế nên tổng thanh toán không âm.
public static class Pricing
{
    public const decimal TaxRate = 0.10m;

    public static PriceBreakdown Calculate(decimal subtotal, VoucherDiscount? voucher)
    {
        var raw_tax = subtotal * TaxRate;
        var tax = ToWholeDong(raw_tax);
        var taxed_amount = subtotal + tax;

        var wanted_discount = voucher is null ? 0m : CalculateDiscount(voucher, taxed_amount);
        var discount = Math.Min(wanted_discount, taxed_amount);
        var total = taxed_amount - discount;

        return new PriceBreakdown(subtotal, tax, discount, total);
    }

    private static decimal CalculateDiscount(VoucherDiscount voucher, decimal taxed_amount)
    {
        if (voucher.Type == DiscountType.Fixed)
            return voucher.Value;

        var raw_percent_discount = taxed_amount * voucher.Value / 100;
        var percent_discount = ToWholeDong(raw_percent_discount);
        var cap = voucher.MaxDiscount ?? decimal.MaxValue;
        return Math.Min(percent_discount, cap);
    }

    /// Làm tròn đến đồng, 0,5 làm tròn lên.
    private static decimal ToWholeDong(decimal amount) => Math.Round(amount, 0, MidpointRounding.AwayFromZero);
}
