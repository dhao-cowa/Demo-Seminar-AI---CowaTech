using ShopApi.Models;

namespace ShopApi.Services;

public record VoucherCheck(bool IsValid, string Message);

/// Kiểm tra một voucher có dùng được cho đơn hàng hay không. Dùng chung cho xem trước và đặt đơn.
public static class VoucherEvaluator
{
    public static VoucherCheck Check(Voucher? voucher, decimal subtotal, DateTime now)
        => throw new NotImplementedException(); // STUB (bước RED)
}
