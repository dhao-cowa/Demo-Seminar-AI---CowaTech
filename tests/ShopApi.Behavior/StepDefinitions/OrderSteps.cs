using System.Text.Json;
using ShopApi.Behavior.Support;
using static ShopApi.Behavior.Support.GherkinHelpers;

namespace ShopApi.Behavior.StepDefinitions;

/* Đơn hàng: các kiểu đặt đơn, kho báo lệch số liệu, kết quả của đơn (được nhận, bị từ chối, bị đánh dấu lỗi). */
[Binding]
public sealed class OrderSteps(ShopDriver shop)
{
    // ---------- Đặt đơn ----------

    [When("khách {string} đặt đơn gồm:")]
    [Given("khách {string} đã đặt đơn gồm:")]
    public Task WhenCustomerPlacesOrder(string customer, DataTable table) =>
        shop.PlaceOrder(customer, null, CartLines(table));

    [When("khách {string} đặt đơn dùng voucher {string} gồm:")]
    [Given("khách {string} đã đặt đơn dùng voucher {string} gồm:")]
    public Task WhenCustomerPlacesOrderWithVoucher(string customer, string voucherCode, DataTable table) =>
        shop.PlaceOrder(customer, voucherCode, CartLines(table));

    [When("khách {string} đặt đơn trống")]
    public Task WhenCustomerPlacesEmptyOrder(string customer) =>
        shop.PlaceOrder(customer, null, new List<(string Product, int Quantity)>());

    /* Đặt liên tiếp nhiều đơn giống nhau, cách nhau một số ngày (không trôi thêm sau đơn cuối). */
    [When("khách {string} lần lượt đặt {int} đơn, cách nhau {int} ngày, mỗi đơn gồm:")]
    [Given("khách {string} đã lần lượt đặt {int} đơn, cách nhau {int} ngày, mỗi đơn gồm:")]
    public async Task WhenCustomerPlacesManyOrders(string customer, int orderCount, int gapDays, DataTable table)
    {
        var lines = CartLines(table);

        for (var i = 1; i <= orderCount; i++)
        {
            await shop.PlaceOrder(customer, null, lines);

            if (i < orderCount)
                shop.Clock.Advance(TimeSpan.FromDays(gapDays));
        }
    }

    // ---------- Kho ----------

    /* Kho báo số liệu thực tế lệch với phần mềm cho đơn vừa đặt gần nhất. */
    [When("kho báo lệch số liệu cho đơn gần nhất với lý do {string}")]
    public Task WhenWarehouseReportsMismatch(string reason)
    {
        Assert.NotNull(shop.LastOrderId);
        return shop.ReportOrderError(shop.LastOrderId!.Value, reason);
    }

    // ---------- Kết quả của đơn ----------

    [Then("đơn được nhận")]
    public void ThenOrderIsReceived()
    {
        Assert.True(shop.LastStatus == HttpStatusCode.Created, $"Đơn không được nhận: {(int)shop.LastStatus} {shop.LastBody}");
        Assert.Equal("Received", shop.TryLastJson()!.Value.GetProperty("status").GetString());
    }

    [Then("đơn bị từ chối với thông báo chứa {string}")]
    public void ThenOrderIsRejected(string expectedMessagePart)
    {
        var response = shop.TryLastJson();
        var errorMessage = response is { } json && json.TryGetProperty("error", out var error) ? error.GetString() ?? "" : "";

        Assert.True(shop.LastStatus == HttpStatusCode.BadRequest, $"Lẽ ra phải bị từ chối nhưng trả {(int)shop.LastStatus}: {shop.LastBody}");
        Assert.Contains(expectedMessagePart, errorMessage, StringComparison.OrdinalIgnoreCase);
    }

    /* Đọc từ phản hồi của lần đặt đơn vừa rồi. */
    [Then("đơn ở trạng thái lỗi với lý do chứa {string}")]
    public void ThenOrderIsError(string expectedReasonPart)
    {
        var statusCode = shop.LastStatus;
        var order = shop.TryLastJson();

        Assert.True(statusCode is HttpStatusCode.Created or HttpStatusCode.OK, $"Phản hồi không thành công: {(int)statusCode} {shop.LastBody}");
        Assert.Equal("Error", order!.Value.GetProperty("status").GetString());
        Assert.Contains(expectedReasonPart, order.Value.GetProperty("errorReason").GetString() ?? "", StringComparison.OrdinalIgnoreCase);
    }

    /* Đọc lại từ màn hình chăm sóc khách hàng (kiểm cả sau khi kho báo lỗi). */
    [Then("đơn gần nhất ở trạng thái lỗi với lý do chứa {string}")]
    public async Task ThenLatestOrderIsError(string expectedReasonPart)
    {
        var latestOrderId = shop.LastOrderId;
        var errorOrders = await shop.GetJson("/api/care/error-orders");
        var order = errorOrders.EnumerateArray().SingleOrDefault(o => o.GetProperty("id").GetGuid() == latestOrderId);

        Assert.True(order.ValueKind == JsonValueKind.Object, $"Đơn gần nhất không nằm trong danh sách đơn lỗi: {shop.LastBody}");
        Assert.Contains(expectedReasonPart, order.GetProperty("errorReason").GetString() ?? "", StringComparison.OrdinalIgnoreCase);
    }
}
