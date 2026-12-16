namespace ShopApi.Models;

public record CreateProductRequest(string Name, decimal Price, int Stock);

public record CartLine(int ProductId, int Quantity);

public record CreateVoucherRequest(
    string Code, VoucherType Type, decimal Value,
    decimal? MinOrder, decimal? MaxDiscount, int Quantity, DateTime? ExpiresAt);

public record ApplyVoucherRequest(string Code, List<CartLine> Items);

public record ApplyVoucherResult(bool Valid, string Message, decimal Subtotal, decimal Discount, decimal Total);

public record CreateOrderRequest(string CustomerName, List<CartLine> Items, string? VoucherCode);
