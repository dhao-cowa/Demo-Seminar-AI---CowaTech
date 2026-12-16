using Xunit.Gherkin.Quick;
using static ShopApi.Behavior.Support.GherkinHelpers;
using DataTable = Gherkin.Ast.DataTable;

namespace ShopApi.Behavior.Features;

/* Khách hàng VIP. Đặc tả: vip-customers.feature. */
[FeatureFile("./Features/vip-customers.feature")]
public sealed class VipCustomersFeature : ShopFeatureBase
{
    /* Đặt liên tiếp nhiều đơn giống nhau, cách nhau một số ngày (không trôi thêm sau đơn cuối). */
    [When(@"^khách ""([^""]*)"" lần lượt đặt (\d+) đơn, cách nhau (\d+) ngày, mỗi đơn gồm:$")]
    [And(@"^khách ""([^""]*)"" lần lượt đặt (\d+) đơn, cách nhau (\d+) ngày, mỗi đơn gồm:$")]
    [Given(@"^khách ""([^""]*)"" đã lần lượt đặt (\d+) đơn, cách nhau (\d+) ngày, mỗi đơn gồm:$")]
    [And(@"^khách ""([^""]*)"" đã lần lượt đặt (\d+) đơn, cách nhau (\d+) ngày, mỗi đơn gồm:$")]
    public async Task Customer_places_many_orders(string customer, int orderCount, int gapDays, DataTable table)
    {
        // Arrange: giỏ hàng giống nhau cho mọi đơn, và khoảng cách giữa hai đơn
        var lines = CartLines(table);
        var gap = TimeSpan.FromDays(gapDays);

        // Act: đặt từng đơn, cho thời gian trôi sau mỗi đơn trừ đơn cuối
        for (var i = 1; i <= orderCount; i++)
        {
            await Shop.PlaceOrder(customer, null, lines);

            var isLastOrder = i == orderCount;
            if (!isLastOrder)
                Shop.Clock.Advance(gap);
        }
    }

    /* Bộ phận chăm sóc khách hàng mở danh sách khách VIP; kết quả được các bước Then đọc lại. */
    [When(@"^bộ phận chăm sóc khách hàng xem danh sách khách VIP$")]
    [And(@"^bộ phận chăm sóc khách hàng xem danh sách khách VIP$")]
    public async Task Care_views_vip_customers()
    {
        // Arrange: không cần dựng thêm

        // Act: mở danh sách khách VIP
        await Shop.GetJson("/api/care/vip-customers");
    }

    [Then(@"^khách ""([^""]*)"" nằm trong danh sách khách VIP$")]
    [And(@"^khách ""([^""]*)"" nằm trong danh sách khách VIP$")]
    public void Customer_is_vip(string customer)
    {
        // Arrange: không cần dựng thêm, tên khách là tham số của step

        // Act: đọc danh sách khách VIP của lần xem gần nhất
        var vipNames = Shop.LastJson().EnumerateArray().Select(c => c.GetProperty("customerName").GetString()).ToList();

        // Assert
        Assert.Contains(customer, vipNames);
    }

    [Then(@"^khách ""([^""]*)"" không nằm trong danh sách khách VIP$")]
    [And(@"^khách ""([^""]*)"" không nằm trong danh sách khách VIP$")]
    public void Customer_is_not_vip(string customer)
    {
        // Arrange: không cần dựng thêm, tên khách là tham số của step

        // Act: đọc danh sách khách VIP của lần xem gần nhất
        var vipNames = Shop.LastJson().EnumerateArray().Select(c => c.GetProperty("customerName").GetString()).ToList();

        // Assert
        Assert.DoesNotContain(customer, vipNames);
    }
}
