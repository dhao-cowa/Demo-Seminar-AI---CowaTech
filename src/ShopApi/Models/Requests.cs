using System.ComponentModel.DataAnnotations;
using ShopApi.Validation;

namespace ShopApi.Models;

// DTO đầu vào: dùng class (không phải record) để gắn được attribute validate của C# lên từng thuộc tính.
// Thuộc tính dùng init: gán được lúc khởi tạo / binding JSON nhưng không bị sửa về sau.

public class CreateProductRequest
{
    public string Name { get; init; } = "";
    public decimal Price { get; init; }
    public int Stock { get; init; }
}

public class CartLine
{
    public int ProductId { get; init; }
    public int Quantity { get; init; }
}

public class CreateVoucherRequest
{
    [Required(ErrorMessage = "Thiếu mã voucher")]
    [RegularExpression("^[A-Z0-9]{4,}$", ErrorMessage = "Mã voucher tối thiểu 4 ký tự, chỉ gồm chữ in hoa A-Z và số 0-9")]
    public string Code { get; init; } = "";

    public VoucherType Type { get; init; }

    // Khoảng hợp lệ phụ thuộc vào Type (xem VoucherValueByTypeAttribute).
    [VoucherValueByType]
    public decimal Value { get; init; }

    // Không bắt buộc; nếu nhập thì >= 0.
    [Range(0, double.MaxValue, ErrorMessage = "Đơn tối thiểu không được âm")]
    public decimal? MinOrder { get; init; }

    // Không bắt buộc; nếu nhập thì > 0, không quá 10.000.000, và không vượt đơn tối thiểu (khi đơn tối thiểu cũng có giá trị).
    [Range(0, VoucherLimits.MaxDiscount, MinimumIsExclusive = true, ErrorMessage = "Giảm tối đa phải lớn hơn 0 và không quá 10.000.000")]
    [NotGreaterThan(nameof(MinOrder), ErrorMessage = "Giảm tối đa không được lớn hơn đơn tối thiểu")]
    public decimal? MaxDiscount { get; init; }

    [Range(1, VoucherLimits.MaxQuantity, ErrorMessage = "Số lượt dùng phải từ 1 đến 1.000")]
    public int Quantity { get; init; }

    // Không bắt buộc; nếu nhập thì phải sau thời điểm hiện tại.
    [FutureDate(ErrorMessage = "Ngày hết hạn phải sau thời điểm hiện tại (hoặc bỏ trống)")]
    public DateTime? ExpiresAt { get; init; }
}

public class ApplyVoucherRequest
{
    public string Code { get; init; } = "";

    [CartLimits]
    public List<CartLine> Items { get; init; } = new();
}

public class CreateOrderRequest
{
    // Tên khách dùng để nhận diện khách (ví dụ khi xét khách VIP) nên không được để trống.
    [Required(ErrorMessage = "Thiếu tên khách")]
    public string CustomerName { get; init; } = "";

    [CartLimits]
    public List<CartLine> Items { get; init; } = new();

    public string? VoucherCode { get; init; }
}

public class ReportOrderErrorRequest
{
    [Required(ErrorMessage = "Thiếu lý do báo lỗi")]
    public string Reason { get; init; } = "";
}

// Kết quả trả về, không cần validate nên giữ record.
public record ApplyVoucherResult(bool Valid, string Message, decimal Subtotal, decimal Tax, decimal Discount, decimal Total);
