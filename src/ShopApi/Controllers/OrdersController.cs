using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Features.Orders.Application;
using ShopApi.Shared;

namespace ShopApi.Controllers;

public sealed class ReportOrderErrorRequest
{
    [Required(ErrorMessage = "Thiếu lý do báo lỗi")]
    public string Reason { get; init; } = "";
}

/// Đặt đơn (POST /api/orders) gọi use case của checkout, xem CheckoutController.
[ApiController]
[Route("api/orders")]
public sealed class OrdersController(IOrderServices orders) : ControllerBase
{
    [HttpGet]
    public IReadOnlyList<OrderView> GetAll() => orders.List();

    /// Đánh dấu lỗi một đơn đã nhận, ví dụ kho báo số liệu thực tế lệch với phần mềm.
    [HttpPost("{id:guid}/report-error")]
    public IActionResult ReportError(Guid id, ReportOrderErrorRequest req)
    {
        try
        {
            var order = orders.ReportError(id, req.Reason);
            if (order is null)
            {
                var not_found = new { error = "Không tìm thấy đơn" };
                return NotFound(not_found);
            }

            return Ok(order);
        }
        catch (DomainException exception)
        {
            var error = new { error = exception.Message };
            return BadRequest(error);
        }
    }
}
