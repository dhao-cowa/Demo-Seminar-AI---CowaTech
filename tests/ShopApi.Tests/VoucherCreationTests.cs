using ShopApi.Models;

namespace ShopApi.Tests;

// Quy ước viết test: Arrange - Act - Assert.
//   Arrange: dựng dữ liệu đầu vào (Req(...) chỉ đổi đúng trường test quan tâm, còn lại là giá trị hợp lệ).
//   Act:     gọi đúng một hành động cần kiểm; lỗi được bắt lại bằng Record.Exception để không lẫn với Assert.
//   Assert:  kiểm kết quả. Bị từ chối thì phải ném ArgumentException và không được lưu.
// Giá trị của từng ca truyền bằng [InlineData], thêm ca mới chỉ cần thêm một dòng.
public class VoucherCreationTests : VoucherTestBase
{
    // ---- Voucher hợp lệ ----
    [Fact]
    public void Voucher_hop_le_duoc_tao()
    {
        // Arrange
        var request = Req();

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(request.Code, created.Code);
        Assert.Single(Vouchers.List());
    }

    // ---- Mã voucher: tối thiểu 4 ký tự, chỉ gồm A-Z và 0-9 ----
    [Fact]
    public void Ma_rong_bi_tu_choi()
    {
        // Arrange
        var request = Req(code: "");

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<ArgumentException>(error);
        Assert.Empty(Vouchers.List());
    }

    [Theory]
    [InlineData("")]
    [InlineData("ABC")]
    [InlineData("A1")]
    [InlineData("giam10")]
    [InlineData("Giam10")]
    [InlineData("GIAM-10")]
    [InlineData("GIAM 10")]
    [InlineData("GIẢM10")]
    public void Ma_khong_hop_le_bi_tu_choi(string code)
    {
        // Arrange
        var request = Req(code: code);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<ArgumentException>(error);
        Assert.Empty(Vouchers.List());
    }

    [Theory]
    [InlineData("ABCD")]
    [InlineData("1234")]
    [InlineData("GIAM10")]
    [InlineData("SALE2026")]
    public void Ma_hop_le_duoc_chap_nhan(string code)
    {
        // Arrange
        var request = Req(code: code);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(code, created.Code);
        Assert.Single(Vouchers.List());
    }

    // ---- Giảm theo %: giá trị từ 1 đến 100 ----
    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    [InlineData(-5)]
    public void Giam_theo_phan_tram_ngoai_1_den_100_bi_tu_choi(int value)
    {
        // Arrange
        var request = Req(type: VoucherType.Percent, value: value);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<ArgumentException>(error);
        Assert.Empty(Vouchers.List());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(50)]
    [InlineData(100)]
    public void Giam_theo_phan_tram_trong_1_den_100_duoc_chap_nhan(int value)
    {
        // Arrange
        var request = Req(type: VoucherType.Percent, value: value);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(value, created.Value);
        Assert.Single(Vouchers.List());
    }

    // ---- Giảm số tiền: giá trị từ 1.000 đến 10.000.000 ----
    [Theory]
    [InlineData(-1000)]
    [InlineData(0)]
    [InlineData(999)]
    [InlineData(10_000_001)]
    public void Giam_so_tien_ngoai_1000_den_10_trieu_bi_tu_choi(int value)
    {
        // Arrange
        var request = Req(type: VoucherType.Fixed, value: value);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<ArgumentException>(error);
        Assert.Empty(Vouchers.List());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(500_000)]
    [InlineData(10_000_000)]
    public void Giam_so_tien_trong_1000_den_10_trieu_duoc_chap_nhan(int value)
    {
        // Arrange
        var request = Req(type: VoucherType.Fixed, value: value);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(value, created.Value);
        Assert.Single(Vouchers.List());
    }

