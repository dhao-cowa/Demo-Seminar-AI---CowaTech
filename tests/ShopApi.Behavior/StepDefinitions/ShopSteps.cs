using System.Text.Json;
using Reqnroll;
using ShopApi.Behavior.Support;

namespace ShopApi.Behavior.StepDefinitions;

/*
 * Các bước (step) dùng chung cho mọi file .feature. Câu chữ của bước là ngôn ngữ nghiệp vụ mà BA và dev cùng đọc.
 *
 * Quy ước theo tài liệu Reqnroll:
 *   - Nội dung trong [Given]/[When]/[Then] là câu của step, không gồm từ khoá Given/When/Then/And.
 *   - Reqnroll bỏ qua từ khoá khi ghép step, nên cùng một hành động dùng ở Given và When thì gắn nhiều attribute
 *     lên một hàm, với câu khác nhau ("đặt đơn" cho When, "đã đặt đơn" cho Given), không viết hai hàm trùng câu.
 *   - Biểu thức bắt đầu bằng ^ và kết thúc bằng $ nên được hiểu là regular expression.
 *   - Số lượng tham số của hàm = số nhóm bắt ( ) trong regex, cộng một DataTable nếu step có bảng.
 *   - Trạng thái dùng chung giữa các step của một tình huống nằm trong ShopDriver (context injection).
 */
[Binding]
public class ShopSteps(ShopDriver shop)
{
    private static decimal Money(string text) => decimal.Parse(text.Replace(".", ""));

    private static IEnumerable<(string Product, int Quantity)> Lines(DataTable table)
        => table.Rows.Select(r => (r["Mặt hàng"], int.Parse(r["Số lượng"])));

    // ---------- Given (bối cảnh) ----------

    /* Khai báo mặt hàng của tình huống. Cột: Tên, Giá, Tồn. */
    [Given(@"^cửa hàng có các mặt hàng sau:$")]
    public async Task GivenProducts(DataTable table)
    {
        foreach (var row in table.Rows)
            await shop.AddProduct(row["Tên"], Money(row["Giá"]), int.Parse(row["Tồn"].Replace(".", "")));
    }

    /* Khai báo voucher. Loại là "%" hoặc "Số tiền"; ô để trống nghĩa là không nhập. */
    [Given(@"^có voucher:$")]
    public async Task GivenVouchers(DataTable table)
    {
        foreach (var row in table.Rows)
        {
            decimal? Optional(string column) => string.IsNullOrWhiteSpace(row[column]) ? null : Money(row[column]);
            var days = string.IsNullOrWhiteSpace(row["Hết hạn sau (ngày)"]) ? (int?)null : int.Parse(row["Hết hạn sau (ngày)"]);

            await shop.AddVoucher(
                row["Mã"], row["Loại"], Money(row["Giá trị"]),
                Optional("Đơn tối thiểu"), Optional("Giảm tối đa"), int.Parse(row["Lượt dùng"]), days);
        }
    }

    // ---------- Given hoặc When: khách đặt đơn ----------

    /* Khách đặt đơn không dùng voucher. Cột: Mặt hàng, Số lượng. */
    [When(@"^khách ""([^""]*)"" đặt đơn gồm:$")]
    [Given(@"^khách ""([^""]*)"" đã đặt đơn gồm:$")]
    public async Task CustomerPlacesOrder(string customer, DataTable table)
        => await shop.PlaceOrder(customer, null, Lines(table));

    /* Khách đặt đơn có nhập mã voucher. */
    [When(@"^khách ""([^""]*)"" đặt đơn dùng voucher ""([^""]*)"" gồm:$")]
    [Given(@"^khách ""([^""]*)"" đã đặt đơn dùng voucher ""([^""]*)"" gồm:$")]
    public async Task CustomerPlacesOrderWithVoucher(string customer, string voucher, DataTable table)
        => await shop.PlaceOrder(customer, voucher, Lines(table));

    [When(@"^khách ""([^""]*)"" đặt đơn trống$")]
    public async Task WhenCustomerPlacesEmptyOrder(string customer)
        => await shop.PlaceOrder(customer, null, Array.Empty<(string, int)>());

