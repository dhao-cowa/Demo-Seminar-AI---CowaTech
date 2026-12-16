namespace ShopApi.Behavior.Support;

/// Đồng hồ giả, cho phép "trôi" thời gian trong tình huống (ví dụ voucher hết hạn, đơn cũ quá 30 ngày).
public sealed class AdjustableTimeProvider(DateTimeOffset start) : TimeProvider
{
    private DateTimeOffset _now = start;

    public override DateTimeOffset GetUtcNow() => _now;

    public void Advance(TimeSpan duration) => _now += duration;
}
