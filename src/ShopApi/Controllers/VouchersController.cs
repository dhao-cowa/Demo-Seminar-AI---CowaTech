using Microsoft.AspNetCore.Mvc;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/vouchers")]
public class VouchersController : ControllerBase
{
    private readonly VoucherService _vouchers;

    public VouchersController(VoucherService vouchers) => _vouchers = vouchers;

    [HttpGet]
    public List<Voucher> GetAll() => _vouchers.List();

    [HttpPost]
    public IActionResult Create(CreateVoucherRequest req)
    {
        try
        {
            var voucher = _vouchers.Create(req);
            return Created($"/api/vouchers/{voucher.Code}", voucher);
        }
        catch (ArgumentException e)
        {
            return BadRequest(new { error = e.Message });
        }
    }

    // Áp dụng thử voucher lên giỏ hàng, chưa tạo đơn, chưa trừ lượt dùng.
    [HttpPost("apply")]
    public IActionResult Apply(ApplyVoucherRequest req)
    {
        try
        {
            return Ok(_vouchers.Apply(req));
        }
        catch (ArgumentException e)
        {
            return BadRequest(new { error = e.Message });
        }
    }
}
