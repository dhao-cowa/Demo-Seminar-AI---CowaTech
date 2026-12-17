using ShopApi.Shared;

namespace ShopApi.Features.Checkout.Domain;

/// Giá và tồn của một mặt hàng tại lúc checkout.
public sealed record ProductSnapshot(int ProductId, string Name, decimal Price, int Stock);

public sealed record PricedLine(ProductSnapshot Product, int Quantity);

/// Quyết định đặt đơn: giá, các dòng, lý do lỗi nếu kho không đủ hàng (null = đơn được nhận),
/// và việc cần làm sau khi ghi đơn: trừ tồn những dòng nào, có trừ lượt voucher không.
public sealed record CheckoutDecision(
    PriceBreakdown Price, IReadOnlyList<PricedLine> Lines, string? ErrorReason,
    IReadOnlyList<CartLine> StockToDeduct, bool ShouldRedeemVoucher)
{
    public bool IsReceived => ErrorReason is null;
}

/// Giỏ hàng đã gắn giá và tồn của từng mặt hàng. Luật thuần: không đọc / ghi dữ liệu.
public sealed class PricedCart
{
    public IReadOnlyList<PricedLine> Lines { get; }

    /// Tiền hàng = tổng (đơn giá × số lượng).
    public decimal Subtotal => Lines.Sum(line => line.Product.Price * line.Quantity);

    private PricedCart(IReadOnlyList<PricedLine> lines) => Lines = lines;

    /// Mọi sản phẩm trong giỏ phải có trong danh sách giá và tồn.
    public static PricedCart Create(Cart cart, IEnumerable<ProductSnapshot> products)
    {
        var products_by_id = products.ToDictionary(snapshot => snapshot.ProductId);
        var lines = new List<PricedLine>();
        foreach (var line in cart.Lines)
        {
            if (!products_by_id.TryGetValue(line.ProductId, out var product))
                throw new DomainException("Sản phẩm không tồn tại");

            var priced = new PricedLine(product, line.Quantity);
            lines.Add(priced);
        }

        return new PricedCart(lines);
    }

    public PriceBreakdown CalculatePrice(VoucherDiscount? voucher) => Pricing.Calculate(Subtotal, voucher);

    /// Đủ hàng thì đơn được nhận: trừ tồn mọi dòng và trừ một lượt voucher (nếu có).
    /// Thiếu hàng thì vẫn ghi nhận đơn nhưng đánh dấu lỗi kèm lý do, không trừ tồn, không dùng lượt voucher.
    public CheckoutDecision Decide(VoucherDiscount? voucher)
    {
        var price = CalculatePrice(voucher);
        var shortages = Lines.Where(line => line.Product.Stock < line.Quantity).ToList();
        if (shortages.Count > 0)
        {
            var shortage_texts = shortages.Select(shortage => $"{shortage.Product.Name} (cần {shortage.Quantity}, còn {shortage.Product.Stock})");
            var shortage_list = string.Join("; ", shortage_texts);
            var error_reason = "Kho không đủ hàng: " + shortage_list;
            var nothing_to_deduct = Array.Empty<CartLine>();
            return new CheckoutDecision(price, Lines, error_reason, nothing_to_deduct, ShouldRedeemVoucher: false);
        }

        var stock_to_deduct = Lines.Select(line => new CartLine(line.Product.ProductId, line.Quantity)).ToList();
        var should_redeem_voucher = voucher is not null;
        return new CheckoutDecision(price, Lines, null, stock_to_deduct, should_redeem_voucher);
    }
}
