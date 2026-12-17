using System.Text.Json.Serialization;
using ShopApi.Framework;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        var enum_as_string = new JsonStringEnumConverter();
        options.JsonSerializerOptions.Converters.Add(enum_as_string);
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        // Lỗi validate từ attribute trên DTO trả cùng định dạng { "error": "..." } như các lỗi khác.
        options.InvalidModelStateResponseFactory = context =>
        {
            // JSON sai định dạng/kiểu (không phải lỗi của attribute): thông báo mặc định của framework là tiếng Anh, khó hiểu.
            var is_malformed = context.ModelState.Any(entry =>
                entry.Value!.Errors.Count > 0 &&
                (entry.Key.StartsWith('$') || entry.Value.Errors.Any(error => error.Exception != null)));

            var message = is_malformed
                ? "Dữ liệu gửi lên không đúng định dạng"
                : context.ModelState.Values
                    .SelectMany(state => state.Errors)
                    .Select(error => error.ErrorMessage)
                    .FirstOrDefault(text => !string.IsNullOrWhiteSpace(text)) ?? "Dữ liệu không hợp lệ";
            var error = new { error = message };
            return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(error);
        };
    });

var data_file = builder.Configuration["DataFile"]
    ?? Path.Combine(builder.Environment.ContentRootPath, "Database", "shop.json");

// Vòng ngoài đăng ký lưu trữ, use case và interface công khai của các feature (lần chạy đầu tạo sẵn mặt hàng mẫu).
builder.Services.AddShop(data_file);

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();

public partial class Program { }
