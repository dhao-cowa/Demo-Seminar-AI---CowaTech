using ShopApi.Models;

namespace ShopApi.Services;

public record PriceBreakdown(decimal Subtotal, decimal Tax, decimal Discount, decimal Total);

/// Công thức tính giá hoá đơn: tổng thanh toán = tiền hàng + thuế − giảm giá.
public static class OrderPricing
{
    public const decimal TaxRate = 0.10m;

    public static PriceBreakdown Calculate(decimal subtotal, Voucher? voucher)
        => throw new NotImplementedException(); // STUB (bước RED)
}
