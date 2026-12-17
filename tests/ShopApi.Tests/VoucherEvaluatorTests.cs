using ShopApi.Features.Vouchers.Application;

namespace ShopApi.Tests;

/*
 * Một voucher dùng được cho đơn hàng khi cùng lúc thoả:
 * mã tồn tại, chưa hết hạn, còn lượt dùng, và tiền hàng (chưa thuế) đạt đơn tối thiểu.
 * Kiểm qua IVoucherServices.CheckUsable (nơi checkout gọi), luật nằm trong aggregate Voucher.
 */
public class VoucherEvaluatorTests
{
    private static readonly DateTime Now = new(2030, 6, 1, 10, 0, 0, DateTimeKind.Utc);

    /* Dữ liệu đã lưu của voucher GIAM10 (giảm 10%); mỗi test chỉ đổi đúng trường nó quan tâm. */
    private static VoucherData ValidVoucher(
        int quantity = 5, int used = 0, decimal minOrder = 0, DateTime? expiresAt = null)
        => new("GIAM10", "Percent", 10, minOrder, null, quantity, used, expiresAt);

    /* Kiểm mã GIAM10 cho đơn có tiền hàng 1.000.000đ; voucher null nghĩa là chưa có mã đó. */
    private static VoucherUsability Check(VoucherData? voucher)
    {
        var repository = voucher is null ? new InMemoryVoucherRepository() : new InMemoryVoucherRepository(voucher);
        IVoucherServices services = new VoucherServices(repository, new FixedTimeProvider(Now));
        return services.CheckUsable("GIAM10", 1_000_000, Now);
    }

    /* Voucher đủ mọi điều kiện thì dùng được. */
    [Fact]
    public void Check_ValidVoucher_IsValid()
    {
        // Arrange
        var voucher = ValidVoucher();

        // Act
        var result = Check(voucher);

        // Assert
        Assert.True(result.IsUsable);
    }

    /* Mã không tồn tại (voucher là null) thì không dùng được. */
    [Fact]
    public void Check_MissingVoucher_IsInvalidWithNotFoundMessage()
    {
        // Arrange: không có voucher

        // Act
        var result = Check(null);

        // Assert
        Assert.False(result.IsUsable);
        Assert.Contains("không tồn tại", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    /* Hết hạn: thời điểm hết hạn không còn sau "bây giờ" (đúng bằng cũng là hết hạn). */
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void Check_ExpiredVoucher_IsInvalidWithExpiredMessage(int secondsFromNow)
    {
        // Arrange
        var voucher = ValidVoucher(expiresAt: Now.AddSeconds(secondsFromNow));

        // Act
        var result = Check(voucher);

        // Assert
        Assert.False(result.IsUsable);
        Assert.Contains("hết hạn", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    /* Chưa hết hạn, hoặc không có hạn, thì dùng được. */
    [Theory]
    [InlineData(1)]
    [InlineData(null)]
    public void Check_NotExpiredVoucher_IsValid(int? secondsFromNow)
    {
        // Arrange
        var expiresAt = secondsFromNow is { } s ? Now.AddSeconds(s) : (DateTime?)null;
        var voucher = ValidVoucher(expiresAt: expiresAt);

        // Act
        var result = Check(voucher);

        // Assert
        Assert.True(result.IsUsable);
    }

    /* Đã dùng bằng hoặc hơn số lượt cho phép thì hết lượt. */
    [Theory]
    [InlineData(5, 5)]
    [InlineData(5, 6)]
    public void Check_NoUsesLeft_IsInvalidWithOutOfUsesMessage(int quantity, int used)
    {
        // Arrange
        var voucher = ValidVoucher(quantity: quantity, used: used);

        // Act
        var result = Check(voucher);

        // Assert
        Assert.False(result.IsUsable);
        Assert.Contains("hết lượt", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    /* Còn ít nhất một lượt thì dùng được. */
    [Fact]
    public void Check_OneUseLeft_IsValid()
    {
        // Arrange
        var voucher = ValidVoucher(quantity: 5, used: 4);

        // Act
        var result = Check(voucher);

        // Assert
        Assert.True(result.IsUsable);
    }

    /* Tiền hàng (chưa thuế) nhỏ hơn đơn tối thiểu thì không dùng được. */
    [Fact]
    public void Check_SubtotalBelowMinOrder_IsInvalidWithMinOrderMessage()
    {
        // Arrange
        var voucher = ValidVoucher(minOrder: 1_050_000);

        // Act
        var result = Check(voucher);

        // Assert
        Assert.False(result.IsUsable);
        Assert.Contains("Đơn tối thiểu", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    /* Tiền hàng đúng bằng đơn tối thiểu thì dùng được. */
    [Fact]
    public void Check_SubtotalEqualsMinOrder_IsValid()
    {
        // Arrange
        var voucher = ValidVoucher(minOrder: 1_000_000);

        // Act
        var result = Check(voucher);

        // Assert
        Assert.True(result.IsUsable);
    }
}
