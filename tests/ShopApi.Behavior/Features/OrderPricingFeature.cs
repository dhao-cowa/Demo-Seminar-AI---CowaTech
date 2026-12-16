using Xunit.Gherkin.Quick;
using static ShopApi.Behavior.Support.GherkinHelpers;
using DataTable = Gherkin.Ast.DataTable;

namespace ShopApi.Behavior.Features;

/* Tính giá hoá đơn. Đặc tả: order-pricing.feature. Xem trước voucher và kiểm đủ bốn khoản tiền. */
[FeatureFile("./Features/order-pricing.feature")]
public sealed class OrderPricingFeature : ShopFeatureBase
{
    /* Xem trước voucher trên giỏ hàng (chưa đặt đơn, chưa trừ lượt). */
    [When(@"^khách xem trước voucher ""([^""]*)"" cho đơn gồm:$")]
    [And(@"^khách xem trước voucher ""([^""]*)"" cho đơn gồm:$")]
    public async Task Customer_previews_voucher(string voucherCode, DataTable table)
    {
        // Arrange: giỏ hàng cần xem trước
        var lines = CartLines(table);

        // Act: xem trước voucher
        await Shop.PreviewVoucher(voucherCode, lines);
    }

    [Then(@"^kết quả xem trước là hợp lệ$")]
    [And(@"^kết quả xem trước là hợp lệ$")]
    public void Preview_is_valid()
    {
        // Arrange: không cần dựng thêm

        // Act: đọc kết quả xem trước gần nhất
        var preview = Shop.LastJson();
        var isValid = preview.GetProperty("valid").GetBoolean();

        // Assert
        Assert.True(isValid, $"Xem trước không hợp lệ: {Shop.LastBody}");
    }

    /* Kiểm đủ bốn khoản tiền của phản hồi gần nhất (đơn hàng hoặc kết quả xem trước). Bảng có một dòng dữ liệu. */
    [Then(@"^hoá đơn có các khoản tiền sau:$")]
    [And(@"^hoá đơn có các khoản tiền sau:$")]
    public void Invoice_has_amounts(DataTable table)
    {
        // Arrange: bốn khoản tiền mong đợi
        var expected = Rows(table).Single();
        var expectedSubtotal = Money(expected["Tiền hàng"]);
        var expectedTax = Money(expected["Thuế"]);
        var expectedDiscount = Money(expected["Giảm giá"]);
        var expectedTotal = Money(expected["Tổng thanh toán"]);

        // Act: đọc phản hồi gần nhất
        var response = Shop.LastJson();

        // Assert
        AssertAmount(response, "Tiền hàng", expectedSubtotal);
        AssertAmount(response, "Thuế", expectedTax);
        AssertAmount(response, "Giảm giá", expectedDiscount);
        AssertAmount(response, "Tổng thanh toán", expectedTotal);
    }
}