    // ---- Số lượt dùng: từ 1 đến 1.000 ----
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1_001)]
    public void So_luot_dung_ngoai_1_den_1000_bi_tu_choi(int qty)
    {
        // Arrange
        var request = Req(qty: qty);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<ArgumentException>(error);
        Assert.Empty(Vouchers.List());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(1_000)]
    public void So_luot_dung_trong_1_den_1000_duoc_chap_nhan(int qty)
    {
        // Arrange
        var request = Req(qty: qty);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(qty, created.Quantity);
        Assert.Single(Vouchers.List());
    }

    // ---- Đơn tối thiểu: không bắt buộc, nếu nhập thì >= 0 ----
    // YÊU CẦU ĐÃ ĐỔI: trước đây phải > 0 (0 bị từ chối), nay 0 hợp lệ.
    [Theory]
    [InlineData(-1)]
    [InlineData(-5)]
    public void Don_toi_thieu_am_bi_tu_choi(int min)
    {
        // Arrange
        var request = Req(min: min);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<ArgumentException>(error);
        Assert.Empty(Vouchers.List());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(100_000)]
    public void Don_toi_thieu_tu_0_tro_len_duoc_chap_nhan(int min)
    {
        // Arrange
        var request = Req(min: min);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(min, created.MinOrder);
        Assert.Single(Vouchers.List());
    }

    [Fact]
    public void Don_toi_thieu_bo_trong_duoc_chap_nhan_va_luu_la_0()
    {
        // Arrange
        var request = Req(min: null);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(0, created.MinOrder);
        Assert.Single(Vouchers.List());
    }

    // ---- Giảm tối đa: không bắt buộc; nếu nhập thì từ 1 đến 10.000.000 ----
    // Các test của nhóm này để đơn tối thiểu trống (hoặc đủ lớn) để không vướng luật "giảm tối đa <= đơn tối thiểu".
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Giam_toi_da_khong_duong_bi_tu_choi(int max)
    {
        // Arrange
        var request = Req(min: null, max: max);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<ArgumentException>(error);
        Assert.Empty(Vouchers.List());
    }

    [Fact]
    public void Giam_toi_da_vuot_10_trieu_bi_tu_choi()
    {
        // Arrange
        var request = Req(min: null, max: 10_000_001);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<ArgumentException>(error);
        Assert.Empty(Vouchers.List());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10_000_000)]
    public void Giam_toi_da_trong_gioi_han_duoc_chap_nhan(int max)
    {
        // Arrange
        var request = Req(min: null, max: max);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(max, created.MaxDiscount);
        Assert.Single(Vouchers.List());
    }

    [Fact]
    public void Giam_toi_da_bo_trong_duoc_chap_nhan()
    {
        // Arrange
        var request = Req(max: null);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Null(created.MaxDiscount);
        Assert.Single(Vouchers.List());
    }

    // ---- Giảm tối đa phải <= đơn tối thiểu, chỉ kiểm khi cả hai đều có giá trị ----
    [Theory]
    [InlineData(100_000, 100_001)]
    [InlineData(100_000, 5_000_000)]
    public void Giam_toi_da_lon_hon_don_toi_thieu_bi_tu_choi(int min, int max)
    {
        // Arrange
        var request = Req(min: min, max: max);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<ArgumentException>(error);
        Assert.Empty(Vouchers.List());
    }

    [Theory]
    [InlineData(100_000, 1)]
    [InlineData(100_000, 50_000)]
    [InlineData(100_000, 100_000)]
    public void Giam_toi_da_nho_hon_hoac_bang_don_toi_thieu_duoc_chap_nhan(int min, int max)
    {
        // Arrange
        var request = Req(min: min, max: max);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(max, created.MaxDiscount);
        Assert.Single(Vouchers.List());
    }

    [Fact]
    public void Bo_trong_don_toi_thieu_thi_khong_so_sanh_voi_giam_toi_da()
    {
        // Arrange
        var request = Req(min: null, max: 50_000);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(50_000, created.MaxDiscount);
        Assert.Single(Vouchers.List());
    }

    [Fact]
    public void Don_toi_thieu_bang_0_van_tinh_la_co_gia_tri_khi_so_sanh()
    {
        // Arrange: quy ước, chỉ null mới là "không có giá trị"
        var request = Req(min: 0, max: 1);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<ArgumentException>(error);
        Assert.Empty(Vouchers.List());
    }

    // ---- Hết hạn: bỏ trống hoặc phải lớn hơn thời điểm hiện tại ----
    [Theory]
    [InlineData(-1)]
    [InlineData(-30)]
    public void Het_han_o_qua_khu_bi_tu_choi(int soNgayLechSoVoiHienTai)
    {
        // Arrange
        var request = Req(exp: Now.AddDays(soNgayLechSoVoiHienTai));

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<ArgumentException>(error);
        Assert.Empty(Vouchers.List());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(365)]
    public void Het_han_o_tuong_lai_duoc_chap_nhan(int soNgayLechSoVoiHienTai)
    {
        // Arrange
        var expiresAt = Now.AddDays(soNgayLechSoVoiHienTai);
        var request = Req(exp: expiresAt);

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(expiresAt, created.ExpiresAt);
        Assert.Single(Vouchers.List());
    }

    // Ranh giới: "phải lớn hơn" thời điểm hiện tại, nên đúng bằng thì bị từ chối.
    [Fact]
    public void Het_han_dung_bang_thoi_diem_hien_tai_bi_tu_choi()
    {
        // Arrange
        var request = Req(exp: Now);

        // Act
        var error = Record.Exception(() => Vouchers.Create(request));

        // Assert
        Assert.IsType<ArgumentException>(error);
        Assert.Empty(Vouchers.List());
    }

    [Fact]
    public void Het_han_sau_thoi_diem_hien_tai_1_giay_duoc_chap_nhan()
    {
        // Arrange
        var request = Req(exp: Now.AddSeconds(1));

        // Act
        var created = Vouchers.Create(request);

        // Assert
        Assert.Equal(Now.AddSeconds(1), created.ExpiresAt);
        Assert.Single(Vouchers.List());
    }

    [Fact]
    public void Het_han_bo_trong_duoc_chap_nhan()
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
