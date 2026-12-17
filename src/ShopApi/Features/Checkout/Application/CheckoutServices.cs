using ShopApi.Features.Checkout.Domain;
using ShopApi.Features.Orders.Application;
using ShopApi.Features.Products.Application;
using ShopApi.Features.Vouchers.Application;
using ShopApi.Shared;

namespace ShopApi.Features.Checkout.Application;

/// Kết quả xem trước giá với voucher (không trừ lượt).
public sealed record PricePreview(bool IsValid, string Message, decimal Subtotal, decimal Tax, decimal Discount, decimal Total);

/// Service của feature checkout (feature phối hợp): cửa vào duy nhất cho vòng ngoài.
public interface ICheckoutServices
{
    /// Đặt đơn: đọc giá / tồn và voucher qua service của feature khác, quyết định bằng domain thuần,
    /// ghi đơn, rồi mới trừ tồn và lượt voucher khi đơn được nhận.
    OrderView PlaceOrder(string customer_name, IEnumerable<(int ProductId, int Quantity)> lines, string? voucher_code);

    /// Xem trước giá với voucher trên giỏ hàng. Voucher không dùng được thì vẫn trả giá chưa giảm.
    PricePreview PreviewPrice(string? voucher_code, IEnumerable<(int ProductId, int Quantity)> lines);
}

internal sealed class CheckoutServices(
    IProductServices products, IVoucherServices vouchers, IOrderServices orders, TimeProvider clock) : ICheckoutServices
{
    public OrderView PlaceOrder(string customer_name, IEnumerable<(int ProductId, int Quantity)> lines, string? voucher_code)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var priced = PriceCart(lines);

        VoucherTerms? terms = null;
        if (!string.IsNullOrWhiteSpace(voucher_code))
        {
            var usability = vouchers.CheckUsable(voucher_code, priced.Subtotal, now);
            if (!usability.IsUsable)
                throw new DomainException(usability.Message);
            terms = usability.Terms;
        }

        var discount = ToVoucherDiscount(terms);
        var decision = priced.Decide(discount);

        var order_lines = decision.Lines
            .Select(line => new OrderLineRecord(line.Product.ProductId, line.Product.Name, line.Product.Price, line.Quantity))
            .ToList();
        var price = decision.Price;
        var record = new OrderRecord(
            customer_name, order_lines, terms?.Code,
            price.Subtotal, price.Tax, price.Discount, price.Total,
            now, decision.ErrorReason);
        var order = orders.Record(record);

        if (decision.StockToDeduct.Count > 0)
        {
            var deductions = decision.StockToDeduct.Select(line => new StockDeduction(line.ProductId, line.Quantity));
            products.DeductStock(deductions);
        }
        if (decision.ShouldRedeemVoucher && terms is not null)
            vouchers.Redeem(terms.Code);

        return order;
    }

    public PricePreview PreviewPrice(string? voucher_code, IEnumerable<(int ProductId, int Quantity)> lines)
    {
        var priced = PriceCart(lines);

        var now = clock.GetUtcNow().UtcDateTime;
        var usability = vouchers.CheckUsable(voucher_code, priced.Subtotal, now);
        var discount = usability.IsUsable ? ToVoucherDiscount(usability.Terms) : null;
        var price = priced.CalculatePrice(discount);

        return new PricePreview(usability.IsUsable, usability.Message, price.Subtotal, price.Tax, price.Discount, price.Total);
    }

    /// Giỏ hàng hợp lệ gắn giá và tồn đọc từ product.
    private PricedCart PriceCart(IEnumerable<(int ProductId, int Quantity)> lines)
    {
        var cart_lines = lines.Select(line => new CartLine(line.ProductId, line.Quantity));
        var cart = Cart.Create(cart_lines);

        var product_ids = cart.Lines.Select(line => line.ProductId);
        var snapshots = products.GetStock(product_ids)
            .Select(product => new ProductSnapshot(product.ProductId, product.Name, product.Price, product.Stock));
        return PricedCart.Create(cart, snapshots);
    }

    /// Đổi điều khoản giảm giá của voucher sang value object của checkout.
    private static VoucherDiscount? ToVoucherDiscount(VoucherTerms? terms)
    {
        if (terms is null)
            return null;

        var type = terms.Kind == DiscountKind.Percent ? DiscountType.Percent : DiscountType.Fixed;
        return new VoucherDiscount(type, terms.Value, terms.MaxDiscount);
    }
}
