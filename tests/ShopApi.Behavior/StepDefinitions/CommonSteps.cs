using Reqnroll;
using ShopApi.Behavior.Support;
using static ShopApi.Behavior.StepDefinitions.StepHelpers;

namespace ShopApi.Behavior.StepDefinitions;

/*
 * Các step dùng chung cho nhiều file .feature: dựng cửa hàng, đặt đơn, đồng hồ, và các kết quả cơ bản của đơn.
 * Step chỉ dùng cho một feature nằm trong file riêng của feature đó (OrderLimitsSteps, OrderPricingSteps, ...).
 *
 * Mỗi step được viết theo Arrange - Act - Assert, giống các test ở tests/ShopApi.Tests:
 *   Arrange: đọc tham số và bảng của step, dựng dữ liệu cần dùng.
 *   Act:     gọi đúng một hành động lên ứng dụng (hoặc đọc kết quả của hành động gần nhất).
 *   Assert:  chỉ có ở step Then; so kết quả với điều mong đợi.
 * Step Given và When chỉ có Arrange và Act, không có Assert (trừ khi ghi chú nêu rõ).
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
        // Arrange: mỗi dòng của bảng là một mặt hàng
        var products = table.Rows
            .Select(row => (Name: row["Tên"], Price: Money(row["Giá"]), Stock: int.Parse(row["Tồn"].Replace(".", ""))))
            .ToList();

        // Act: thêm từng mặt hàng vào cửa hàng (AddProduct tự kiểm tra việc thêm thành công)
        foreach (var product in products)
            await shop.AddProduct(product.Name, product.Price, product.Stock);
    }

    /* Khai báo voucher. Loại là "%" hoặc "Số tiền"; ô để trống nghĩa là không nhập. */
    [Given(@"^có voucher:$")]
    public async Task GivenVouchers(DataTable table)
    {
        foreach (var row in table.Rows)
        {
            // Arrange: đọc từng cột của dòng voucher
            var code = row["Mã"];
            var type = row["Loại"];
            var value = Money(row["Giá trị"]);
            var minOrder = OptionalMoney(row["Đơn tối thiểu"]);
            var maxDiscount = OptionalMoney(row["Giảm tối đa"]);
            var quantity = int.Parse(row["Lượt dùng"]);
            var expiresInDays = OptionalInt(row["Hết hạn sau (ngày)"]);

            // Act: tạo voucher (AddVoucher tự kiểm tra việc tạo thành công)
            await shop.AddVoucher(code, type, value, minOrder, maxDiscount, quantity, expiresInDays);
        }
    }

    // ---------- Given hoặc When: khách đặt đơn, thời gian trôi ----------

    /* Khách đặt đơn không dùng voucher. Cột: Mặt hàng, Số lượng. */
    [When(@"^khách ""([^""]*)"" đặt đơn gồm:$")]
    [Given(@"^khách ""([^""]*)"" đã đặt đơn gồm:$")]
    public async Task CustomerPlacesOrder(string customer, DataTable table)
    {
        // Arrange: giỏ hàng của khách, không có voucher
        var lines = Lines(table);

        // Act: đặt đơn
        await shop.PlaceOrder(customer, null, lines);
    }

    /* Khách đặt đơn có nhập mã voucher. */
    [When(@"^khách ""([^""]*)"" đặt đơn dùng voucher ""([^""]*)"" gồm:$")]
    [Given(@"^khách ""([^""]*)"" đã đặt đơn dùng voucher ""([^""]*)"" gồm:$")]
    public async Task CustomerPlacesOrderWithVoucher(string customer, string voucherCode, DataTable table)
    {
        // Arrange: giỏ hàng của khách, kèm mã voucher
        var lines = Lines(table);

        // Act: đặt đơn
        await shop.PlaceOrder(customer, voucherCode, lines);
    }

    /* Thời gian trôi qua (đồng hồ giả của tình huống). */
    [When(@"^thời gian trôi qua (\d+) ngày$")]
    [Given(@"^thời gian đã trôi qua (\d+) ngày$")]
    public void TimePasses(int days)
    {
        // Arrange: khoảng thời gian cần trôi
        var duration = TimeSpan.FromDays(days);

        // Act: chạy đồng hồ giả tới trước
        shop.Clock.Advance(duration);
    }

    // ---------- Then: kết quả cơ bản của đơn ----------

    [Then(@"^đơn được nhận$")]
    public void ThenOrderIsReceived()
    {
        // Arrange: kết quả mong đợi là đơn được tạo (201) ở trạng thái Received
        var expectedStatusCode = HttpStatusCode.Created;
        var expectedOrderStatus = "Received";

        // Act: đọc phản hồi của lần đặt đơn gần nhất
        var statusCode = shop.LastStatus;
        var order = shop.TryLastJson();

        // Assert
        Assert.True(statusCode == expectedStatusCode, $"Đơn không được nhận: {(int)statusCode} {shop.LastBody}");
        Assert.Equal(expectedOrderStatus, order!.Value.GetProperty("status").GetString());
    }

    [Then(@"^đơn bị từ chối với thông báo chứa ""([^""]*)""$")]
    public void ThenOrderIsRejected(string expectedMessagePart)
    {
        // Arrange: kết quả mong đợi là bị từ chối (400) kèm thông báo lỗi
        var expectedStatusCode = HttpStatusCode.BadRequest;

        // Act: đọc phản hồi của lần đặt đơn gần nhất
        var statusCode = shop.LastStatus;
        var response = shop.TryLastJson();
        var errorMessage = response is { } json && json.TryGetProperty("error", out var error) ? error.GetString() ?? "" : "";

        // Assert
        Assert.True(statusCode == expectedStatusCode, $"Lẽ ra phải bị từ chối nhưng trả {(int)statusCode}: {shop.LastBody}");
        Assert.Contains(expectedMessagePart, errorMessage, StringComparison.OrdinalIgnoreCase);
    }

    /* Kiểm một khoản tiền của phản hồi gần nhất (đơn hàng hoặc kết quả xem trước voucher). */
    [Then(@"^(tiền hàng|thuế|giảm giá|tổng thanh toán) là ([\d.]+)đ$")]
    public void ThenAmountIs(string label, string amount)
    {
        // Arrange: khoản tiền mong đợi
        var expected = Money(amount);

        // Act: đọc phản hồi gần nhất
        var response = shop.LastJson();

        // Assert
        AssertAmount(response, label, expected);
    }

    [Then(@"^tồn kho của ""([^""]*)"" là (\d+)$")]
    public async Task ThenStockIs(string productName, int expectedStock)
    {
        // Arrange: không cần dựng thêm, tên mặt hàng và tồn mong đợi là tham số của step

        // Act: đọc tồn kho hiện tại của mặt hàng
        var products = await shop.GetJson("/api/products");
        var product = products.EnumerateArray().Single(p => p.GetProperty("name").GetString() == productName);
        var actualStock = product.GetProperty("stock").GetInt32();

        // Assert
        Assert.Equal(expectedStock, actualStock);
    }

    [Then(@"^voucher ""([^""]*)"" đã dùng (\d+) lượt$")]
    public async Task ThenVoucherUsed(string voucherCode, int expectedUsed)
    {
        // Arrange: không cần dựng thêm, mã voucher và số lượt mong đợi là tham số của step

        // Act: đọc số lượt đã dùng hiện tại của voucher
        var vouchers = await shop.GetJson("/api/vouchers");
        var voucher = vouchers.EnumerateArray().Single(v => v.GetProperty("code").GetString() == voucherCode);
        var actualUsed = voucher.GetProperty("used").GetInt32();

        // Assert
        Assert.Equal(expectedUsed, actualUsed);
    }
}
