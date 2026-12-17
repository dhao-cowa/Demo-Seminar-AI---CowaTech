using ShopApi.Behavior.Support;
using static ShopApi.Behavior.Support.GherkinHelpers;

namespace ShopApi.Behavior.StepDefinitions;

/* Voucher: tạo, xem trước trên giỏ hàng, số lượt đã dùng. Đặt đơn dùng voucher nằm trong OrderSteps. */
[Binding]
public sealed class VoucherSteps(ShopDriver shop)
{
    /* Loại là "%" hoặc "Số tiền"; ô để trống nghĩa là không nhập. */
    [Given("có voucher:")]
    public async Task GivenVouchersExist(DataTable table)
    {
        foreach (var row in Rows(table))
            await shop.AddVoucher(
                row["Mã"], row["Loại"], Money(row["Giá trị"]),
                OptionalMoney(row["Đơn tối thiểu"]), OptionalMoney(row["Giảm tối đa"]),
                int.Parse(row["Lượt dùng"]), OptionalInt(row["Hết hạn sau (ngày)"]));
    }

    /* Xem trước voucher trên giỏ hàng (chưa đặt đơn, chưa trừ lượt). */
    [When("khách xem trước voucher {string} cho đơn gồm:")]
    public Task WhenCustomerPreviewsVoucher(string voucherCode, DataTable table) =>
        shop.PreviewVoucher(voucherCode, CartLines(table));

    [Then("kết quả xem trước là hợp lệ")]
    public void ThenPreviewIsValid() =>
        Assert.True(shop.LastJson().GetProperty("isValid").GetBoolean(), $"Xem trước không hợp lệ: {shop.LastBody}");

    [Then("voucher {string} đã dùng {int} lượt")]
    public async Task ThenVoucherUsed(string voucherCode, int expectedUsed)
    {
        var vouchers = await shop.GetJson("/api/vouchers");
        var voucher = vouchers.EnumerateArray().Single(v => v.GetProperty("code").GetString() == voucherCode);

        Assert.Equal(expectedUsed, voucher.GetProperty("used").GetInt32());
    }
}
