using System.ComponentModel.DataAnnotations;
using ShopApi.Models;
using ShopApi.Validation;

namespace ShopApi.Tests;

/*
 * Kiểm tra trực tiếp các attribute validate gắn trên DTO CreateVoucherRequest (không đi qua VoucherService).
 * Mục đích: luật nằm trên DTO, và mỗi lỗi phải gắn đúng tên thuộc tính để client biết trường nào sai.
 */
public class VoucherRequestAttributeTests : VoucherTestBase
{
    private static IReadOnlyList<ValidationResult> Validate(CreateVoucherRequest request)
        => DtoValidator.Validate(request, new FixedTimeProvider(Now));

    private static bool HasErrorOn(IReadOnlyList<ValidationResult> errors, string property)
        => errors.Any(e => e.MemberNames.Contains(property));

    /* Dữ liệu hợp lệ thì không có lỗi nào. */
    [Fact]
    public void Validate_ValidRequest_HasNoErrors()
    {
        // Arrange
        var request = Req();

        // Act
        var errors = Validate(request);

        // Assert
        Assert.Empty(errors);
    }

    /* Các trường không bắt buộc (đơn tối thiểu, giảm tối đa, hết hạn) để trống thì không có lỗi. */
    [Fact]
    public void Validate_MissingOptionalFields_HasNoErrors()
    {
        // Arrange
        var request = Req(min: null, max: null, exp: null);

        // Act
        var errors = Validate(request);

        // Assert
        Assert.Empty(errors);
    }

    /* Mã không hợp lệ thì lỗi gắn đúng vào thuộc tính Code. */
    [Theory]
    [InlineData("")]
    [InlineData("ABC")]
    [InlineData("abcd")]
    public void Validate_InvalidCode_ReportsErrorOnCode(string code)
    {
        // Arrange
        var request = Req(code: code);

        // Act
        var errors = Validate(request);

        // Assert
        Assert.True(HasErrorOn(errors, nameof(CreateVoucherRequest.Code)));
    }

    /* Giá trị giảm sai khoảng theo từng loại thì lỗi gắn vào thuộc tính Value. */
    [Theory]
    [InlineData(VoucherType.Percent, 0)]
    [InlineData(VoucherType.Percent, 101)]
    [InlineData(VoucherType.Fixed, 999)]
    [InlineData(VoucherType.Fixed, 10_000_001)]
    public void Validate_ValueOutOfRangeForType_ReportsErrorOnValue(VoucherType type, int value)
    {
        // Arrange
        var request = Req(type: type, value: value);

        // Act
        var errors = Validate(request);

        // Assert
        Assert.True(HasErrorOn(errors, nameof(CreateVoucherRequest.Value)));
    }

    /* Số lượt dùng ngoài khoảng 1 đến 1.000 thì lỗi gắn vào thuộc tính Quantity. */
    [Theory]
    [InlineData(0)]
    [InlineData(1_001)]
    public void Validate_QuantityOutOfRange_ReportsErrorOnQuantity(int qty)
    {
        // Arrange
        var request = Req(qty: qty);

        // Act
        var errors = Validate(request);

        // Assert
        Assert.True(HasErrorOn(errors, nameof(CreateVoucherRequest.Quantity)));
    }

    /* Đơn tối thiểu âm thì lỗi gắn vào thuộc tính MinOrder. */
    [Fact]
    public void Validate_NegativeMinOrder_ReportsErrorOnMinOrder()
    {
        // Arrange
        var request = Req(min: -1);

        // Act
        var errors = Validate(request);

        // Assert
        Assert.True(HasErrorOn(errors, nameof(CreateVoucherRequest.MinOrder)));
    }

    /* Giảm tối đa bằng 0, vượt 10.000.000 hoặc lớn hơn đơn tối thiểu thì lỗi gắn vào MaxDiscount. */
    [Theory]
    [InlineData(null, 0)]
    [InlineData(null, 10_000_001)]
    [InlineData(100_000, 100_001)]
    public void Validate_InvalidMaxDiscount_ReportsErrorOnMaxDiscount(int? min, int max)
    {
        // Arrange
        var request = Req(min: min, max: max);

        // Act
        var errors = Validate(request);

        // Assert
        Assert.True(HasErrorOn(errors, nameof(CreateVoucherRequest.MaxDiscount)));
    }

    /* Ngày hết hạn không sau thời điểm hiện tại (đồng hồ cố định là Now) thì lỗi gắn vào ExpiresAt. */
    [Theory]
    [InlineData(-86_400)]
    [InlineData(0)]
    public void Validate_ExpiryNotAfterNow_ReportsErrorOnExpiresAt(int secondsFromNow)
    {
        // Arrange
        var request = Req(exp: Now.AddSeconds(secondsFromNow));

        // Act
        var errors = Validate(request);

        // Assert
        Assert.True(HasErrorOn(errors, nameof(CreateVoucherRequest.ExpiresAt)));
    }
}
