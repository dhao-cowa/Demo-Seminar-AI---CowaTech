using Microsoft.AspNetCore.Mvc;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orders;

    public OrdersController(OrderService orders) => _orders = orders;

    [HttpGet]
    public List<Order> GetAll() => _orders.List();

    [HttpPost]
    public IActionResult Create(CreateOrderRequest req)
    {
        var order = _orders.Create(req);
        return Created($"/api/orders/{order.Id}", order);
    }
}
