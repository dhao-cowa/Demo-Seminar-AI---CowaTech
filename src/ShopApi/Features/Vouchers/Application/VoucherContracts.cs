using ShopApi.Features.Vouchers.Domain;

namespace ShopApi.Features.Vouchers.Application;

/// Voucher trả ra ngoài feature. Type là "Percent" hoặc "Fixed".
public sealed record VoucherView(
    string Code, string Type, decimal Value, decimal MinOrder, decimal? MaxDiscount,
    int Quantity, int Used, DateTime? ExpiresAt);

/// Dữ liệu lưu trữ của một voucher (snapshot), dùng ở cổng repository. Type là "Percent" hoặc "Fixed".
public sealed record VoucherData(
    string Code, string Type, decimal Value, decimal MinOrder, decimal? MaxDiscount,
    int Quantity, int Used, DateTime? ExpiresAt);

/// Cổng đọc / ghi dữ liệu voucher. Vòng ngoài cài đặt; feature tự đổi dữ liệu ↔ aggregate.
public interface IVoucherRepository
{
    IReadOnlyList<VoucherData> GetAll();
    VoucherData? Find(string code);
    void Add(VoucherData voucher);
    void Update(VoucherData voucher);
}

/// Đổi dữ liệu lưu trữ ↔ aggregate Voucher (chỉ trong feature).
internal static class VoucherMapping
{
    public static VoucherView ToView(this Voucher voucher)
    {
        var type = voucher.Type.ToString();
        return new VoucherView(voucher.Code, type, voucher.Value, voucher.MinOrder, voucher.MaxDiscount, voucher.Quantity, voucher.Used, voucher.ExpiresAt);
    }

    public static Voucher ToDomain(this VoucherData data)
    {
        var type = Enum.Parse<VoucherType>(data.Type);
        return Voucher.Restore(data.Code, type, data.Value, data.MinOrder, data.MaxDiscount, data.Quantity, data.Used, data.ExpiresAt);
    }

    public static VoucherData ToData(this Voucher voucher)
    {
        var type = voucher.Type.ToString();
        return new VoucherData(voucher.Code, type, voucher.Value, voucher.MinOrder, voucher.MaxDiscount, voucher.Quantity, voucher.Used, voucher.ExpiresAt);
    }
}
