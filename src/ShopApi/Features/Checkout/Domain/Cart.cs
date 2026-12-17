using ShopApi.Shared;

namespace ShopApi.Features.Checkout.Domain;

public sealed record CartLine(int ProductId, int Quantity);

/// Giỏ hàng hợp lệ: có ít nhất một sản phẩm, tối đa 4 sản phẩm khác nhau (hoá đơn chỉ in được 4 dòng),
/// mỗi sản phẩm từ 1 đến 4 cái (chống đầu cơ), một sản phẩm không tách thành nhiều dòng.
public sealed class Cart
{
    public const int MaxProducts = 4;
    public const int MaxQuantityPerProduct = 4;

    public IReadOnlyList<CartLine> Lines { get; }

    private Cart(IReadOnlyList<CartLine> lines) => Lines = lines;

    public static Cart Create(IEnumerable<CartLine>? lines)
    {
        var list = lines?.ToList() ?? new List<CartLine>();

        var error =
            list.Count == 0 ? "Đơn phải có ít nhất một sản phẩm" :
            list.Any(line => line.Quantity <= 0) ? "Số lượng mua phải lớn hơn 0" :
            list.Select(line => line.ProductId).Distinct().Count() != list.Count ? "Mỗi sản phẩm chỉ được xuất hiện một lần trong đơn" :
            list.Count > MaxProducts ? $"Mỗi hoá đơn có tối đa {MaxProducts} sản phẩm" :
            list.Any(line => line.Quantity > MaxQuantityPerProduct) ? $"Mỗi sản phẩm mua tối đa {MaxQuantityPerProduct} cái" :
            null;

        if (error is not null)
            throw new DomainException(error);

        return new Cart(list);
    }
}
