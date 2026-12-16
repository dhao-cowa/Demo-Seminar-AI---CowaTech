using Reqnroll;
using ShopApi.Behavior.Support;
using static ShopApi.Behavior.StepDefinitions.StepHelpers;

namespace ShopApi.Behavior.StepDefinitions;

/*
 * Các step dùng chung cho nhiều file .feature: dựng cửa hàng, đặt đơn, đồng hồ, và các kết quả cơ bản của đơn.
 * Step chỉ dùng cho một feature nằm trong file riêng của feature đó (OrderLimitsSteps, OrderPricingSteps, ...).
 *
 * Quy ước theo tài liệu Reqnroll:
 *   - Step definition là toàn cục: một câu khớp thì dùng cho mọi file .feature, nên mỗi câu chỉ được định nghĩa một lần.
 *   - Nội dung trong [Given]/[When]/[Then] là câu của step, không gồm từ khoá Given/When/Then/And.
 *   - Reqnroll bỏ qua từ khoá khi ghép step. Cùng một hành động dùng ở Given và When thì gắn nhiều attribute
 *     lên một hàm, với câu khác nhau ("đặt đơn" cho When, "đã đặt đơn" cho Given).
 *   - Biểu thức bắt đầu bằng ^ và kết thúc bằng $ nên được hiểu là regular expression.
 *   - Số tham số của hàm = số nhóm bắt ( ) trong regex, cộng một DataTable nếu step có bảng.
 *   - Trạng thái dùng chung giữa các step của một tình huống nằm trong ShopDriver (context injection).
 */
[Binding]
public class CommonSteps(ShopDriver shop)
{
    // ---------- Given: dữ liệu nền ----------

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

    // ---------- Given hoặc When: khách đặt đơn, thời gian trôi ----------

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

    /* Thời gian trôi qua (đồng hồ giả của tình huống). */
    [When(@"^thời gian trôi qua (\d+) ngày$")]
    [Given(@"^thời gian đã trôi qua (\d+) ngày$")]
    public void TimePasses(int days) => shop.Clock.Advance(TimeSpan.FromDays(days));

    // ---------- Then: kết quả cơ bản của đơn ----------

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

    /* Kiểm một khoản tiền của phản hồi gần nhất (đơn hàng hoặc kết quả xem trước voucher). */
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

    [Then(@"^tồn kho của ""([^""]*)"" là (\d+)$")]
    public async Task ThenStockIs(string product, int stock)
    {
        var products = await shop.GetJson("/api/products");
        var item = products.EnumerateArray().Single(p => p.GetProperty("name").GetString() == product);
        Assert.Equal(stock, item.GetProperty("stock").GetInt32());
    }

    [Then(@"^voucher ""([^""]*)"" đã dùng (\d+) lượt$")]
    public async Task ThenVoucherUsed(string code, int used)
    {
        var vouchers = await shop.GetJson("/api/vouchers");
        var voucher = vouchers.EnumerateArray().Single(v => v.GetProperty("code").GetString() == code);
        Assert.Equal(used, voucher.GetProperty("used").GetInt32());
    }
}
