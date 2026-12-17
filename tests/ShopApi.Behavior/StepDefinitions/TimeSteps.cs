using ShopApi.Behavior.Support;

namespace ShopApi.Behavior.StepDefinitions;

/* Thời gian trôi trên đồng hồ giả của tình huống (voucher hết hạn, đơn cũ quá 30 ngày...). */
[Binding]
public sealed class TimeSteps(ShopDriver shop)
{
    [When("thời gian trôi qua {int} ngày")]
    [Given("thời gian đã trôi qua {int} ngày")]
    public void WhenTimePasses(int days) => shop.Clock.Advance(TimeSpan.FromDays(days));
}
