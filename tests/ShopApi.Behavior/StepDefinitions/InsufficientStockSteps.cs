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
        Assert.NotNull(shop.LastOrderId);
        await shop.ReportOrderError(shop.LastOrderId!.Value, reason);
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
}
