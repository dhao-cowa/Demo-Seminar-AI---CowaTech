using ShopApi.Data;
using ShopApi.Models;

namespace ShopApi.Services;

public class OrderService
{
    private readonly JsonFileStore _store;
    private readonly ProductCatalog _catalog;

    public OrderService(JsonFileStore store, ProductCatalog catalog)
    {
        _store = store;
        _catalog = catalog;
    }

    public List<Order> List() => _store.Load().Orders.OrderByDescending(o => o.CreatedAt).ToList();

    public Order Create(CreateOrderRequest req)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerName = req.CustomerName,
            VoucherCode = req.VoucherCode,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var line in req.Items)
        {
            var product = _catalog.Find(line.ProductId);
            if (product is null) continue;
            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                Name = product.Name,
                UnitPrice = product.Price,
                Quantity = line.Quantity
            });
        }

        order.Subtotal = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        var data = _store.Load();

        if (!string.IsNullOrEmpty(req.VoucherCode))
        {
            var voucher = data.Vouchers.FirstOrDefault(v => v.Code == req.VoucherCode);
            if (voucher is not null && voucher.Used < voucher.Quantity && order.Subtotal >= voucher.MinOrder)
            {
                if (voucher.Type == VoucherType.Percent)
                {
                    order.Discount = order.Subtotal * voucher.Value / 100;
                    if (voucher.MaxDiscount is { } max && order.Discount > max) order.Discount = max;
                }
                else
                {
                    order.Discount = voucher.Value;
                }
                voucher.Used++;
            }
        }

        order.Total = order.Subtotal - order.Discount;

        data.Orders.Add(order);
        _store.Save(data);
        return order;
    }
}
