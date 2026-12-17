using Microsoft.AspNetCore.Mvc;
using ShopApi.Features.CustomerCare.Application;
using ShopApi.Features.Orders.Application;

namespace ShopApi.Controllers;

/// Màn hình của bộ phận chăm sóc khách hàng.
[ApiController]
[Route("api/care")]
public sealed class CareController(ICustomerCareServices customerCare) : ControllerBase
{
    [HttpGet("error-orders")]
    public IReadOnlyList<OrderView> GetErrorOrders() => customerCare.GetErrorOrders();

    [HttpGet("vip-customers")]
    public IReadOnlyList<VipCustomerView> GetVipCustomers() => customerCare.GetVipCustomers();
}
