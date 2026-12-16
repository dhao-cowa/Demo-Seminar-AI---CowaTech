using System.Text.Json.Serialization;
using ShopApi.Data;
using ShopApi.Models;
using ShopApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var dataFile = builder.Configuration["DataFile"]
    ?? Path.Combine(builder.Environment.ContentRootPath, "App_Data", "shop.json");

builder.Services.AddSingleton(new JsonFileStore(dataFile));
builder.Services.AddSingleton<ProductCatalog>();
builder.Services.AddScoped<VoucherService>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/products", (ProductCatalog c) => c.All());

app.MapGet("/api/vouchers", (VoucherService s) => s.List());
app.MapPost("/api/vouchers", (CreateVoucherRequest req, VoucherService s) =>
{
    try { return Results.Created($"/api/vouchers/{req.Code}", s.Create(req)); }
    catch (ArgumentException e) { return Results.BadRequest(new { error = e.Message }); }
});
app.MapPost("/api/vouchers/apply", (ApplyVoucherRequest req, VoucherService s) => s.Apply(req));

app.MapGet("/api/orders", (OrderService s) => s.List());
app.MapPost("/api/orders", (CreateOrderRequest req, OrderService s) =>
{
    var order = s.Create(req);
    return Results.Created($"/api/orders/{order.Id}", order);
});

app.Run();

public partial class Program { }
