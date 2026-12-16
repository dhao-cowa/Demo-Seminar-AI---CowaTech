using ShopApi.Models;

namespace ShopApi.Services;

public record VoucherCheck(bool IsValid, string Message);

/// Kiểm tra một voucher có dùng được cho đơn hàng hay không. Dùng chung cho xem trước và đặt đơn.
/// Dùng được khi cùng lúc thoả: mã tồn tại, chưa hết hạn, còn lượt dùng, tiền hàng (chưa thuế) đạt đơn tối thiểu.
public static class VoucherEvaluator
{
    public static VoucherCheck Check(Voucher? voucher, decimal subtotal, DateTime now)
    {
        if (voucher is null)
            return new VoucherCheck(false, "Mã không tồn tại");
        if (voucher.ExpiresAt is { } expiresAt && expiresAt <= now)
            return new VoucherCheck(false, "Mã đã hết hạn");
        if (voucher.Used >= voucher.Quantity)
            return new VoucherCheck(false, "Mã đã hết lượt dùng");
        if (subtotal < voucher.MinOrder)
            return new VoucherCheck(false, $"Đơn tối thiểu {voucher.MinOrder:N0}đ");

        return new VoucherCheck(true, "Áp dụng thành công");
    }
}
