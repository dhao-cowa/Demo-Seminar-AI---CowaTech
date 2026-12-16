using ShopApi.Data;
using ShopApi.Models;
using ShopApi.Validation;

namespace ShopApi.Services;

public class VoucherService
{
    private readonly JsonFileStore _store;
    private readonly TimeProvider _clock;

    public VoucherService(JsonFileStore store, TimeProvider clock)
    {
        _store = store;
        _clock = clock;
    }

    public List<Voucher> List() => _store.Load().Vouchers;

    public Voucher Create(CreateVoucherRequest req)
    {
        DtoValidator.ValidateOrThrow(req, _clock);

        var voucher = new Voucher
        {
            Code = req.Code,
            Type = req.Type,
            Value = req.Value,
            MinOrder = req.MinOrder ?? 0,
            MaxDiscount = req.MaxDiscount,
            Quantity = req.Quantity,
            ExpiresAt = req.ExpiresAt
        };

        var data = _store.Load();
        data.Vouchers.Add(voucher);
        _store.Save(data);
        return voucher;
    }

    // Áp dụng thử voucher lên giỏ hàng (chưa tạo đơn, chưa trừ lượt dùng).
    public ApplyVoucherResult Apply(ApplyVoucherRequest req)
    {
        var data = _store.Load();
        var subtotal = req.Items.Sum(l => (data.Products.FirstOrDefault(p => p.Id == l.ProductId)?.Price ?? 0) * l.Quantity);

        var voucher = data.Vouchers.FirstOrDefault(v => v.Code == req.Code);
        if (voucher is null)
            return new(false, "Mã không tồn tại", subtotal, 0, subtotal);
        if (voucher.ExpiresAt < DateTime.UtcNow)
            return new(false, "Mã đã hết hạn", subtotal, 0, subtotal);
        if (voucher.Used >= voucher.Quantity)
            return new(false, "Mã đã hết lượt dùng", subtotal, 0, subtotal);
        if (subtotal < voucher.MinOrder)
            return new(false, $"Đơn tối thiểu {voucher.MinOrder:N0}đ", subtotal, 0, subtotal);

        decimal discount;
        if (voucher.Type == VoucherType.Percent)
        {
            discount = subtotal * voucher.Value / 100;
            if (voucher.MaxDiscount is { } max && discount > max) discount = max;
        }
        else
        {
            discount = voucher.Value;
        }

        return new(true, "Áp dụng thành công", subtotal, discount, subtotal - discount);
    }
}
