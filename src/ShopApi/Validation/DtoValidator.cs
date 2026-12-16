using System.ComponentModel.DataAnnotations;

namespace ShopApi.Validation;

/// Điểm vào duy nhất để kiểm tra một DTO theo các attribute gắn trên nó.
/// Dùng chung cho cả service (gọi trực tiếp) lẫn test, để luật chỉ nằm ở một nơi là DTO.
public static class DtoValidator
{
    public static IReadOnlyList<ValidationResult> Validate(object dto, TimeProvider clock)
    {
        var context = new ValidationContext(dto, new ClockServiceProvider(clock), items: null);
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(dto, context, results, validateAllProperties: true);
        return results;
    }

    /// Ném ArgumentException với thông báo của lỗi đầu tiên (API đổi thành 400).
    public static void ValidateOrThrow(object dto, TimeProvider clock)
    {
        var results = Validate(dto, clock);
        if (results.Count > 0)
            throw new ArgumentException(results[0].ErrorMessage);
    }

    /// Cho attribute lấy được TimeProvider qua ValidationContext.GetService.
    private sealed class ClockServiceProvider(TimeProvider clock) : IServiceProvider
    {
        public object? GetService(Type serviceType) => serviceType == typeof(TimeProvider) ? clock : null;
    }
}
