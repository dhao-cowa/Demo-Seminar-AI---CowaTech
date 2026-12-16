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
    // Dùng chung VoucherEvaluator và OrderPricing với việc đặt đơn nên kết quả luôn khớp đơn thật.
    public ApplyVoucherResult Apply(ApplyVoucherRequest req)
    {
        DtoValidator.ValidateOrThrow(req, _clock);

        var data = _store.Load();
        var subtotal = req.Items.Sum(line =>
            (data.Products.FirstOrDefault(p => p.Id == line.ProductId)?.Price
                ?? throw new ArgumentException("Sản phẩm không tồn tại")) * line.Quantity);

        var voucher = data.Vouchers.FirstOrDefault(v => v.Code == req.Code);
        var check = VoucherEvaluator.Check(voucher, subtotal, _clock.GetUtcNow().UtcDateTime);

        var price = OrderPricing.Calculate(subtotal, check.IsValid ? voucher : null);
        return new ApplyVoucherResult(check.IsValid, check.Message, price.Subtotal, price.Tax, price.Discount, price.Total);
    }
}