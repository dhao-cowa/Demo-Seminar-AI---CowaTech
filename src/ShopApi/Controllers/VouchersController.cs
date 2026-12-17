using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Features.Vouchers.Application;
using ShopApi.Features.Vouchers.Domain;
using ShopApi.Shared;

namespace ShopApi.Controllers;

/// Chỉ kiểm bắt buộc; luật nghiệp vụ nằm trong aggregate Voucher.
public sealed class CreateVoucherRequest
{
    [Required(ErrorMessage = "Thiếu mã voucher")]
    public string Code { get; init; } = "";

    /// "Percent" hoặc "Fixed".
    [Required(ErrorMessage = "Thiếu loại voucher")]
    public string Type { get; init; } = "";

    public decimal Value { get; init; }
    public decimal? MinOrder { get; init; }
    public decimal? MaxDiscount { get; init; }
    public int Quantity { get; init; }
    public DateTime? ExpiresAt { get; init; }
}

[ApiController]
[Route("api/vouchers")]
public sealed class VouchersController(IVoucherServices vouchers) : ControllerBase
{
    [HttpGet]
    public IReadOnlyList<VoucherView> GetAll() => vouchers.List();

    [HttpPost]
    public IActionResult Create(CreateVoucherRequest req)
    {
        try
        {
            var voucher = vouchers.Create(
                req.Code, req.Type, req.Value, req.MinOrder, req.MaxDiscount, req.Quantity, req.ExpiresAt);
            var location = $"/api/vouchers/{voucher.Code}";
            return Created(location, voucher);
        }
        catch (DomainException exception)
        {
            var error = new { error = exception.Message };
            return BadRequest(error);
        }
    }
}
