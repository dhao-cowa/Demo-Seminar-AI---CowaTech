using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Features.Checkout.Application;
using ShopApi.Shared;

namespace ShopApi.Controllers;

public sealed class CartLineRequest
{
    public int ProductId { get; init; }
    public int Quantity { get; init; }
}

public sealed class CreateOrderRequest
{
    [Required(ErrorMessage = "Thiếu tên khách")]
    public string CustomerName { get; init; } = "";

    public List<CartLineRequest> Items { get; init; } = new();
    public string? VoucherCode { get; init; }
}

public sealed class ApplyVoucherRequest
{
    public string Code { get; init; } = "";
    public List<CartLineRequest> Items { get; init; } = new();
}

/// Đặt đơn và xem trước giá. Giữ URL cũ (/api/orders, /api/vouchers/apply) để không đổi giao diện và BDD.
[ApiController]
public sealed class CheckoutController(ICheckoutServices checkout) : ControllerBase
{
    /// Kho không đủ hàng vẫn trả 201 nhưng đơn có status "Error" (chờ chăm sóc khách hàng liên hệ).
    [HttpPost("api/orders")]
    public IActionResult PlaceOrder(CreateOrderRequest req)
    {
        try
        {
            var lines = ToCartLines(req.Items);
            var order = checkout.PlaceOrder(req.CustomerName, lines, req.VoucherCode);
            var location = $"/api/orders/{order.Id}";
            return Created(location, order);
        }
        catch (DomainException exception)
        {
            var error = new { error = exception.Message };
            return BadRequest(error);
        }
    }

    /// Xem trước giá với voucher trên giỏ hàng, chưa tạo đơn, chưa trừ lượt.
    [HttpPost("api/vouchers/apply")]
    public IActionResult Preview(ApplyVoucherRequest req)
    {
        try
        {
            var lines = ToCartLines(req.Items);
            var preview = checkout.PreviewPrice(req.Code, lines);
            return Ok(preview);
        }
        catch (DomainException exception)
        {
            var error = new { error = exception.Message };
            return BadRequest(error);
        }
    }

    private static IEnumerable<(int ProductId, int Quantity)> ToCartLines(IEnumerable<CartLineRequest> items)
        => items.Select(item => (item.ProductId, item.Quantity));
}
