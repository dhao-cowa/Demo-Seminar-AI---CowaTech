using System.Text.RegularExpressions;
using ShopApi.Models;

namespace ShopApi.Services;

/// Luật kiểm tra dữ liệu khi tạo voucher. Mỗi luật một hàm, đặt tên theo nghiệp vụ.
/// Lỗi trả về là ArgumentException (API đổi thành 400).
public static class VoucherRules
{
    public const decimal MinPercent = 1;
    public const decimal MaxPercent = 100;
    public const decimal MinFixedAmount = 1_000;
    public const decimal MaxFixedAmount = 10_000_000;
    public const decimal MaxDiscountLimit = 10_000_000;
    public const int MaxQuantity = 1_000;

    private static readonly Regex CodePattern = new("^[A-Z0-9]{4,}$", RegexOptions.Compiled);

    public static void Validate(CreateVoucherRequest req, DateTime now)
    {
        CheckCode(req.Code);
        CheckValue(req.Type, req.Value);
        CheckMinOrder(req.MinOrder);
        CheckMaxDiscount(req.MaxDiscount, req.MinOrder);
        CheckQuantity(req.Quantity);
        CheckExpiry(req.ExpiresAt, now);
    }

    private static void CheckCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Thiếu mã voucher");
        if (!CodePattern.IsMatch(code))
            throw new ArgumentException("Mã voucher tối thiểu 4 ký tự, chỉ gồm chữ in hoa A-Z và số 0-9");
    }

    private static void CheckValue(VoucherType type, decimal value)
    {
        if (type == VoucherType.Percent && (value < MinPercent || value > MaxPercent))
            throw new ArgumentException("% giảm phải từ 1 đến 100");
        if (type == VoucherType.Fixed && (value < MinFixedAmount || value > MaxFixedAmount))
            throw new ArgumentException("Số tiền giảm phải từ 1.000 đến 10.000.000");
    }

    private static void CheckMinOrder(decimal? minOrder)
    {
        if (minOrder < 0)
            throw new ArgumentException("Đơn tối thiểu không được âm");
    }

    private static void CheckMaxDiscount(decimal? maxDiscount, decimal? minOrder)
    {
        if (maxDiscount is <= 0 or > MaxDiscountLimit)
            throw new ArgumentException("Giảm tối đa phải từ 1 đến 10.000.000");
        // Chỉ so sánh khi cả hai cùng có giá trị.
        if (maxDiscount is { } max && minOrder is { } min && max > min)
            throw new ArgumentException("Giảm tối đa không được lớn hơn đơn tối thiểu");
    }

    private static void CheckQuantity(int quantity)
    {
        if (quantity < 1 || quantity > MaxQuantity)
            throw new ArgumentException("Số lượt dùng phải từ 1 đến 1.000");
    }

    private static void CheckExpiry(DateTime? expiresAt, DateTime now)
    {
        if (expiresAt is { } at && at <= now)
            throw new ArgumentException("Ngày hết hạn phải sau thời điểm hiện tại (hoặc bỏ trống)");
    }
}
