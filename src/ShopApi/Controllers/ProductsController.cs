using Microsoft.AspNetCore.Mvc;
using ShopApi.Models;
using ShopApi.Services;

namespace ShopApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly ProductCatalog _catalog;

    public ProductsController(ProductCatalog catalog) => _catalog = catalog;

    [HttpGet]
    public List<Product> GetAll() => _catalog.All();
}
