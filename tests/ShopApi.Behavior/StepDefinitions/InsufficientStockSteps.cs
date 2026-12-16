using System.Text.Json;
using Reqnroll;
using ShopApi.Behavior.Support;

namespace ShopApi.Behavior.StepDefinitions;

/* Step riêng của insufficient-stock.feature (đơn khi kho không đủ hàng) và màn hình chăm sóc khách hàng. */
[Binding]
public class InsufficientStockSteps(ShopDriver shop)
{
    /* Kho báo số liệu thực tế lệch với phần mềm cho đơn vừa đặt gần nhất. */
    [When(@"^kho báo lệch số liệu cho đơn gần nhất với lý do ""([^""]*)""$")]
    public async Task WhenWarehouseReportsMismatch(string reason)
    {
        // Arrange: đơn gần nhất là đơn mà kho báo lệch
        Assert.NotNull(shop.LastOrderId);
        var orderId = shop.LastOrderId!.Value;

        // Act: kho báo lỗi cho đơn đó
        await shop.ReportOrderError(orderId, reason);
    }

    [Then(@"^đơn ở trạng thái lỗi với lý do chứa ""([^""]*)""$")]
    public void ThenOrderIsError(string expectedReasonPart)
    {
        // Arrange: kết quả mong đợi là đơn được ghi nhận nhưng ở trạng thái Error
        var expectedOrderStatus = "Error";

        // Act: đọc phản hồi của lần đặt đơn gần nhất
        var statusCode = shop.LastStatus;
        var order = shop.TryLastJson();

        // Assert
        Assert.True(statusCode is HttpStatusCode.Created or HttpStatusCode.OK, $"Phản hồi không thành công: {(int)statusCode} {shop.LastBody}");
        Assert.Equal(expectedOrderStatus, order!.Value.GetProperty("status").GetString());
        Assert.Contains(expectedReasonPart, order.Value.GetProperty("errorReason").GetString() ?? "", StringComparison.OrdinalIgnoreCase);
    }

    /* Trạng thái của đơn gần nhất, đọc lại từ màn hình chăm sóc khách hàng (kiểm cả sau khi kho báo lỗi). */
    [Then(@"^đơn gần nhất ở trạng thái lỗi với lý do chứa ""([^""]*)""$")]
    public async Task ThenLatestOrderIsError(string expectedReasonPart)
    {
        // Arrange: đơn cần tìm là đơn gần nhất khách vừa đặt
        var latestOrderId = shop.LastOrderId;

        // Act: mở danh sách đơn lỗi của màn hình chăm sóc khách hàng và tìm đơn đó
        var errorOrders = await shop.GetJson("/api/care/error-orders");
        var order = errorOrders.EnumerateArray().SingleOrDefault(o => o.GetProperty("id").GetGuid() == latestOrderId);

        // Assert
        Assert.True(order.ValueKind == JsonValueKind.Object, $"Đơn gần nhất không nằm trong danh sách đơn lỗi: {shop.LastBody}");
        Assert.Contains(expectedReasonPart, order.GetProperty("errorReason").GetString() ?? "", StringComparison.OrdinalIgnoreCase);
    }

    [Then(@"^màn hình chăm sóc khách hàng có đơn lỗi của khách ""([^""]*)""$")]
    public async Task ThenCareScreenHasErrorOf(string customer)
    {
        // Arrange: không cần dựng thêm, tên khách là tham số của step

        // Act: mở danh sách đơn lỗi và lấy tên các khách có đơn lỗi
        var errorOrders = await shop.GetJson("/api/care/error-orders");
        var customersWithErrors = errorOrders.EnumerateArray().Select(o => o.GetProperty("customerName").GetString()).ToList();

        // Assert
        Assert.Contains(customer, customersWithErrors);
    }

    [Then(@"^màn hình chăm sóc khách hàng không có đơn lỗi của khách ""([^""]*)""$")]
    public async Task ThenCareScreenHasNoErrorOf(string customer)
    {
        // Arrange: không cần dựng thêm, tên khách là tham số của step

        // Act: mở danh sách đơn lỗi và lấy tên các khách có đơn lỗi
        var errorOrders = await shop.GetJson("/api/care/error-orders");
        var customersWithErrors = errorOrders.EnumerateArray().Select(o => o.GetProperty("customerName").GetString()).ToList();

        // Assert
        Assert.DoesNotContain(customer, customersWithErrors);
    }

    [Then(@"^màn hình chăm sóc khách hàng không có đơn lỗi nào$")]
    public async Task ThenCareScreenHasNoErrors()
    {
        // Arrange: không cần dựng thêm

        // Act: mở danh sách đơn lỗi
        var errorOrders = await shop.GetJson("/api/care/error-orders");
        var errorCount = errorOrders.GetArrayLength();

        // Assert
        Assert.Equal(0, errorCount);
    }
}
