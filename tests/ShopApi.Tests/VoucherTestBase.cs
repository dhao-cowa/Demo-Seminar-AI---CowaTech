using ShopApi.Features.Vouchers.Application;
using ShopApi.Features.Vouchers.Domain;

namespace ShopApi.Tests;

/// Đồng hồ cố định để test được đúng ranh giới thời gian.
public sealed class FixedTimeProvider(DateTime utcNow) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(utcNow, TimeSpan.Zero);
}

/// Cổng repository của voucher giữ dữ liệu trong bộ nhớ: test của feature không cần vòng ngoài (file, framework).
public sealed class InMemoryVoucherRepository(params VoucherData[] initial) : IVoucherRepository
{
    private readonly List<VoucherData> _vouchers = initial.ToList();

    public IReadOnlyList<VoucherData> GetAll() => _vouchers.ToList();
    public VoucherData? Find(string code) => _vouchers.FirstOrDefault(v => v.Code == code);
    public void Add(VoucherData voucher) => _vouchers.Add(voucher);
    public void Update(VoucherData voucher) => _vouchers[_vouchers.FindIndex(v => v.Code == voucher.Code)] = voucher;
}

/// Mỗi test có một repository trong bộ nhớ riêng.
public abstract class VoucherTestBase
{
    /// "Bây giờ" của mọi test. Cố tình đặt xa thời điểm thật để không thể khớp ngẫu nhiên.
    protected static readonly DateTime Now = new(2030, 6, 1, 10, 0, 0, DateTimeKind.Utc);

    /// Tạo và liệt kê voucher qua IVoucherServices, dùng một repository trong bộ nhớ.
    protected VoucherCalls Vouchers { get; }

    protected VoucherTestBase()
    {
        Vouchers = new VoucherCalls(new VoucherServices(new InMemoryVoucherRepository(), new FixedTimeProvider(Now)));
    }

    /// Dữ liệu đầu vào khi tạo voucher.
    protected sealed record VoucherInput(
        string Code, VoucherType Type, decimal Value, decimal? MinOrder, decimal? MaxDiscount, int Quantity, DateTime? ExpiresAt);

    protected sealed class VoucherCalls(IVoucherServices services)
    {
        public VoucherView Create(VoucherInput input) => services.Create(
            input.Code, input.Type.ToString(), input.Value, input.MinOrder, input.MaxDiscount, input.Quantity, input.ExpiresAt);

        public IReadOnlyList<VoucherView> List() => services.List();
    }

    /// Voucher hợp lệ mặc định; mỗi test chỉ đổi đúng trường nó quan tâm.
    protected static VoucherInput Req(
        string code = "GIAM10",
        VoucherType type = VoucherType.Percent,
        decimal value = 10,
        decimal? min = 100_000,
        decimal? max = null,
        int qty = 10,
        DateTime? exp = null) => new(code, type, value, min, max, qty, exp);
}
