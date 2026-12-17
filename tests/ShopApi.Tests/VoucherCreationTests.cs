using ShopApi.Features.Vouchers.Domain;
using ShopApi.Shared;

namespace ShopApi.Tests;

/*
 * Quy ước viết test: Arrange - Act - Assert.
 *   Arrange: dựng dữ liệu đầu vào (Req(...) chỉ đổi đúng trường test quan tâm, còn lại là giá trị hợp lệ).
 *   Act:     gọi đúng một hành động cần kiểm; lỗi được bắt lại bằng Record.Exception để không lẫn với Assert.
 *   Assert:  kiểm kết quả. Bị từ chối thì phải ném DomainException và không được lưu.
 * Giá trị của từng ca truyền bằng [InlineData], thêm ca mới chỉ cần thêm một dòng.
 * Tên test theo dạng: Create_<điều kiện>_<kết quả mong đợi>.
 */
public class VoucherCreationTests : VoucherTestBase
{
    /* Voucher đủ các trường hợp lệ thì được tạo và lưu lại. */
    [Fact]
    public void Create_ValidVoucher_IsSaved()
    {
        // Arrange
        var request = Req();

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(request.Code, created.Code);
        Assert.Single(Vouchers.List());
    }

    // ---------- Mã voucher: tối thiểu 4 ký tự, chỉ gồm A-Z và 0-9 ----------

    /* Mã rỗng bị từ chối. */
    [Fact]
    public void Create_EmptyCode_IsRejected()
    {
        // Arrange
        var request = Req(code: "");

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<DomainException>(error);
        Assert.Empty(Vouchers.List());
    }

    /* Mã quá ngắn, có chữ thường, ký tự đặc biệt, khoảng trắng hoặc chữ có dấu đều bị từ chối. */
    [Theory]
    [InlineData("")]
    [InlineData("ABC")]
    [InlineData("A1")]
    [InlineData("giam10")]
    [InlineData("Giam10")]
    [InlineData("GIAM-10")]
    [InlineData("GIAM 10")]
    [InlineData("GIẢM10")]
    public void Create_InvalidCode_IsRejected(string code)
    {
        // Arrange
        var request = Req(code: code);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<DomainException>(error);
        Assert.Empty(Vouchers.List());
    }

    /* Mã từ 4 ký tự trở lên, gồm chữ in hoa và số, được chấp nhận. */
    [Theory]
    [InlineData("ABCD")]
    [InlineData("1234")]
    [InlineData("GIAM10")]
    [InlineData("SALE2026")]
    public void Create_ValidCode_IsAccepted(string code)
    {
        // Arrange
        var request = Req(code: code);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(code, created.Code);
        Assert.Single(Vouchers.List());
    }

    // ---------- Giảm theo %: giá trị từ 1 đến 100 ----------

    /* Giảm theo % ngoài khoảng 1 đến 100 bị từ chối. */
    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    [InlineData(-5)]
    public void Create_PercentValueOutOfRange_IsRejected(int value)
    {
        // Arrange
        var request = Req(type: VoucherType.Percent, value: value);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<DomainException>(error);
        Assert.Empty(Vouchers.List());
    }

    /* Giảm theo % trong khoảng 1 đến 100 được chấp nhận, gồm cả hai đầu mút. */
    [Theory]
    [InlineData(1)]
    [InlineData(50)]
    [InlineData(100)]
    public void Create_PercentValueInRange_IsAccepted(int value)
    {
        // Arrange
        var request = Req(type: VoucherType.Percent, value: value);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(value, created.Value);
        Assert.Single(Vouchers.List());
    }

    // ---------- Giảm số tiền: giá trị từ 1.000 đến 10.000.000 ----------

    /* Giảm số tiền ngoài khoảng 1.000 đến 10.000.000 bị từ chối. */
    [Theory]
    [InlineData(-1000)]
    [InlineData(0)]
    [InlineData(999)]
    [InlineData(10_000_001)]
    public void Create_FixedAmountOutOfRange_IsRejected(int value)
    {
        // Arrange
        var request = Req(type: VoucherType.Fixed, value: value);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<DomainException>(error);
        Assert.Empty(Vouchers.List());
    }

