using ShopApi.Data;
using ShopApi.Models;

namespace ShopApi.Services;

public class VoucherService
{
    private readonly JsonFileStore _store;
    private readonly ProductCatalog _catalog;

    public VoucherService(JsonFileStore store, ProductCatalog catalog)
    {
        _store = store;
        _catalog = catalog;
    }

    public List<Voucher> List() => _store.Load().Vouchers;

    public Voucher Create(CreateVoucherRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Code))
            throw new ArgumentException("Thiếu mã voucher");

        var voucher = new Voucher
        {
            Code = req.Code,
            Type = req.Type,
            Value = req.Value,
            MinOrder = req.MinOrder,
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
        var subtotal = req.Items.Sum(l => (_catalog.Find(l.ProductId)?.Price ?? 0) * l.Quantity);

        var voucher = _store.Load().Vouchers.FirstOrDefault(v => v.Code == req.Code);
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
