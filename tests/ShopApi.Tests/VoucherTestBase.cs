using ShopApi.Data;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Tests;

/// Mỗi test class có một file dữ liệu tạm riêng, xoá khi xong.
public abstract class VoucherTestBase : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "shopapi-tests-" + Guid.NewGuid().ToString("N"));

    protected VoucherService Vouchers { get; }

    protected VoucherTestBase()
    {
        Directory.CreateDirectory(_dir);
        Vouchers = new VoucherService(new JsonFileStore(Path.Combine(_dir, "shop.json")));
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
