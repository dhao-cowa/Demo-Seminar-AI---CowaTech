using ShopApi.Behavior.Support;

namespace ShopApi.Behavior.StepDefinitions;

/* Màn hình chăm sóc khách hàng: danh sách đơn lỗi và danh sách khách VIP. */
[Binding]
public sealed class CustomerCareSteps(ShopDriver shop)
{
    // ---------- Đơn lỗi ----------

    [Then("màn hình chăm sóc khách hàng có đơn lỗi của khách {string}")]
    public async Task ThenCareScreenHasErrorOf(string customer) =>
        Assert.Contains(customer, await CustomersWithErrors());

    [Then("màn hình chăm sóc khách hàng không có đơn lỗi của khách {string}")]
    public async Task ThenCareScreenHasNoErrorOf(string customer) =>
        Assert.DoesNotContain(customer, await CustomersWithErrors());

    [Then("màn hình chăm sóc khách hàng không có đơn lỗi nào")]
    public async Task ThenCareScreenHasNoErrors() =>
        Assert.Equal(0, (await shop.GetJson("/api/care/error-orders")).GetArrayLength());

    // ---------- Khách VIP ----------

    /* Kết quả được các step Then đọc lại. */
    [When("bộ phận chăm sóc khách hàng xem danh sách khách VIP")]
    public Task WhenCareViewsVipCustomers() => shop.GetJson("/api/care/vip-customers");

    [Then("khách {string} nằm trong danh sách khách VIP")]
    public void ThenCustomerIsVip(string customer) => Assert.Contains(customer, VipNames());

    [Then("khách {string} không nằm trong danh sách khách VIP")]
    public void ThenCustomerIsNotVip(string customer) => Assert.DoesNotContain(customer, VipNames());

    private async Task<List<string?>> CustomersWithErrors()
    {
        var errorOrders = await shop.GetJson("/api/care/error-orders");
        return errorOrders.EnumerateArray().Select(o => o.GetProperty("customerName").GetString()).ToList();
    }

    private List<string?> VipNames() =>
        shop.LastJson().EnumerateArray().Select(c => c.GetProperty("customerName").GetString()).ToList();
}
