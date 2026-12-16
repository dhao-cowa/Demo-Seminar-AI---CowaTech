using Reqnroll;
using ShopApi.Behavior.Support;

namespace ShopApi.Behavior.StepDefinitions;

/* Step riêng của order-limits.feature (giới hạn mua hàng). Các step đặt đơn, kết quả chung nằm trong CommonSteps. */
[Binding]
public class OrderLimitsSteps(ShopDriver shop)
{
    [When(@"^khách ""([^""]*)"" đặt đơn trống$")]
    public async Task WhenCustomerPlacesEmptyOrder(string customer)
        => await shop.PlaceOrder(customer, null, Array.Empty<(string, int)>());
}
