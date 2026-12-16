using System.ComponentModel.DataAnnotations;

namespace ShopApi.Validation;

/// Ngày giờ phải sau thời điểm hiện tại (đúng bằng thì không hợp lệ). Bỏ trống thì hợp lệ.
/// "Bây giờ" lấy từ TimeProvider trong ValidationContext, nên test điều khiển được đồng hồ.
[AttributeUsage(AttributeTargets.Property)]
public sealed class FutureDateAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is not DateTime at)
            return ValidationResult.Success;

        var clock = context.GetService(typeof(TimeProvider)) as TimeProvider ?? TimeProvider.System;

        return at > clock.GetUtcNow().UtcDateTime
            ? ValidationResult.Success
            : new ValidationResult(
                ErrorMessage ?? "Phải sau thời điểm hiện tại",
                new[] { context.MemberName! });
    }
}
