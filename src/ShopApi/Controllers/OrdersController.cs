using Microsoft.AspNetCore.Mvc;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orders;
    private readonly CareService _care;

    public OrdersController(OrderService orders, CareService care)
    {
        _orders = orders;
        _care = care;
    }

    [HttpGet]
    public List<Order> GetAll() => _orders.List();

    /// Đặt đơn. Kho không đủ hàng vẫn trả 201 nhưng đơn có status "Error" (chờ chăm sóc khách hàng liên hệ).
    [HttpPost]
    public IActionResult Create(CreateOrderRequest req)
    {
        try
        {
            var order = _orders.Create(req);
            return Created($"/api/orders/{order.Id}", order);
        }
        catch (ArgumentException e)
        {
            return BadRequest(new { error = e.Message });
        }
    }

    /// Đánh dấu lỗi một đơn đã nhận, ví dụ kho báo số liệu thực tế lệch với phần mềm.
    [HttpPost("{id:guid}/report-error")]
    public IActionResult ReportError(Guid id, ReportOrderErrorRequest req)
    {
        try
        {
            var order = _care.ReportError(id, req.Reason);
            return order is null ? NotFound(new { error = "Không tìm thấy đơn" }) : Ok(order);
        }
        catch (ArgumentException e)
        {
            return BadRequest(new { error = e.Message });
        }
    }
}
