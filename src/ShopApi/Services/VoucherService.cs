using ShopApi.Data;
using ShopApi.Models;

namespace ShopApi.Services;

public class VoucherService
{
    private readonly JsonFileStore _store;

    public VoucherService(JsonFileStore store) => _store = store;

    public List<Voucher> List() => _store.Load().Vouchers;

    public Voucher Create(CreateVoucherRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Code))
            throw new ArgumentException("Thiếu mã voucher");
        if (!System.Text.RegularExpressions.Regex.IsMatch(req.Code, "^[A-Z0-9]{4,}$"))
            throw new ArgumentException("Mã voucher tối thiểu 4 ký tự, chỉ gồm chữ in hoa A-Z và số 0-9");
        if (req.Type == VoucherType.Percent && (req.Value < 1 || req.Value > 100))
            throw new ArgumentException("% giảm phải từ 1 đến 100");
        if (req.Type == VoucherType.Fixed && (req.Value < 1_000 || req.Value > 10_000_000))
            throw new ArgumentException("Số tiền giảm phải từ 1.000 đến 10.000.000");
        if (req.MinOrder < 0)
            throw new ArgumentException("Đơn tối thiểu không được âm");
        if (req.MaxDiscount is <= 0 or > 10_000_000)
            throw new ArgumentException("Giảm tối đa phải từ 1 đến 10.000.000");
        if (req.MaxDiscount is { } maxDiscount && req.MinOrder is { } minOrder && maxDiscount > minOrder)
            throw new ArgumentException("Giảm tối đa không được lớn hơn đơn tối thiểu");
        if (req.Quantity < 1 || req.Quantity > 1_000)
            throw new ArgumentException("Số lượt dùng phải từ 1 đến 1.000");
        if (req.ExpiresAt is { } expiresAt && expiresAt <= DateTime.UtcNow)
            throw new ArgumentException("Ngày hết hạn phải sau thời điểm hiện tại (hoặc bỏ trống)");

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