    /* Đặt liên tiếp nhiều đơn giống nhau, cách nhau một số ngày (không trôi thêm sau đơn cuối). */
    [When(@"^khách ""([^""]*)"" lần lượt đặt (\d+) đơn, cách nhau (\d+) ngày, mỗi đơn gồm:$")]
    [Given(@"^khách ""([^""]*)"" đã lần lượt đặt (\d+) đơn, cách nhau (\d+) ngày, mỗi đơn gồm:$")]
    public async Task CustomerPlacesManyOrders(string customer, int count, int gapDays, DataTable table)
    {
        var lines = Lines(table).ToList();
        for (var i = 0; i < count; i++)
        {
            await shop.PlaceOrder(customer, null, lines);
            if (i < count - 1)
                shop.Clock.Advance(TimeSpan.FromDays(gapDays));
        }
    }

    /* Thời gian trôi qua (đồng hồ giả của tình huống). */
    [When(@"^thời gian trôi qua (\d+) ngày$")]
    [Given(@"^thời gian đã trôi qua (\d+) ngày$")]
    public void TimePasses(int days) => shop.Clock.Advance(TimeSpan.FromDays(days));

    // ---------- When (hành động) ----------

    /* Xem trước voucher trên giỏ hàng (chưa đặt đơn, chưa trừ lượt). */
    [When(@"^khách xem trước voucher ""([^""]*)"" cho đơn gồm:$")]
    public async Task WhenCustomerPreviewsVoucher(string code, DataTable table)
        => await shop.PreviewVoucher(code, Lines(table));

    /* Kho báo số liệu thực tế lệch với phần mềm cho đơn vừa đặt gần nhất. */
    [When(@"^kho báo lệch số liệu cho đơn gần nhất với lý do ""([^""]*)""$")]
    public async Task WhenWarehouseReportsMismatch(string reason)
    {
        Assert.NotNull(shop.LastOrderId);
        await shop.ReportOrderError(shop.LastOrderId!.Value, reason);
    }

    /* Bộ phận chăm sóc khách hàng mở danh sách khách VIP; kết quả được các bước Then đọc lại. */
    [When(@"^bộ phận chăm sóc khách hàng xem danh sách khách VIP$")]
    public async Task WhenCareViewsVipCustomers() => await shop.GetJson("/api/care/vip-customers");

    // ---------- Then (kết quả mong đợi) ----------

    [Then(@"^đơn được nhận$")]
    public void ThenOrderIsReceived()
    {
        Assert.True(shop.LastStatus == HttpStatusCode.Created, $"Đơn không được nhận: {(int)shop.LastStatus} {shop.LastBody}");
        Assert.Equal("Received", shop.LastJson().GetProperty("status").GetString());
    }

    [Then(@"^đơn bị từ chối với thông báo chứa ""([^""]*)""$")]
    public void ThenOrderIsRejected(string message)
    {
        Assert.True(shop.LastStatus == HttpStatusCode.BadRequest, $"Lẽ ra phải bị từ chối nhưng trả {(int)shop.LastStatus}: {shop.LastBody}");
        var error = shop.LastJson().GetProperty("error").GetString() ?? "";
        Assert.Contains(message, error, StringComparison.OrdinalIgnoreCase);
    }

    /* Kiểm đủ bốn khoản tiền của phản hồi gần nhất (đơn hàng hoặc kết quả xem trước voucher). Một dòng dữ liệu. */
    [Then(@"^hoá đơn có các khoản tiền sau:$")]
    public void ThenAmountsAre(DataTable table)
    {
        var expected = table.Rows.Single();
        var json = shop.LastJson();

        foreach (var (column, property) in new[]
                 { ("Tiền hàng", "subtotal"), ("Thuế", "tax"), ("Giảm giá", "discount"), ("Tổng thanh toán", "total") })
        {
            Assert.True(json.TryGetProperty(property, out var actual), $"Phản hồi không có trường '{property}': {shop.LastBody}");
            Assert.True(Money(expected[column]) == actual.GetDecimal(),
                $"{column}: mong đợi {expected[column]} nhưng là {actual.GetDecimal():N0}");
        }
    }

    /* Kiểm một khoản tiền riêng lẻ, dùng khi chỉ cần một khoản. */
    [Then(@"^(tiền hàng|thuế|giảm giá|tổng thanh toán) là ([\d.]+)đ$")]
    public void ThenAmountIs(string label, string amount)
    {
        var property = label switch
        {
            "tiền hàng" => "subtotal",
            "thuế" => "tax",
            "giảm giá" => "discount",
            _ => "total"
        };
        var json = shop.LastJson();
        Assert.True(json.TryGetProperty(property, out var actual), $"Phản hồi không có trường '{property}': {shop.LastBody}");
        Assert.Equal(Money(amount), actual.GetDecimal());
    }

