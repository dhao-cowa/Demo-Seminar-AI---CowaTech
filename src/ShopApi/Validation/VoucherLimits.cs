namespace ShopApi.Validation;

/// Các giới hạn của voucher, dùng chung cho mọi attribute để không lặp số ở nhiều nơi.
public static class VoucherLimits
{
    public const int MinPercent = 1;
    public const int MaxPercent = 100;
    public const int MinFixedAmount = 1_000;
    public const int MaxFixedAmount = 10_000_000;
    public const int MaxDiscount = 10_000_000;
    public const int MaxQuantity = 1_000;
}
