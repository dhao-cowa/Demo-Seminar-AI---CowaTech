using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ShopApi.Behavior.Support;

/*
 * Điều khiển ứng dụng thật qua HTTP cho mỗi tình huống BDD.
 * Mỗi tình huống có: một file dữ liệu tạm riêng (không đụng Database/shop.json của repo) và một đồng hồ giả.
 * Reqnroll tự tạo đối tượng này cho mỗi tình huống và Dispose khi tình huống kết thúc.
 */
public sealed class ShopDriver : IDisposable
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _dir = Path.Combine(Path.GetTempPath(), "shopapi-bdd-" + Guid.NewGuid().ToString("N"));
    private readonly WebApplicationFactory<Program> _factory;

    public AdjustableTimeProvider Clock { get; } = new(new DateTimeOffset(2030, 6, 1, 10, 0, 0, TimeSpan.Zero));
    public HttpClient Http { get; }

    /// Mã sản phẩm theo tên, để các bước sau tham chiếu bằng tên.
    public Dictionary<string, int> ProductIds { get; } = new();

    public HttpStatusCode LastStatus { get; private set; }
    public string LastBody { get; private set; } = "";
    public Guid? LastOrderId { get; private set; }

    public ShopDriver()
    {
        Directory.CreateDirectory(_dir);
        var dataFile = Path.Combine(_dir, "shop.json");
        // File rỗng có sẵn để app không tự tạo mặt hàng mẫu: mỗi tình huống tự khai báo mặt hàng của mình.
        File.WriteAllText(dataFile, """{ "Products": [], "Vouchers": [], "Orders": [] }""");

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("DataFile", dataFile);
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<TimeProvider>();
                services.AddSingleton<TimeProvider>(Clock);
            });
        });
        Http = _factory.CreateClient();
    }

    public void Dispose()
    {
        Http.Dispose();
        _factory.Dispose();
        try { Directory.Delete(_dir, recursive: true); } catch (IOException) { /* file đang bị khoá, bỏ qua */ }
    }

    // ---------- Gọi API ----------

    public async Task<JsonElement> GetJson(string url)
    {
        var response = await Http.GetAsync(url);
        Record(response, await response.Content.ReadAsStringAsync());
        Assert.True(response.IsSuccessStatusCode, $"GET {url} trả {(int)response.StatusCode}: {LastBody}");
        return JsonDocument.Parse(LastBody).RootElement.Clone();
    }

    public async Task<JsonElement> Post(string url, object? body)
    {
        var response = await Http.PostAsJsonAsync(url, body, Json);
        Record(response, await response.Content.ReadAsStringAsync());
        return string.IsNullOrWhiteSpace(LastBody) ? default : JsonDocument.Parse(LastBody).RootElement.Clone();
    }

    private void Record(HttpResponseMessage response, string body)
    {
        LastStatus = response.StatusCode;
        LastBody = body;
    }

    // ---------- Dữ liệu nền ----------

    public async Task AddProduct(string name, decimal price, int stock)
    {
        var created = await Post("/api/products", new { name, price, stock });
        Assert.True(LastStatus == HttpStatusCode.Created, $"Thêm mặt hàng '{name}' thất bại: {LastBody}");
        ProductIds[name] = created.GetProperty("id").GetInt32();
    }

    public async Task AddVoucher(
        string code, string type, decimal value, decimal? minOrder, decimal? maxDiscount, int quantity, int? expiresInDays)
    {
        await Post("/api/vouchers", new
        {
            code,
            type = type == "%" ? "Percent" : "Fixed",
            value,
            minOrder,
            maxDiscount,
            quantity,
            expiresAt = expiresInDays is { } days ? Clock.GetUtcNow().UtcDateTime.AddDays(days) : (DateTime?)null
        });
        Assert.True(LastStatus == HttpStatusCode.Created, $"Thêm voucher '{code}' thất bại: {LastBody}");
    }

    // ---------- Hành động của khách ----------

    public async Task PlaceOrder(string customer, string? voucherCode, IEnumerable<(string Product, int Quantity)> lines)
    {
        var items = lines.Select(l => new { productId = ProductIdOf(l.Product), quantity = l.Quantity }).ToList();
        var order = await Post("/api/orders", new
        {
            customerName = customer,
            items,
            voucherCode = string.IsNullOrEmpty(voucherCode) ? null : voucherCode
        });

        LastOrderId = LastStatus == HttpStatusCode.Created && order.TryGetProperty("id", out var id) ? id.GetGuid() : null;
    }

    public async Task PreviewVoucher(string code, IEnumerable<(string Product, int Quantity)> lines)
    {
        var items = lines.Select(l => new { productId = ProductIdOf(l.Product), quantity = l.Quantity }).ToList();
        await Post("/api/vouchers/apply", new { code, items });
    }

    public async Task ReportOrderError(Guid orderId, string reason)
        => await Post($"/api/orders/{orderId}/report-error", new { reason });

    /// Đặt một mã sản phẩm không có thật: dùng khi tình huống muốn thử sản phẩm không tồn tại.
    private int ProductIdOf(string name)
        => ProductIds.TryGetValue(name, out var id) ? id : throw new InvalidOperationException($"Chưa khai báo mặt hàng '{name}' trong tình huống");

    // ---------- Đọc kết quả ----------

    public JsonElement LastJson() => JsonDocument.Parse(LastBody).RootElement.Clone();

    /// Như LastJson nhưng trả null khi phản hồi trống hoặc không phải JSON, để bước Assert báo lỗi dễ hiểu hơn.
    public JsonElement? TryLastJson()
    {
        if (string.IsNullOrWhiteSpace(LastBody))
            return null;

        try { return LastJson(); }
        catch (JsonException) { return null; }
    }
}
