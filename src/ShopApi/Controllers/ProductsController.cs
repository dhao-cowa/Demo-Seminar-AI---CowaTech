using Microsoft.AspNetCore.Mvc;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _products;

    public ProductsController(ProductService products) => _products = products;

    [HttpGet]
    public List<Product> GetAll() => _products.List();

    [HttpPost]
    public IActionResult Create(CreateProductRequest req)
    {
        try
        {
            var product = _products.Create(req);
            return Created($"/api/products/{product.Id}", product);
        }
        catch (ArgumentException e)
        {
            return BadRequest(new { error = e.Message });
        }
    }
}
