using ShopApi.Behavior.Support;
using Xunit.Gherkin.Quick;
using static ShopApi.Behavior.Support.GherkinHelpers;
using DataTable = Gherkin.Ast.DataTable;

namespace ShopApi.Behavior.Features;

/*
 * Class cha của mọi feature: chứa các step dùng chung cho nhiều file .feature
 * (dựng cửa hàng, đặt đơn, thời gian trôi, kết quả cơ bản của đơn). Step chỉ dùng cho một feature nằm trong class của
 * feature đó (OrderLimitsFeature, OrderPricingFeature, ...).
 *
 * Quy ước viết theo Xunit.Gherkin.Quick:
 *   - Mỗi file .feature có một class cùng tên, gắn [FeatureFile] và kế thừa class này; mỗi tình huống là một test xUnit
 *     riêng, nên mỗi tình huống có một đối tượng mới (ShopDriver mới: file dữ liệu tạm và đồng hồ giả riêng).
 *   - Trạng thái dùng chung giữa các step của một tình huống nằm trong biến của class (Shop). Dọn dẹp trong Dispose.
 *   - Nội dung [Given]/[When]/[Then] là regex (.NET) của câu step, không gồm từ khoá Given/When/Then/And.
 *   - Thư viện ghép step theo từ khoá: câu viết với And chỉ khớp hàm có [And]. Vì vậy mỗi hàm step có thêm một
 *     attribute [And] cùng regex với [Given]/[When]/[Then] của nó.
 *   - Cùng một hành động dùng ở Given và When thì gắn nhiều attribute lên một hàm, với câu khác nhau
 *     ("đặt đơn" cho When, "đã đặt đơn" cho Given).
 *   - Số tham số của hàm = số nhóm bắt ( ) trong regex, cộng một DataTable (đứng cuối) nếu step có bảng.
 *
 * Mỗi step viết theo Arrange - Act - Assert, giống các test ở tests/ShopApi.Tests:
 *   Arrange: đọc tham số và bảng của step, dựng dữ liệu cần dùng.
 *   Act:     gọi đúng một hành động lên ứng dụng (hoặc đọc kết quả của hành động gần nhất).
 *   Assert:  chỉ có ở step Then; so kết quả với điều mong đợi.
 */
public abstract class ShopFeatureBase : Feature, IDisposable
{
    protected readonly ShopDriver Shop = new();

    public void Dispose() => Shop.Dispose();

    // ---------- Given: dữ liệu nền ----------

    /* Khai báo mặt hàng của tình huống. Cột: Tên, Giá, Tồn. */
    [Given(@"^cửa hàng có các mặt hàng sau:$")]
    [And(@"^cửa hàng có các mặt hàng sau:$")]
    public async Task Shop_has_products(DataTable table)
    {
        // Arrange: mỗi dòng của bảng là một mặt hàng
        var products = Rows(table)
            .Select(row => (Name: row["Tên"], Price: Money(row["Giá"]), Stock: int.Parse(row["Tồn"].Replace(".", ""))))
            .ToList();

        // Act: thêm từng mặt hàng vào cửa hàng (AddProduct tự kiểm tra việc thêm thành công)
        foreach (var product in products)
            await Shop.AddProduct(product.Name, product.Price, product.Stock);
    }

