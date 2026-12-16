using System.Text.Json.Serialization;
using ShopApi.Data;
using ShopApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var dataFile = builder.Configuration["DataFile"]
    ?? Path.Combine(builder.Environment.ContentRootPath, "App_Data", "shop.json");

builder.Services.AddSingleton(new JsonFileStore(dataFile));
builder.Services.AddSingleton<ProductCatalog>();
builder.Services.AddScoped<VoucherService>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();

public partial class Program { }
