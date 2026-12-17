using System.Text.RegularExpressions;
using ShopApi.Shared;

namespace ShopApi.Features.Vouchers.Domain;

public enum VoucherType
{
    Percent, // Value = % giảm
    Fixed    // Value = số tiền giảm
}

/// Các giới hạn khi tạo voucher.
public static class VoucherLimits
{
    public const int MinPercent = 1;
    public const int MaxPercent = 100;
    public const int MinFixedAmount = 1_000;
    public const int MaxFixedAmount = 10_000_000;
    public const int MaxDiscount = 10_000_000;
    public const int MinQuantity = 1;
    public const int MaxQuantity = 1_000;
}

/// Kết quả kiểm tra voucher có dùng được cho một đơn không.
public sealed record VoucherUsabilityCheck(bool IsUsable, string Message);

/// Aggregate voucher: giữ luật tạo (các giới hạn) và luật dùng (hạn, lượt, đơn tối thiểu).
public sealed partial class Voucher
{
    public string Code { get; }
    public VoucherType Type { get; }
    public decimal Value { get; }
    public decimal MinOrder { get; }
    public decimal? MaxDiscount { get; }
    public int Quantity { get; }
    public int Used { get; private set; }
    public DateTime? ExpiresAt { get; }

    private Voucher(string code, VoucherType type, decimal value, decimal min_order, decimal? max_discount,
        int quantity, int used, DateTime? expires_at)
    {
        Code = code;
        Type = type;
        Value = value;
        MinOrder = min_order;
        MaxDiscount = max_discount;
        Quantity = quantity;
        Used = used;
        ExpiresAt = expires_at;
    }

    /// Tạo voucher mới. Loại là "Percent" hoặc "Fixed".
    /// Đơn tối thiểu, giảm tối đa, hết hạn không bắt buộc (null = không giới hạn; đơn tối thiểu lưu là 0).
    public static Voucher Create(string code, string type_name, decimal value, decimal? min_order, decimal? max_discount,
        int quantity, DateTime? expires_at, DateTime now)
    {
        if (string.IsNullOrEmpty(code) || !GetCodePattern().IsMatch(code))
            throw new DomainException("Mã voucher tối thiểu 4 ký tự, chỉ gồm chữ in hoa A-Z và số 0-9");

        if (!Enum.TryParse<VoucherType>(type_name, ignoreCase: false, out var type) || !Enum.IsDefined(type))
            throw new DomainException("Loại voucher phải là Percent hoặc Fixed");

        if (type == VoucherType.Percent && (value < VoucherLimits.MinPercent || value > VoucherLimits.MaxPercent))
            throw new DomainException("% giảm phải từ 1 đến 100");
        if (type == VoucherType.Fixed && (value < VoucherLimits.MinFixedAmount || value > VoucherLimits.MaxFixedAmount))
            throw new DomainException("Số tiền giảm phải từ 1.000 đến 10.000.000");

        if (min_order < 0)
            throw new DomainException("Đơn tối thiểu không được âm");

        if (max_discount is { } max && (max <= 0 || max > VoucherLimits.MaxDiscount))
            throw new DomainException("Giảm tối đa phải lớn hơn 0 và không quá 10.000.000");
        // Đơn tối thiểu bằng 0 vẫn tính là có giá trị khi so sánh; chỉ bỏ trống (null) mới bỏ qua.
        if (max_discount is { } capped && min_order is { } min && capped > min)
            throw new DomainException("Giảm tối đa không được lớn hơn đơn tối thiểu");

        if (quantity < VoucherLimits.MinQuantity || quantity > VoucherLimits.MaxQuantity)
            throw new DomainException("Số lượt dùng phải từ 1 đến 1.000");

        if (expires_at is { } at && at <= now)
            throw new DomainException("Ngày hết hạn phải sau thời điểm hiện tại (hoặc bỏ trống)");

        var stored_min_order = min_order ?? 0;
        return new Voucher(code, type, value, stored_min_order, max_discount, quantity, used: 0, expires_at);
    }

    /// Dựng lại từ dữ liệu đã lưu (không kiểm tra lại luật tạo).
    public static Voucher Restore(string code, VoucherType type, decimal value, decimal min_order, decimal? max_discount,
        int quantity, int used, DateTime? expires_at)
        => new(code, type, value, min_order, max_discount, quantity, used, expires_at);

    /// Voucher dùng được khi cùng lúc: chưa hết hạn (đúng bằng hiện tại là hết hạn), còn lượt,
    /// tiền hàng chưa thuế đạt đơn tối thiểu.
    public VoucherUsabilityCheck CheckUsable(decimal subtotal, DateTime now)
    {
        if (ExpiresAt is { } at && at <= now)
            return new VoucherUsabilityCheck(false, "Mã đã hết hạn");
        if (Used >= Quantity)
            return new VoucherUsabilityCheck(false, "Mã đã hết lượt dùng");
        if (subtotal < MinOrder)
        {
            var message = $"Đơn tối thiểu {MinOrder:N0}đ";
            return new VoucherUsabilityCheck(false, message);
        }

        return new VoucherUsabilityCheck(true, "Áp dụng thành công");
    }

    /// Trừ một lượt khi một đơn dùng voucher được nhận.
    public void Redeem()
    {
        if (Used >= Quantity)
            throw new DomainException("Mã đã hết lượt dùng");

        Used++;
    }

    [GeneratedRegex("^[A-Z0-9]{4,}$")]
    private static partial Regex GetCodePattern();
}
