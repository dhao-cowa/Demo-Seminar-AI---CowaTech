using ShopApi.Data;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Tests;

/// Đồng hồ cố định để test được đúng ranh giới thời gian.
public sealed class FixedTimeProvider(DateTime utcNow) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(utcNow, TimeSpan.Zero);
}

/// Mỗi test class có một file dữ liệu tạm riêng, xoá khi xong.
public abstract class VoucherTestBase : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "shopapi-tests-" + Guid.NewGuid().ToString("N"));

    /// "Bây giờ" của mọi test. Cố tình đặt xa thời điểm thật để không thể khớp ngẫu nhiên.
    protected static readonly DateTime Now = new(2030, 6, 1, 10, 0, 0, DateTimeKind.Utc);

    protected VoucherService Vouchers { get; }

    protected VoucherTestBase()
    {
        Directory.CreateDirectory(_dir);
        Vouchers = new VoucherService(new JsonFileStore(Path.Combine(_dir, "shop.json")), new FixedTimeProvider(Now));
    }

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    /// Voucher hợp lệ mặc định; mỗi test chỉ đổi đúng trường nó quan tâm.
    protected static CreateVoucherRequest Req(
        string code = "GIAM10",
        VoucherType type = VoucherType.Percent,
        decimal value = 10,
        decimal? min = 100_000,
        decimal? max = null,
        int qty = 10,
        DateTime? exp = null) => new(code, type, value, min, max, qty, exp);

    protected void AssertRejected(CreateVoucherRequest req)
    {
        Assert.Throws<ArgumentException>(() => Vouchers.Create(req));
        Assert.Empty(Vouchers.List()); // bị từ chối thì không được lưu
    }

    protected void AssertAccepted(CreateVoucherRequest req)
    {
        var created = Vouchers.Create(req);
        Assert.Equal(req.Code, created.Code);
        Assert.Single(Vouchers.List());
    }
}