    [Then(@"^kết quả xem trước là hợp lệ$")]
    public void ThenPreviewIsValid()
        => Assert.True(shop.LastJson().GetProperty("valid").GetBoolean(), $"Xem trước không hợp lệ: {shop.LastBody}");

    [Then(@"^voucher ""([^""]*)"" đã dùng (\d+) lượt$")]
    public async Task ThenVoucherUsed(string code, int used)
    {
        var vouchers = await shop.GetJson("/api/vouchers");
        var voucher = vouchers.EnumerateArray().Single(v => v.GetProperty("code").GetString() == code);
        Assert.Equal(used, voucher.GetProperty("used").GetInt32());
    }

    [Then(@"^tồn kho của ""([^""]*)"" là (\d+)$")]
    public async Task ThenStockIs(string product, int stock)
    {
        var products = await shop.GetJson("/api/products");
        var item = products.EnumerateArray().Single(p => p.GetProperty("name").GetString() == product);
        Assert.Equal(stock, item.GetProperty("stock").GetInt32());
    }

    [Then(@"^đơn ở trạng thái lỗi với lý do chứa ""([^""]*)""$")]
    public void ThenOrderIsError(string reason)
    {
        Assert.True(shop.LastStatus is HttpStatusCode.Created or HttpStatusCode.OK, $"Phản hồi không thành công: {(int)shop.LastStatus} {shop.LastBody}");
        var order = shop.LastJson();
        Assert.Equal("Error", order.GetProperty("status").GetString());
        Assert.Contains(reason, order.GetProperty("errorReason").GetString() ?? "", StringComparison.OrdinalIgnoreCase);
    }

    /* Trạng thái của đơn gần nhất, đọc lại từ màn hình chăm sóc khách hàng (kiểm cả sau khi kho báo lỗi). */
    [Then(@"^đơn gần nhất ở trạng thái lỗi với lý do chứa ""([^""]*)""$")]
    public async Task ThenLatestOrderIsError(string reason)
    {
        var errors = await shop.GetJson("/api/care/error-orders");
        var order = errors.EnumerateArray().SingleOrDefault(o => o.GetProperty("id").GetGuid() == shop.LastOrderId);
        Assert.True(order.ValueKind == JsonValueKind.Object, $"Đơn gần nhất không nằm trong danh sách đơn lỗi: {shop.LastBody}");
        Assert.Contains(reason, order.GetProperty("errorReason").GetString() ?? "", StringComparison.OrdinalIgnoreCase);
    }

    [Then(@"^màn hình chăm sóc khách hàng có đơn lỗi của khách ""([^""]*)""$")]
    public async Task ThenCareScreenHasErrorOf(string customer)
    {
        var errors = await shop.GetJson("/api/care/error-orders");
        Assert.Contains(errors.EnumerateArray(), o => o.GetProperty("customerName").GetString() == customer);
    }

    [Then(@"^màn hình chăm sóc khách hàng không có đơn lỗi của khách ""([^""]*)""$")]
    public async Task ThenCareScreenHasNoErrorOf(string customer)
    {
        var errors = await shop.GetJson("/api/care/error-orders");
        Assert.DoesNotContain(errors.EnumerateArray(), o => o.GetProperty("customerName").GetString() == customer);
    }

    [Then(@"^màn hình chăm sóc khách hàng không có đơn lỗi nào$")]
    public async Task ThenCareScreenHasNoErrors()
    {
        var errors = await shop.GetJson("/api/care/error-orders");
        Assert.Empty(errors.EnumerateArray());
    }

    /* Đọc kết quả của bước When "xem danh sách khách VIP". */
    [Then(@"^khách ""([^""]*)"" nằm trong danh sách khách VIP$")]
    public void ThenCustomerIsVip(string customer)
        => Assert.Contains(shop.LastJson().EnumerateArray(), c => c.GetProperty("customerName").GetString() == customer);

    [Then(@"^khách ""([^""]*)"" không nằm trong danh sách khách VIP$")]
    public void ThenCustomerIsNotVip(string customer)
        => Assert.DoesNotContain(shop.LastJson().EnumerateArray(), c => c.GetProperty("customerName").GetString() == customer);
}
