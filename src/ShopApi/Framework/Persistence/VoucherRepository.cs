using ShopApi.Features.Vouchers.Application;

namespace ShopApi.Framework.Persistence;

/// Cài cổng IVoucherRepository (voucher) trên phần "Vouchers" của file dữ liệu.
internal sealed class VoucherRepository(JsonFileStore store) : IVoucherRepository
{
    private const string Section = "Vouchers";

    public IReadOnlyList<VoucherData> GetAll() => store.ReadList<VoucherData>(Section);

    public VoucherData? Find(string code) => GetAll().FirstOrDefault(stored => stored.Code == code);

    public void Add(VoucherData voucher)
    {
        var vouchers = GetAll().Append(voucher);
        store.WriteList(Section, vouchers);
    }

    public void Update(VoucherData voucher)
    {
        var vouchers = GetAll().Select(stored => stored.Code == voucher.Code ? voucher : stored);
        store.WriteList(Section, vouchers);
    }
}
