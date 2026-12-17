using ShopApi.Features.Checkout.Domain;
using ShopApi.Shared;

namespace ShopApi.Tests;

/*
 * Giới hạn mua hàng của một hoá đơn (giỏ hàng của checkout): tối đa 4 sản phẩm khác nhau (hoá đơn chỉ in được 4 dòng),
 * mỗi sản phẩm tối đa 4 cái (chống đầu cơ), số lượng phải lớn hơn 0, và đơn phải có ít nhất một sản phẩm.
 */
public class CartLimitsTests
{
    /* Tạo giỏ hàng; trả lỗi (nếu có) để Assert tách khỏi Act. */
    private static Exception? CreateCart(params (int ProductId, int Quantity)[] lines)
        => Record.Exception(() => Cart.Create(lines.Select(l => new CartLine(l.ProductId, l.Quantity))));

    private static void AssertRejected(Exception? error, string messagePart)
    {
        Assert.IsType<DomainException>(error);
        Assert.Contains(messagePart, error!.Message, StringComparison.OrdinalIgnoreCase);
    }

    /* Đúng giới hạn: 4 sản phẩm, mỗi sản phẩm 4 cái thì hợp lệ. */
    [Fact]
    public void Create_FourProductsWithFourEach_IsValid()
    {
        // Arrange
        var lines = new[] { (1, 4), (2, 4), (3, 4), (4, 4) };

        // Act
        var error = CreateCart(lines);

        // Assert
        Assert.Null(error);
    }

    /* Một sản phẩm với số lượng 1 đến 4 đều hợp lệ. */
    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    public void Create_SingleProductWithinLimit_IsValid(int quantity)
    {
        // Arrange
        var lines = new[] { (1, quantity) };

        // Act
        var error = CreateCart(lines);

        // Assert
        Assert.Null(error);
    }

    /* Quá 4 sản phẩm khác nhau thì lỗi. */
    [Fact]
    public void Create_FiveProducts_IsRejectedForTooManyProducts()
    {
        // Arrange
        var lines = new[] { (1, 1), (2, 1), (3, 1), (4, 1), (5, 1) };

        // Act
        var error = CreateCart(lines);

        // Assert
        AssertRejected(error, "tối đa 4 sản phẩm");
    }

    /* Số lượng của một sản phẩm quá 4 cái thì lỗi. */
    [Theory]
    [InlineData(5)]
    [InlineData(100)]
    public void Create_QuantityAboveFour_IsRejectedForTooManyPerProduct(int quantity)
    {
        // Arrange
        var lines = new[] { (1, quantity) };

        // Act
        var error = CreateCart(lines);

        // Assert
        AssertRejected(error, "tối đa 4 cái");
    }

    /* Số lượng bằng 0 hoặc âm thì lỗi. */
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_NonPositiveQuantity_IsRejectedForQuantityMustBePositive(int quantity)
    {
        // Arrange
        var lines = new[] { (1, quantity) };

        // Act
        var error = CreateCart(lines);

        // Assert
        AssertRejected(error, "lớn hơn 0");
    }

    /* Giỏ hàng trống thì lỗi. */
    [Fact]
    public void Create_EmptyCart_IsRejectedForAtLeastOneProduct()
    {
        // Arrange: không có dòng nào

        // Act
        var error = CreateCart();

        // Assert
        AssertRejected(error, "ít nhất một sản phẩm");
    }

    /* Cùng một sản phẩm tách thành hai dòng (để lách giới hạn số cái) thì lỗi. */
    [Fact]
    public void Create_SameProductOnTwoLines_IsRejectedForDuplicate()
    {
        // Arrange
        var lines = new[] { (1, 3), (1, 3) };

        // Act
        var error = CreateCart(lines);

        // Assert
        AssertRejected(error, "một lần");
    }
}
