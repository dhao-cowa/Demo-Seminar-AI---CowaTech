using System.ComponentModel.DataAnnotations;
using ShopApi.Models;
using ShopApi.Validation;

namespace ShopApi.Tests;

/*
 * Giới hạn mua hàng của một hoá đơn: tối đa 4 sản phẩm khác nhau (hoá đơn chỉ in được 4 dòng),
 * mỗi sản phẩm tối đa 4 cái (chống đầu cơ), số lượng phải lớn hơn 0, và đơn phải có ít nhất một sản phẩm.
 */
public class CartLimitsTests
{
    private static CreateOrderRequest Order(params (int ProductId, int Quantity)[] lines) => new()
    {
        CustomerName = "An",
        Items = lines.Select(l => new CartLine { ProductId = l.ProductId, Quantity = l.Quantity }).ToList()
    };

    private static IReadOnlyList<ValidationResult> Validate(CreateOrderRequest request)
        => DtoValidator.Validate(request, TimeProvider.System);

    private static bool HasItemsError(IReadOnlyList<ValidationResult> errors, string messagePart)
        => errors.Any(e =>
            e.MemberNames.Contains(nameof(CreateOrderRequest.Items)) &&
            (e.ErrorMessage ?? "").Contains(messagePart, StringComparison.OrdinalIgnoreCase));

    /* Đúng giới hạn: 4 sản phẩm, mỗi sản phẩm 4 cái thì hợp lệ. */
    [Fact]
    public void Validate_FourProductsWithFourEach_HasNoErrors()
    {
        // Arrange
        var request = Order((1, 4), (2, 4), (3, 4), (4, 4));

        // Act
        var errors = Validate(request);

        // Assert
        Assert.Empty(errors);
    }

    /* Một sản phẩm với số lượng 1 đến 4 đều hợp lệ. */
    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    public void Validate_SingleProductWithinLimit_HasNoErrors(int quantity)
    {
        // Arrange
        var request = Order((1, quantity));

        // Act
        var errors = Validate(request);

        // Assert
        Assert.Empty(errors);
    }

    /* Quá 4 sản phẩm khác nhau thì lỗi gắn vào Items. */
    [Fact]
    public void Validate_FiveProducts_ReportsTooManyProducts()
    {
        // Arrange
        var request = Order((1, 1), (2, 1), (3, 1), (4, 1), (5, 1));

        // Act
        var errors = Validate(request);

        // Assert
        Assert.True(HasItemsError(errors, "tối đa 4 sản phẩm"));
    }

    /* Số lượng của một sản phẩm quá 4 cái thì lỗi. */
    [Theory]
    [InlineData(5)]
    [InlineData(100)]
    public void Validate_QuantityAboveFour_ReportsTooManyPerProduct(int quantity)
    {
        // Arrange
        var request = Order((1, quantity));

        // Act
        var errors = Validate(request);

        // Assert
        Assert.True(HasItemsError(errors, "tối đa 4 cái"));
    }

    /* Số lượng bằng 0 hoặc âm thì lỗi. */
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_NonPositiveQuantity_ReportsQuantityMustBePositive(int quantity)
    {
        // Arrange
        var request = Order((1, quantity));

        // Act
        var errors = Validate(request);

        // Assert
        Assert.True(HasItemsError(errors, "lớn hơn 0"));
    }

    /* Giỏ hàng trống thì lỗi. */
    [Fact]
    public void Validate_EmptyCart_ReportsAtLeastOneProduct()
    {
        // Arrange
        var request = Order();

        // Act
        var errors = Validate(request);

        // Assert
        Assert.True(HasItemsError(errors, "ít nhất một sản phẩm"));
    }

    /* Cùng một sản phẩm tách thành hai dòng (để lách giới hạn số cái) thì lỗi. */
    [Fact]
    public void Validate_SameProductOnTwoLines_ReportsDuplicate()
    {
        // Arrange
        var request = Order((1, 3), (1, 3));

        // Act
        var errors = Validate(request);

        // Assert
        Assert.True(HasItemsError(errors, "một lần"));
    }

    /* Tên khách trống thì lỗi gắn vào CustomerName (cần tên để nhận diện khách VIP). */
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_BlankCustomerName_ReportsErrorOnCustomerName(string name)
    {
        // Arrange
        var request = new CreateOrderRequest
        {
            CustomerName = name,
            Items = new() { new CartLine { ProductId = 1, Quantity = 1 } }
        };

        // Act
        var errors = Validate(request);

        // Assert
        Assert.Contains(errors, e => e.MemberNames.Contains(nameof(CreateOrderRequest.CustomerName)));
    }
}