    /* Khai báo voucher. Loại là "%" hoặc "Số tiền"; ô để trống nghĩa là không nhập. */
    [Given(@"^có voucher:$")]
    [And(@"^có voucher:$")]
    public async Task Vouchers_exist(DataTable table)
    {
        foreach (var row in Rows(table))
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
            await Shop.AddVoucher(code, type, value, minOrder, maxDiscount, quantity, expiresInDays);
        }
    }

    // ---------- Given hoặc When: khách đặt đơn, thời gian trôi ----------

    /* Khách đặt đơn không dùng voucher. Cột: Mặt hàng, Số lượng. */
    [When(@"^khách ""([^""]*)"" đặt đơn gồm:$")]
    [And(@"^khách ""([^""]*)"" đặt đơn gồm:$")]
    [Given(@"^khách ""([^""]*)"" đã đặt đơn gồm:$")]
    [And(@"^khách ""([^""]*)"" đã đặt đơn gồm:$")]
    public async Task Customer_places_order(string customer, DataTable table)
    {
        // Arrange: giỏ hàng của khách, không có voucher
        var lines = CartLines(table);

        // Act: đặt đơn
        await Shop.PlaceOrder(customer, null, lines);
    }

    /* Khách đặt đơn có nhập mã voucher. */
    [When(@"^khách ""([^""]*)"" đặt đơn dùng voucher ""([^""]*)"" gồm:$")]
    [And(@"^khách ""([^""]*)"" đặt đơn dùng voucher ""([^""]*)"" gồm:$")]
    [Given(@"^khách ""([^""]*)"" đã đặt đơn dùng voucher ""([^""]*)"" gồm:$")]
    [And(@"^khách ""([^""]*)"" đã đặt đơn dùng voucher ""([^""]*)"" gồm:$")]
    public async Task Customer_places_order_with_voucher(string customer, string voucherCode, DataTable table)
    {
        // Arrange: giỏ hàng của khách, kèm mã voucher
        var lines = CartLines(table);

        // Act: đặt đơn
        await Shop.PlaceOrder(customer, voucherCode, lines);
    }

    /* Thời gian trôi qua (đồng hồ giả của tình huống). */
    [When(@"^thời gian trôi qua (\d+) ngày$")]
    [And(@"^thời gian trôi qua (\d+) ngày$")]
    [Given(@"^thời gian đã trôi qua (\d+) ngày$")]
    [And(@"^thời gian đã trôi qua (\d+) ngày$")]
    public void Time_passes(int days)
    {
        // Arrange: khoảng thời gian cần trôi
        var duration = TimeSpan.FromDays(days);

        // Act: chạy đồng hồ giả tới trước
        Shop.Clock.Advance(duration);
    }

    // ---------- Then: kết quả cơ bản của đơn ----------

    [Then(@"^đơn được nhận$")]
    [And(@"^đơn được nhận$")]
    public void Order_is_received()
    {
        // Arrange: kết quả mong đợi là đơn được tạo (201) ở trạng thái Received
        var expectedStatusCode = HttpStatusCode.Created;
        var expectedOrderStatus = "Received";

        // Act: đọc phản hồi của lần đặt đơn gần nhất
        var statusCode = Shop.LastStatus;
        var order = Shop.TryLastJson();

        // Assert
        Assert.True(statusCode == expectedStatusCode, $"Đơn không được nhận: {(int)statusCode} {Shop.LastBody}");
        Assert.Equal(expectedOrderStatus, order!.Value.GetProperty("status").GetString());
    }

    [Then(@"^đơn bị từ chối với thông báo chứa ""([^""]*)""$")]
    [And(@"^đơn bị từ chối với thông báo chứa ""([^""]*)""$")]
    public void Order_is_rejected(string expectedMessagePart)
    {
        // Arrange: kết quả mong đợi là bị từ chối (400) kèm thông báo lỗi
        var expectedStatusCode = HttpStatusCode.BadRequest;

        // Act: đọc phản hồi của lần đặt đơn gần nhất
        var statusCode = Shop.LastStatus;
        var response = Shop.TryLastJson();
        var errorMessage = response is { } json && json.TryGetProperty("error", out var error) ? error.GetString() ?? "" : "";

        // Assert
        Assert.True(statusCode == expectedStatusCode, $"Lẽ ra phải bị từ chối nhưng trả {(int)statusCode}: {Shop.LastBody}");
        Assert.Contains(expectedMessagePart, errorMessage, StringComparison.OrdinalIgnoreCase);
    }

    /* Kiểm một khoản tiền của phản hồi gần nhất (đơn hàng hoặc kết quả xem trước voucher). */
    [Then(@"^(tiền hàng|thuế|giảm giá|tổng thanh toán) là ([\d.]+)đ$")]
    [And(@"^(tiền hàng|thuế|giảm giá|tổng thanh toán) là ([\d.]+)đ$")]
    public void Amount_is(string label, string amount)
    {
        // Arrange: khoản tiền mong đợi
        var expected = Money(amount);

        // Act: đọc phản hồi gần nhất
        var response = Shop.LastJson();

        // Assert
        AssertAmount(response, label, expected);
    }

    [Then(@"^tồn kho của ""([^""]*)"" là (\d+)$")]
    [And(@"^tồn kho của ""([^""]*)"" là (\d+)$")]
    public async Task Stock_is(string productName, int expectedStock)
    {
        // Arrange: không cần dựng thêm, tên mặt hàng và tồn mong đợi là tham số của step

        // Act: đọc tồn kho hiện tại của mặt hàng
        var products = await Shop.GetJson("/api/products");
        var product = products.EnumerateArray().Single(p => p.GetProperty("name").GetString() == productName);
        var actualStock = product.GetProperty("stock").GetInt32();

        // Assert
        Assert.Equal(expectedStock, actualStock);
    }

    [Then(@"^voucher ""([^""]*)"" đã dùng (\d+) lượt$")]
    [And(@"^voucher ""([^""]*)"" đã dùng (\d+) lượt$")]
    public async Task Voucher_used(string voucherCode, int expectedUsed)
    {
        // Arrange: không cần dựng thêm, mã voucher và số lượt mong đợi là tham số của step

        // Act: đọc số lượt đã dùng hiện tại của voucher
        var vouchers = await Shop.GetJson("/api/vouchers");
        var voucher = vouchers.EnumerateArray().Single(v => v.GetProperty("code").GetString() == voucherCode);
        var actualUsed = voucher.GetProperty("used").GetInt32();

        // Assert
        Assert.Equal(expectedUsed, actualUsed);
    }
}
