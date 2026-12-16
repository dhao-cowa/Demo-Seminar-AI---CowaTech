using Reqnroll;
using ShopApi.Behavior.Support;
using static ShopApi.Behavior.StepDefinitions.StepHelpers;

namespace ShopApi.Behavior.StepDefinitions;

/* Step riêng của order-pricing.feature (tính giá hoá đơn): xem trước voucher và kiểm đủ bốn khoản tiền. */
[Binding]
public class OrderPricingSteps(ShopDriver shop)
{
    /* Xem trước voucher trên giỏ hàng (chưa đặt đơn, chưa trừ lượt). */
    [When(@"^khách xem trước voucher ""([^""]*)"" cho đơn gồm:$")]
    public async Task WhenCustomerPreviewsVoucher(string code, DataTable table)
        => await shop.PreviewVoucher(code, Lines(table));

    [Then(@"^kết quả xem trước là hợp lệ$")]
    public void ThenPreviewIsValid()
        => Assert.True(shop.LastJson().GetProperty("valid").GetBoolean(), $"Xem trước không hợp lệ: {shop.LastBody}");

    /* Kiểm đủ bốn khoản tiền của phản hồi gần nhất (đơn hàng hoặc kết quả xem trước). Một dòng dữ liệu. */
    [Then(@"^hoá đơn có các khoản tiền sau:$")]
    public void ThenAmountsAre(DataTable table)
    {
        var expected = table.Rows.Single();
        var json = shop.LastJson();

        foreach (var (column, property) in new[]
                 { ("Tiền hàng", "subtotal"), ("Thuế", "tax"), ("Giảm giá", "discount"), ("Tổng thanh toán", "total") })
        {
            Assert.True(json.TryGetProperty(property, out var actual), $"Phản hồi không có trường '{property}': {shop.LastBody}");
            Assert.True(Money(expected[column]) == actual.GetDecimal(),
                $"{column}: mong đợi {expected[column]} nhưng là {actual.GetDecimal():N0}");
        }
    }
}
