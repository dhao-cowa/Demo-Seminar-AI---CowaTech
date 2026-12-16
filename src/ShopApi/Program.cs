using System.Text.Json.Serialization;
using ShopApi.Data;
using ShopApi.Models;
using ShopApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    .ConfigureApiBehaviorOptions(o =>
    {
        // Lỗi validate từ attribute trên DTO trả cùng định dạng { "error": "..." } như các lỗi khác.
        o.InvalidModelStateResponseFactory = context =>
        {
            // JSON sai định dạng/kiểu (không phải lỗi của attribute): thông báo mặc định của framework là tiếng Anh, khó hiểu.
            var malformed = context.ModelState.Any(kv =>
                kv.Value!.Errors.Count > 0 &&
                (kv.Key.StartsWith('$') || kv.Value.Errors.Any(e => e.Exception != null)));

            var message = malformed
                ? "Dữ liệu gửi lên không đúng định dạng"
                : context.ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m)) ?? "Dữ liệu không hợp lệ";
            return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(new { error = message });
        };
    });

var dataFile = builder.Configuration["DataFile"]
    ?? Path.Combine(builder.Environment.ContentRootPath, "App_Data", "shop.json");

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(new JsonFileStore(dataFile));
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<VoucherService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<CareService>();

var app = builder.Build();

// Lần chạy đầu (chưa có file dữ liệu): tạo sẵn vài mặt hàng mẫu.
var store = app.Services.GetRequiredService<JsonFileStore>();
if (!store.Exists)
{
    store.Save(new ShopData
    {
        Products =
        {
            new() { Id = 1, Name = "Bàn phím cơ", Price = 850_000, Stock = 10 },
            new() { Id = 2, Name = "Chuột không dây", Price = 320_000, Stock = 20 },
            new() { Id = 3, Name = "Tai nghe", Price = 540_000, Stock = 15 },
            new() { Id = 4, Name = "Lót chuột", Price = 90_000, Stock = 50 },
        }
    });
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();

public partial class Program { }
