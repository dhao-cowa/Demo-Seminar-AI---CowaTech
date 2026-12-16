using System.ComponentModel.DataAnnotations;

namespace ShopApi.Validation;

/// Giới hạn của giỏ hàng: tối đa 4 sản phẩm khác nhau, mỗi sản phẩm từ 1 đến 4 cái, không lặp sản phẩm.
[AttributeUsage(AttributeTargets.Property)]
public sealed class CartLimitsAttribute : ValidationAttribute
{
    public const int MaxProducts = 4;
    public const int MaxQuantityPerProduct = 4;

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
        => ValidationResult.Success; // STUB (bước RED)
}
