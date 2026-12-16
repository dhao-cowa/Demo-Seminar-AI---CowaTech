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
    public string Code { get; init; } = "";
    public VoucherType Type { get; init; }
    public decimal Value { get; init; }
    public decimal? MinOrder { get; init; }
    public decimal? MaxDiscount { get; init; }
    public int Quantity { get; init; }
    public DateTime? ExpiresAt { get; init; }
}

public class ApplyVoucherRequest
{
    public string Code { get; init; } = "";
    public List<CartLine> Items { get; init; } = new();
}

public class CreateOrderRequest
{
    public string CustomerName { get; init; } = "";
    public List<CartLine> Items { get; init; } = new();
    public string? VoucherCode { get; init; }
}

// Kết quả trả về, không cần validate nên giữ record.
public record ApplyVoucherResult(bool Valid, string Message, decimal Subtotal, decimal Discount, decimal Total);
