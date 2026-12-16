using System.ComponentModel.DataAnnotations;

namespace ShopApi.Validation;

/// Giá trị của thuộc tính này không được lớn hơn thuộc tính khác cùng đối tượng.
/// Chỉ so sánh khi cả hai đều có giá trị (null nghĩa là "không nhập" nên bỏ qua).
[AttributeUsage(AttributeTargets.Property)]
public sealed class NotGreaterThanAttribute(string otherProperty) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        var other = context.ObjectType.GetProperty(otherProperty)?.GetValue(context.ObjectInstance);
        if (value is null || other is null)
            return ValidationResult.Success;

        return Convert.ToDecimal(value) <= Convert.ToDecimal(other)
            ? ValidationResult.Success
            : new ValidationResult(
                ErrorMessage ?? $"Không được lớn hơn {otherProperty}",
                new[] { context.MemberName! });
    }
}
