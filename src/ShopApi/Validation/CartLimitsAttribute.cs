using System.ComponentModel.DataAnnotations;
using ShopApi.Models;

namespace ShopApi.Validation;

/// Giới hạn của giỏ hàng: tối đa 4 sản phẩm khác nhau (hoá đơn chỉ in được 4 dòng),
/// mỗi sản phẩm từ 1 đến 4 cái (chống đầu cơ), không lặp sản phẩm, và có ít nhất một sản phẩm.
[AttributeUsage(AttributeTargets.Property)]
public sealed class CartLimitsAttribute : ValidationAttribute
{
    public const int MaxProducts = 4;
    public const int MaxQuantityPerProduct = 4;

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        var lines = (value as IEnumerable<CartLine>)?.ToList() ?? new List<CartLine>();

        var error =
            lines.Count == 0 ? "Đơn phải có ít nhất một sản phẩm" :
            lines.Any(l => l.Quantity <= 0) ? "Số lượng mua phải lớn hơn 0" :
            lines.Select(l => l.ProductId).Distinct().Count() != lines.Count ? "Mỗi sản phẩm chỉ được xuất hiện một lần trong đơn" :
            lines.Count > MaxProducts ? $"Mỗi hoá đơn có tối đa {MaxProducts} sản phẩm" :
            lines.Any(l => l.Quantity > MaxQuantityPerProduct) ? $"Mỗi sản phẩm mua tối đa {MaxQuantityPerProduct} cái" :
            null;

        return error is null
            ? ValidationResult.Success
            : new ValidationResult(error, new[] { context.MemberName! });
    }
}
