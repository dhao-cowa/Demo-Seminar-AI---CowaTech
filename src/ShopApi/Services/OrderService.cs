using ShopApi.Data;
using ShopApi.Models;
using ShopApi.Validation;

namespace ShopApi.Services;

public class OrderService
{
    private readonly JsonFileStore _store;
    private readonly TimeProvider _clock;

    public OrderService(JsonFileStore store, TimeProvider clock)
    {
        _store = store;
        _clock = clock;
    }

    public List<Order> List() => _store.Load().Orders.OrderByDescending(o => o.CreatedAt).ToList();

    /// Đặt đơn. Dữ liệu sai (giỏ hàng quá giới hạn, voucher không dùng được, sản phẩm không có) thì ném ArgumentException
    /// và không tạo đơn. Nếu kho không đủ hàng thì vẫn ghi nhận đơn nhưng đánh dấu lỗi để chăm sóc khách hàng liên hệ
    /// (không trừ tồn kho, không dùng lượt voucher).
    public Order Create(CreateOrderRequest req)
    {
        DtoValidator.ValidateOrThrow(req, _clock);

        var data = _store.Load();
        var now = _clock.GetUtcNow().UtcDateTime;

        var lines = req.Items
            .Select(line => (
                Product: data.Products.FirstOrDefault(p => p.Id == line.ProductId)
                         ?? throw new ArgumentException("Sản phẩm không tồn tại"),
                line.Quantity))
            .ToList();

        var subtotal = lines.Sum(l => l.Product.Price * l.Quantity);

        Voucher? voucher = null;
        if (!string.IsNullOrWhiteSpace(req.VoucherCode))
        {
            voucher = data.Vouchers.FirstOrDefault(v => v.Code == req.VoucherCode);
            var check = VoucherEvaluator.Check(voucher, subtotal, now);
            if (!check.IsValid)
                throw new ArgumentException(check.Message);
        }

        var price = OrderPricing.Calculate(subtotal, voucher);

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerName = req.CustomerName.Trim(),
            VoucherCode = voucher?.Code,
            Subtotal = price.Subtotal,
            Tax = price.Tax,
            Discount = price.Discount,
            Total = price.Total,
            CreatedAt = now,
            Items = lines.Select(l => new OrderItem
            {
                ProductId = l.Product.Id,
                Name = l.Product.Name,
                UnitPrice = l.Product.Price,
                Quantity = l.Quantity
            }).ToList()
        };

        var shortages = lines.Where(l => l.Product.Stock < l.Quantity).ToList();
        if (shortages.Count > 0)
        {
            order.Status = OrderStatus.Error;
            order.ErrorReason = "Kho không đủ hàng: " + string.Join("; ",
                shortages.Select(s => $"{s.Product.Name} (cần {s.Quantity}, còn {s.Product.Stock})"));
        }
        else
        {
            foreach (var (product, quantity) in lines)
                product.Stock -= quantity;
            if (voucher is not null)
                voucher.Used++;
        }

        data.Orders.Add(order);
        _store.Save(data);
        return order;
    }
}
