using Reqnroll;
using ShopApi.Behavior.Support;

namespace ShopApi.Behavior.StepDefinitions;

/* Step riêng của order-limits.feature (giới hạn mua hàng). Các step đặt đơn, kết quả chung nằm trong CommonSteps. */
[Binding]
public class OrderLimitsSteps(ShopDriver shop)
{
    /* Khách đặt đơn mà giỏ hàng không có dòng nào. */
    [When(@"^khách ""([^""]*)"" đặt đơn trống$")]
    public async Task WhenCustomerPlacesEmptyOrder(string customer)
    {
        // Arrange: giỏ hàng không có dòng nào
        var noLines = Array.Empty<(string Product, int Quantity)>();

        // Act: đặt đơn
        await shop.PlaceOrder(customer, null, noLines);
    }
}
