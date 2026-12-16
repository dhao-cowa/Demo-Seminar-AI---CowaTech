using Microsoft.AspNetCore.Mvc;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Controllers;

/// Màn hình của bộ phận chăm sóc khách hàng.
[ApiController]
[Route("api/care")]
public class CareController : ControllerBase
{
    private readonly CareService _care;

    public CareController(CareService care) => _care = care;

    /// Các đơn bị đánh dấu lỗi để chăm sóc khách hàng liên hệ riêng với khách.
    [HttpGet("error-orders")]
    public List<Order> ErrorOrders() => _care.ErrorOrders();

    /// Khách thuộc diện theo dõi VIP (xem VipRules).
    [HttpGet("vip-customers")]
    public IReadOnlyList<VipCustomer> VipCustomers() => _care.VipCustomers();
}
