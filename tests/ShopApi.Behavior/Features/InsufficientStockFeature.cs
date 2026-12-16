using System.Text.Json;
using Xunit.Gherkin.Quick;

namespace ShopApi.Behavior.Features;

/* Đơn đặt khi kho không đủ hàng. Đặc tả: insufficient-stock.feature. Gồm cả màn hình chăm sóc khách hàng. */
[FeatureFile("./Features/insufficient-stock.feature")]
public sealed class InsufficientStockFeature : ShopFeatureBase
{
    /* Kho báo số liệu thực tế lệch với phần mềm cho đơn vừa đặt gần nhất. */
    [When(@"^kho báo lệch số liệu cho đơn gần nhất với lý do ""([^""]*)""$")]
    [And(@"^kho báo lệch số liệu cho đơn gần nhất với lý do ""([^""]*)""$")]
    public async Task Warehouse_reports_mismatch(string reason)
    {
        // Arrange: đơn gần nhất là đơn mà kho báo lệch
        Assert.NotNull(Shop.LastOrderId);
        var orderId = Shop.LastOrderId!.Value;

        // Act: kho báo lỗi cho đơn đó
        await Shop.ReportOrderError(orderId, reason);
    }

    [Then(@"^đơn ở trạng thái lỗi với lý do chứa ""([^""]*)""$")]
    [And(@"^đơn ở trạng thái lỗi với lý do chứa ""([^""]*)""$")]
    public void Order_is_error(string expectedReasonPart)
    {
        // Arrange: kết quả mong đợi là đơn được ghi nhận nhưng ở trạng thái Error
        var expectedOrderStatus = "Error";

        // Act: đọc phản hồi của lần đặt đơn gần nhất
        var statusCode = Shop.LastStatus;
        var order = Shop.TryLastJson();

        // Assert
        Assert.True(statusCode is HttpStatusCode.Created or HttpStatusCode.OK, $"Phản hồi không thành công: {(int)statusCode} {Shop.LastBody}");
        Assert.Equal(expectedOrderStatus, order!.Value.GetProperty("status").GetString());
        Assert.Contains(expectedReasonPart, order.Value.GetProperty("errorReason").GetString() ?? "", StringComparison.OrdinalIgnoreCase);
    }

    /* Trạng thái của đơn gần nhất, đọc lại từ màn hình chăm sóc khách hàng (kiểm cả sau khi kho báo lỗi). */
    [Then(@"^đơn gần nhất ở trạng thái lỗi với lý do chứa ""([^""]*)""$")]
    [And(@"^đơn gần nhất ở trạng thái lỗi với lý do chứa ""([^""]*)""$")]
    public async Task Latest_order_is_error(string expectedReasonPart)
    {
        // Arrange: đơn cần tìm là đơn gần nhất khách vừa đặt
        var latestOrderId = Shop.LastOrderId;

        // Act: mở danh sách đơn lỗi của màn hình chăm sóc khách hàng và tìm đơn đó
        var errorOrders = await Shop.GetJson("/api/care/error-orders");
        var order = errorOrders.EnumerateArray().SingleOrDefault(o => o.GetProperty("id").GetGuid() == latestOrderId);

        // Assert
        Assert.True(order.ValueKind == JsonValueKind.Object, $"Đơn gần nhất không nằm trong danh sách đơn lỗi: {Shop.LastBody}");
        Assert.Contains(expectedReasonPart, order.GetProperty("errorReason").GetString() ?? "", StringComparison.OrdinalIgnoreCase);
    }

    [Then(@"^màn hình chăm sóc khách hàng có đơn lỗi của khách ""([^""]*)""$")]
    [And(@"^màn hình chăm sóc khách hàng có đơn lỗi của khách ""([^""]*)""$")]
    public async Task Care_screen_has_error_of(string customer)
    {
        // Arrange: không cần dựng thêm, tên khách là tham số của step

        // Act: mở danh sách đơn lỗi và lấy tên các khách có đơn lỗi
        var errorOrders = await Shop.GetJson("/api/care/error-orders");
        var customersWithErrors = errorOrders.EnumerateArray().Select(o => o.GetProperty("customerName").GetString()).ToList();

        // Assert
        Assert.Contains(customer, customersWithErrors);
    }

    [Then(@"^màn hình chăm sóc khách hàng không có đơn lỗi của khách ""([^""]*)""$")]
    [And(@"^màn hình chăm sóc khách hàng không có đơn lỗi của khách ""([^""]*)""$")]
    public async Task Care_screen_has_no_error_of(string customer)
    {
        // Arrange: không cần dựng thêm, tên khách là tham số của step

        // Act: mở danh sách đơn lỗi và lấy tên các khách có đơn lỗi
        var errorOrders = await Shop.GetJson("/api/care/error-orders");
        var customersWithErrors = errorOrders.EnumerateArray().Select(o => o.GetProperty("customerName").GetString()).ToList();

        // Assert
        Assert.DoesNotContain(customer, customersWithErrors);
    }

    [Then(@"^màn hình chăm sóc khách hàng không có đơn lỗi nào$")]
    [And(@"^màn hình chăm sóc khách hàng không có đơn lỗi nào$")]
    public async Task Care_screen_has_no_errors()
    {
        // Arrange: không cần dựng thêm

        // Act: mở danh sách đơn lỗi
        var errorOrders = await Shop.GetJson("/api/care/error-orders");
        var errorCount = errorOrders.GetArrayLength();

        // Assert
        Assert.Equal(0, errorCount);
    }
}
