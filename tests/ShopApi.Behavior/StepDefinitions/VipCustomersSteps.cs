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
    public async Task CustomerPlacesManyOrders(string customer, int orderCount, int gapDays, DataTable table)
    {
        // Arrange: giỏ hàng giống nhau cho mọi đơn, và khoảng cách giữa hai đơn
        var lines = Lines(table).ToList();
        var gap = TimeSpan.FromDays(gapDays);

        // Act: đặt từng đơn, cho thời gian trôi sau mỗi đơn trừ đơn cuối
        for (var i = 1; i <= orderCount; i++)
        {
            await shop.PlaceOrder(customer, null, lines);

            var isLastOrder = i == orderCount;
            if (!isLastOrder)
                shop.Clock.Advance(gap);
        }
    }

    /* Bộ phận chăm sóc khách hàng mở danh sách khách VIP; kết quả được các bước Then đọc lại. */
    [When(@"^bộ phận chăm sóc khách hàng xem danh sách khách VIP$")]
    public async Task WhenCareViewsVipCustomers()
    {
        // Arrange: không cần dựng thêm

        // Act: mở danh sách khách VIP
        await shop.GetJson("/api/care/vip-customers");
    }

    [Then(@"^khách ""([^""]*)"" nằm trong danh sách khách VIP$")]
    public void ThenCustomerIsVip(string customer)
    {
        // Arrange: không cần dựng thêm, tên khách là tham số của step

        // Act: đọc danh sách khách VIP của lần xem gần nhất
        var vipNames = shop.LastJson().EnumerateArray().Select(c => c.GetProperty("customerName").GetString()).ToList();

        // Assert
        Assert.Contains(customer, vipNames);
    }

    [Then(@"^khách ""([^""]*)"" không nằm trong danh sách khách VIP$")]
    public void ThenCustomerIsNotVip(string customer)
    {
        // Arrange: không cần dựng thêm, tên khách là tham số của step

        // Act: đọc danh sách khách VIP của lần xem gần nhất
        var vipNames = shop.LastJson().EnumerateArray().Select(c => c.GetProperty("customerName").GetString()).ToList();

        // Assert
        Assert.DoesNotContain(customer, vipNames);
    }
}
