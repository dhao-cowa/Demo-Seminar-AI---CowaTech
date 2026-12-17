using Microsoft.AspNetCore.Mvc;
using ShopApi.Features.Products.Application;
using ShopApi.Shared;

namespace ShopApi.Controllers;

public sealed class CreateProductRequest
{
    public string Name { get; init; } = "";
    public decimal Price { get; init; }
    public int Stock { get; init; }
}

[ApiController]
[Route("api/products")]
public sealed class ProductsController(IProductServices products) : ControllerBase
{
    [HttpGet]
    public IReadOnlyList<ProductView> GetAll() => products.List();

    [HttpPost]
    public IActionResult Create(CreateProductRequest req)
    {
        try
        {
            var product = products.Create(req.Name, req.Price, req.Stock);
            var location = $"/api/products/{product.Id}";
            return Created(location, product);
        }
        catch (DomainException exception)
        {
            var error = new { error = exception.Message };
            return BadRequest(error);
        }
    }
}
