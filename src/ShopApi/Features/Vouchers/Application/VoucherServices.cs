using ShopApi.Features.Vouchers.Domain;

namespace ShopApi.Features.Vouchers.Application;

public enum DiscountKind
{
    Percent,
    Fixed
}

/// Điều khoản giảm giá của một voucher, để bên dùng tự tính tiền giảm.
public sealed record VoucherTerms(string Code, DiscountKind Kind, decimal Value, decimal? MaxDiscount);

/// Kết quả kiểm tra voucher cho một đơn; Terms có khi voucher tồn tại.
public sealed record VoucherUsability(bool IsUsable, string Message, VoucherTerms? Terms);

/// Service của feature voucher: cửa vào duy nhất cho vòng ngoài và feature khác. Voucher không tính giá.
public interface IVoucherServices
{
    /// Danh sách voucher.
    IReadOnlyList<VoucherView> List();

    /// Tạo voucher; luật tạo (kể cả loại "Percent" / "Fixed") nằm trong Voucher.Create.
    VoucherView Create(string code, string type, decimal value, decimal? min_order, decimal? max_discount,
        int quantity, DateTime? expires_at);

    /// Voucher có dùng được cho đơn có tiền hàng này không; mã không có thì "Mã không tồn tại". (cho checkout)
    VoucherUsability CheckUsable(string? code, decimal subtotal, DateTime now);

    /// Trừ một lượt; Voucher tự kiểm còn lượt. (cho checkout)
    void Redeem(string code);
}

internal sealed class VoucherServices(IVoucherRepository vouchers, TimeProvider clock) : IVoucherServices
{
    public IReadOnlyList<VoucherView> List() => vouchers.GetAll().Select(data => data.ToDomain()).Select(voucher => voucher.ToView()).ToList();

    public VoucherView Create(string code, string type, decimal value, decimal? min_order, decimal? max_discount,
        int quantity, DateTime? expires_at)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var voucher = Voucher.Create(code, type, value, min_order, max_discount, quantity, expires_at, now);
        var data = voucher.ToData();
        vouchers.Add(data);
        return voucher.ToView();
    }

    public VoucherUsability CheckUsable(string? code, decimal subtotal, DateTime now)
    {
        var voucher = string.IsNullOrEmpty(code) ? null : vouchers.Find(code)?.ToDomain();
        if (voucher is null)
            return new VoucherUsability(false, "Mã không tồn tại", null);

        var check = voucher.CheckUsable(subtotal, now);
        var kind = voucher.Type == VoucherType.Percent ? DiscountKind.Percent : DiscountKind.Fixed;
        var terms = new VoucherTerms(voucher.Code, kind, voucher.Value, voucher.MaxDiscount);
        return new VoucherUsability(check.IsUsable, check.Message, terms);
    }

    public void Redeem(string code)
    {
        var voucher = vouchers.Find(code)?.ToDomain() ?? throw new Shared.DomainException("Mã không tồn tại");
        voucher.Redeem();
        var data = voucher.ToData();
        vouchers.Update(data);
    }
}
