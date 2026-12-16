using System.ComponentModel.DataAnnotations;
using ShopApi.Models;

namespace ShopApi.Validation;

/// Giá trị giảm phải nằm trong khoảng tuỳ loại voucher:
/// giảm theo % từ 1 đến 100, giảm số tiền từ 1.000 đến 10.000.000.
[AttributeUsage(AttributeTargets.Property)]
public sealed class VoucherValueByTypeAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (context.ObjectInstance is not CreateVoucherRequest request || value is not decimal amount)
            return ValidationResult.Success;

        var (valid, message) = request.Type switch
        {
            VoucherType.Percent => (
                amount >= VoucherLimits.MinPercent && amount <= VoucherLimits.MaxPercent,
                "% giảm phải từ 1 đến 100"),
            VoucherType.Fixed => (
                amount >= VoucherLimits.MinFixedAmount && amount <= VoucherLimits.MaxFixedAmount,
                "Số tiền giảm phải từ 1.000 đến 10.000.000"),
            _ => (true, "")
        };

        return valid
            ? ValidationResult.Success
            : new ValidationResult(ErrorMessage ?? message, new[] { context.MemberName! });
    }
}
