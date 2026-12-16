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
    public async Task WhenCustomerPreviewsVoucher(string voucherCode, DataTable table)
    {
        // Arrange: giỏ hàng cần xem trước
        var lines = Lines(table);

        // Act: xem trước voucher
        await shop.PreviewVoucher(voucherCode, lines);
    }

    [Then(@"^kết quả xem trước là hợp lệ$")]
    public void ThenPreviewIsValid()
    {
        // Arrange: không cần dựng thêm

        // Act: đọc kết quả xem trước gần nhất
        var preview = shop.LastJson();
        var isValid = preview.GetProperty("valid").GetBoolean();

        // Assert
        Assert.True(isValid, $"Xem trước không hợp lệ: {shop.LastBody}");
    }

    /* Kiểm đủ bốn khoản tiền của phản hồi gần nhất (đơn hàng hoặc kết quả xem trước). Bảng có một dòng dữ liệu. */
    [Then(@"^hoá đơn có các khoản tiền sau:$")]
    public void ThenAmountsAre(DataTable table)
    {
        // Arrange: bốn khoản tiền mong đợi
        var expected = table.Rows.Single();
        var expectedSubtotal = Money(expected["Tiền hàng"]);
        var expectedTax = Money(expected["Thuế"]);
        var expectedDiscount = Money(expected["Giảm giá"]);
        var expectedTotal = Money(expected["Tổng thanh toán"]);

        // Act: đọc phản hồi gần nhất
        var response = shop.LastJson();

        // Assert
        AssertAmount(response, "Tiền hàng", expectedSubtotal);
        AssertAmount(response, "Thuế", expectedTax);
        AssertAmount(response, "Giảm giá", expectedDiscount);
        AssertAmount(response, "Tổng thanh toán", expectedTotal);
    }
}