    /* Giảm số tiền trong khoảng 1.000 đến 10.000.000 được chấp nhận, gồm cả hai đầu mút. */
    [Theory]
    [InlineData(1_000)]
    [InlineData(500_000)]
    [InlineData(10_000_000)]
    public void Create_FixedAmountInRange_IsAccepted(int value)
    {
        // Arrange
        var request = Req(type: VoucherType.Fixed, value: value);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(value, created.Value);
        Assert.Single(Vouchers.List());
    }

    // ---------- Số lượt dùng: từ 1 đến 1.000 ----------

    /* Số lượt dùng nhỏ hơn 1 hoặc lớn hơn 1.000 bị từ chối. */
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1_001)]
    public void Create_QuantityOutOfRange_IsRejected(int qty)
    {
        // Arrange
        var request = Req(qty: qty);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<DomainException>(error);
        Assert.Empty(Vouchers.List());
    }

    /* Số lượt dùng từ 1 đến 1.000 được chấp nhận, gồm cả hai đầu mút. */
    [Theory]
    [InlineData(1)]
    [InlineData(1_000)]
    public void Create_QuantityInRange_IsAccepted(int qty)
    {
        // Arrange
        var request = Req(qty: qty);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(qty, created.Quantity);
        Assert.Single(Vouchers.List());
    }

    // ---------- Đơn tối thiểu: không bắt buộc, nếu nhập thì >= 0 ----------

    /*
     * Đơn tối thiểu âm bị từ chối.
     * Lưu ý: yêu cầu đã đổi, trước đây đơn tối thiểu phải > 0 (0 bị từ chối), nay 0 hợp lệ.
     */
    [Theory]
    [InlineData(-1)]
    [InlineData(-5)]
    public void Create_NegativeMinOrder_IsRejected(int min)
    {
        // Arrange
        var request = Req(min: min);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<DomainException>(error);
        Assert.Empty(Vouchers.List());
    }

    /* Đơn tối thiểu từ 0 trở lên được chấp nhận. */
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(100_000)]
    public void Create_MinOrderZeroOrMore_IsAccepted(int min)
    {
        // Arrange
        var request = Req(min: min);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(min, created.MinOrder);
        Assert.Single(Vouchers.List());
    }

    /* Bỏ trống đơn tối thiểu thì được chấp nhận và lưu là 0. */
    [Fact]
    public void Create_MissingMinOrder_IsAcceptedAndStoredAsZero()
    {
        // Arrange
        var request = Req(min: null);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(0, created.MinOrder);
        Assert.Single(Vouchers.List());
    }

    // ---------- Giảm tối đa: không bắt buộc, nếu nhập thì từ 1 đến 10.000.000 ----------
    // (Nhóm này để đơn tối thiểu trống để không vướng luật "giảm tối đa <= đơn tối thiểu".)

    /* Giảm tối đa bằng 0 hoặc âm bị từ chối. */
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_NonPositiveMaxDiscount_IsRejected(int max)
    {
        // Arrange
        var request = Req(min: null, max: max);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<DomainException>(error);
        Assert.Empty(Vouchers.List());
    }

    /* Giảm tối đa vượt 10.000.000 bị từ chối. */
    [Fact]
    public void Create_MaxDiscountAboveLimit_IsRejected()
    {
        // Arrange
        var request = Req(min: null, max: 10_000_001);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<DomainException>(error);
        Assert.Empty(Vouchers.List());
    }

    /* Giảm tối đa từ 1 đến 10.000.000 được chấp nhận, gồm cả hai đầu mút. */
    [Theory]
    [InlineData(1)]
    [InlineData(10_000_000)]
    public void Create_MaxDiscountWithinLimit_IsAccepted(int max)
    {
        // Arrange
        var request = Req(min: null, max: max);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(max, created.MaxDiscount);
        Assert.Single(Vouchers.List());
    }

    /* Bỏ trống giảm tối đa (không giới hạn) thì được chấp nhận. */
    [Fact]
    public void Create_MissingMaxDiscount_IsAccepted()
    {
        // Arrange
        var request = Req(max: null);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Null(created.MaxDiscount);
        Assert.Single(Vouchers.List());
    }

    // ---------- Giảm tối đa phải <= đơn tối thiểu, chỉ kiểm khi cả hai đều có giá trị ----------

    /* Giảm tối đa lớn hơn đơn tối thiểu bị từ chối. */
    [Theory]
    [InlineData(100_000, 100_001)]
    [InlineData(100_000, 5_000_000)]
    public void Create_MaxDiscountAboveMinOrder_IsRejected(int min, int max)
    {
        // Arrange
        var request = Req(min: min, max: max);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<DomainException>(error);
        Assert.Empty(Vouchers.List());
    }

    /* Giảm tối đa nhỏ hơn hoặc bằng đơn tối thiểu được chấp nhận (bằng nhau vẫn hợp lệ). */
    [Theory]
    [InlineData(100_000, 1)]
    [InlineData(100_000, 50_000)]
    [InlineData(100_000, 100_000)]
    public void Create_MaxDiscountNotAboveMinOrder_IsAccepted(int min, int max)
    {
        // Arrange
        var request = Req(min: min, max: max);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(max, created.MaxDiscount);
        Assert.Single(Vouchers.List());
    }

    /* Bỏ trống đơn tối thiểu thì không so sánh với giảm tối đa. */
    [Fact]
    public void Create_MissingMinOrder_SkipsMaxDiscountComparison()
    {
        // Arrange
        var request = Req(min: null, max: 50_000);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(50_000, created.MaxDiscount);
        Assert.Single(Vouchers.List());
    }

    /*
     * Quy ước cần xác nhận: đơn tối thiểu bằng 0 vẫn tính là "có giá trị" khi so sánh,
     * nên đơn tối thiểu 0 kèm giảm tối đa 1 bị từ chối. Chỉ null mới là "không có giá trị".
     */
    [Fact]
    public void Create_ZeroMinOrder_CountsAsValueWhenComparing()
    {
        // Arrange
        var request = Req(min: 0, max: 1);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<DomainException>(error);
        Assert.Empty(Vouchers.List());
    }

    // ---------- Hết hạn: bỏ trống hoặc phải lớn hơn thời điểm hiện tại ----------

    /* Ngày hết hạn trong quá khứ bị từ chối. daysFromNow là số ngày lệch so với "bây giờ" (âm là quá khứ). */
    [Theory]
    [InlineData(-1)]
    [InlineData(-30)]
    public void Create_ExpiryInThePast_IsRejected(int daysFromNow)
    {
        // Arrange
        var request = Req(exp: Now.AddDays(daysFromNow));

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<DomainException>(error);
        Assert.Empty(Vouchers.List());
    }

    /* Ngày hết hạn trong tương lai được chấp nhận. */
    [Theory]
    [InlineData(1)]
    [InlineData(365)]
    public void Create_ExpiryInTheFuture_IsAccepted(int daysFromNow)
    {
        // Arrange
        var expiresAt = Now.AddDays(daysFromNow);
        var request = Req(exp: expiresAt);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(expiresAt, created.ExpiresAt);
        Assert.Single(Vouchers.List());
    }

    /* Ranh giới: yêu cầu là "phải lớn hơn" thời điểm hiện tại, nên đúng bằng thì bị từ chối. */
    [Fact]
    public void Create_ExpiryExactlyNow_IsRejected()
    {
        // Arrange
        var request = Req(exp: Now);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<DomainException>(error);
        Assert.Empty(Vouchers.List());
    }

    /* Ranh giới: sau thời điểm hiện tại 1 giây là hợp lệ. */
    [Fact]
    public void Create_ExpiryOneSecondAfterNow_IsAccepted()
    {
        // Arrange
        var request = Req(exp: Now.AddSeconds(1));

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(Now.AddSeconds(1), created.ExpiresAt);
        Assert.Single(Vouchers.List());
    }

    /* Bỏ trống ngày hết hạn (không bao giờ hết hạn) thì được chấp nhận. */
    [Fact]
    public void Create_MissingExpiry_IsAccepted()
    {
        // Arrange
        var request = Req(exp: null);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Null(created.ExpiresAt);
        Assert.Single(Vouchers.List());
    }
}
