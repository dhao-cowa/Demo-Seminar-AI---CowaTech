using Reqnroll;
using ShopApi.Behavior.Support;
using static ShopApi.Behavior.StepDefinitions.StepHelpers;

namespace ShopApi.Behavior.StepDefinitions;

/* Step riêng của vip-customers.feature (khách VIP). */
[Binding]
public class VipCustomersSteps(ShopDriver shop)
{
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

    /* Bộ phận chăm sóc khách hàng mở danh sách khách VIP; kết quả được các bước Then đọc lại. */
    [When(@"^bộ phận chăm sóc khách hàng xem danh sách khách VIP$")]
    public async Task WhenCareViewsVipCustomers() => await shop.GetJson("/api/care/vip-customers");

    [Then(@"^khách ""([^""]*)"" nằm trong danh sách khách VIP$")]
    public void ThenCustomerIsVip(string customer)
        => Assert.Contains(shop.LastJson().EnumerateArray(), c => c.GetProperty("customerName").GetString() == customer);

    [Then(@"^khách ""([^""]*)"" không nằm trong danh sách khách VIP$")]
    public void ThenCustomerIsNotVip(string customer)
        => Assert.DoesNotContain(shop.LastJson().EnumerateArray(), c => c.GetProperty("customerName").GetString() == customer);
}
