using Xunit.Gherkin.Quick;

namespace ShopApi.Behavior.Features;

/* Giới hạn mua hàng. Đặc tả: order-limits.feature. Các step đặt đơn và kết quả chung nằm trong ShopFeatureBase. */
[FeatureFile("./Features/order-limits.feature")]
public sealed class OrderLimitsFeature : ShopFeatureBase
{
    /* Khách đặt đơn mà giỏ hàng không có dòng nào. */
    [When(@"^khách ""([^""]*)"" đặt đơn trống$")]
    [And(@"^khách ""([^""]*)"" đặt đơn trống$")]
    public async Task Customer_places_empty_order(string customer)
    {
        // Arrange: giỏ hàng không có dòng nào
        var noLines = new List<(string Product, int Quantity)>();

        // Act: đặt đơn
        await Shop.PlaceOrder(customer, null, noLines);
    }
}
