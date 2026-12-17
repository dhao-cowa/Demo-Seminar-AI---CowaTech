using ShopApi.Behavior.Support;
using static ShopApi.Behavior.Support.GherkinHelpers;

namespace ShopApi.Behavior.StepDefinitions;

/* Các khoản tiền của hoá đơn: đọc từ phản hồi gần nhất (đơn hàng hoặc kết quả xem trước voucher). */
[Binding]
public sealed class InvoiceSteps(ShopDriver shop)
{
    [Then(@"^(tiền hàng|thuế|giảm giá|tổng thanh toán) là ([\d.]+)đ$")]
    public void ThenAmountIs(string label, string amount) => AssertAmount(shop.LastJson(), label, Money(amount));

    /* Kiểm đủ bốn khoản tiền. Bảng có một dòng dữ liệu. */
    [Then("hoá đơn có các khoản tiền sau:")]
    public void ThenInvoiceHasAmounts(DataTable table)
    {
        var expected = Rows(table).Single();
        var response = shop.LastJson();

        AssertAmount(response, "Tiền hàng", Money(expected["Tiền hàng"]));
        AssertAmount(response, "Thuế", Money(expected["Thuế"]));
        AssertAmount(response, "Giảm giá", Money(expected["Giảm giá"]));
        AssertAmount(response, "Tổng thanh toán", Money(expected["Tổng thanh toán"]));
    }
}
