using ShopApi.Models;

namespace ShopApi.Tests;

// Lưới an toàn: khoá các luật voucher đang đúng ở nhánh main trước khi sửa tiếp.
public class VoucherCreationTests : VoucherTestBase
{
    [Fact]
    public void Voucher_hop_le_duoc_tao()
        => AssertAccepted(Req());

    [Fact]
    public void Ma_rong_bi_tu_choi()
        => AssertRejected(Req(code: ""));

    // ---- Giảm theo %: giá trị từ 1 đến 100 ----
    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    [InlineData(-5)]
    public void Giam_theo_phan_tram_ngoai_1_den_100_bi_tu_choi(int value)
        => AssertRejected(Req(type: VoucherType.Percent, value: value));

    [Theory]
    [InlineData(1)]
    [InlineData(50)]
    [InlineData(100)]
    public void Giam_theo_phan_tram_trong_1_den_100_duoc_chap_nhan(int value)
        => AssertAccepted(Req(type: VoucherType.Percent, value: value));

    // ---- Giảm số tiền: giá trị từ 1.000 đến 10.000.000 ----
    [Theory]
    [InlineData(-1000)]
    [InlineData(0)]
    [InlineData(999)]
    [InlineData(10_000_001)]
    public void Giam_so_tien_ngoai_1000_den_10_trieu_bi_tu_choi(int value)
        => AssertRejected(Req(type: VoucherType.Fixed, value: value));

    [Theory]
    [InlineData(1_000)]
    [InlineData(500_000)]
    [InlineData(10_000_000)]
    public void Giam_so_tien_trong_1000_den_10_trieu_duoc_chap_nhan(int value)
        => AssertAccepted(Req(type: VoucherType.Fixed, value: value));

    // ---- Số lượt dùng: từ 1 đến 1.000 ----
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1_001)]
    public void So_luot_dung_ngoai_1_den_1000_bi_tu_choi(int qty)
        => AssertRejected(Req(qty: qty));

    [Theory]
    [InlineData(1)]
    [InlineData(1_000)]
    public void So_luot_dung_trong_1_den_1000_duoc_chap_nhan(int qty)
        => AssertAccepted(Req(qty: qty));

    // ---- Giảm tối đa: > 0 và không vượt 10.000.000 ----
    [Fact]
    public void Giam_toi_da_vuot_10_trieu_bi_tu_choi()
        => AssertRejected(Req(max: 10_000_001));

    [Theory]
    [InlineData(1)]
    [InlineData(10_000_000)]
    public void Giam_toi_da_trong_gioi_han_duoc_chap_nhan(int max)
        => AssertAccepted(Req(min: 10_000_000, max: max)); // min đủ lớn để không vướng luật max <= min

    // ---- Giảm tối đa phải <= đơn tối thiểu, chỉ kiểm khi cả hai đều có giá trị ----
    [Theory]
    [InlineData(100_001)]
    [InlineData(5_000_000)]
    public void Giam_toi_da_lon_hon_don_toi_thieu_bi_tu_choi(int max)
        => AssertRejected(Req(min: 100_000, max: max));

    [Theory]
    [InlineData(1)]
    [InlineData(50_000)]
    [InlineData(100_000)]
    public void Giam_toi_da_nho_hon_hoac_bang_don_toi_thieu_duoc_chap_nhan(int max)
        => AssertAccepted(Req(min: 100_000, max: max));

    [Fact]
    public void Bo_trong_don_toi_thieu_thi_khong_so_sanh_voi_giam_toi_da()
        => AssertAccepted(Req(min: null, max: 50_000));

    [Fact]
    public void Don_toi_thieu_bang_0_van_tinh_la_co_gia_tri_khi_so_sanh()
        => AssertRejected(Req(min: 0, max: 1)); // quy ước: chỉ null mới là "không có giá trị"

    // ---- Mã voucher: ít nhất 4 ký tự, chỉ gồm A-Z và 0-9 ----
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
        => AssertRejected(Req(code: code));

    [Theory]
    [InlineData("ABCD")]
    [InlineData("1234")]
    [InlineData("GIAM10")]
    [InlineData("SALE2026")]
    public void Ma_hop_le_duoc_chap_nhan(string code)
        => AssertAccepted(Req(code: code));

    // ---- Hết hạn: bỏ trống hoặc phải lớn hơn thời điểm hiện tại ----
    [Fact]
    public void Het_han_o_qua_khu_bi_tu_choi()
        => AssertRejected(Req(exp: Now.AddDays(-1)));

    [Fact]
    public void Het_han_o_tuong_lai_duoc_chap_nhan()
        => AssertAccepted(Req(exp: Now.AddDays(1)));

    // Ranh giới: "phải lớn hơn" thời điểm hiện tại, nên đúng bằng thì bị từ chối.
    [Fact]
    public void Het_han_dung_bang_thoi_diem_hien_tai_bi_tu_choi()
        => AssertRejected(Req(exp: Now));

    [Fact]
    public void Het_han_sau_thoi_diem_hien_tai_1_giay_duoc_chap_nhan()
        => AssertAccepted(Req(exp: Now.AddSeconds(1)));

    [Fact]
    public void Het_han_bo_trong_duoc_chap_nhan()
        => AssertAccepted(Req(exp: null));

    // ---- Đơn tối thiểu: không bắt buộc, nếu nhập thì >= 0 ----
    // YÊU CẦU ĐÃ ĐỔI: trước đây phải > 0 (0 bị từ chối), nay 0 hợp lệ.
    [Theory]
    [InlineData(-1)]
    [InlineData(-5)]
    public void Don_toi_thieu_am_bi_tu_choi(int min)
        => AssertRejected(Req(min: min));

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(100_000)]
    public void Don_toi_thieu_tu_0_tro_len_duoc_chap_nhan(int min)
        => AssertAccepted(Req(min: min));

    [Fact]
    public void Don_toi_thieu_bo_trong_duoc_chap_nhan_va_luu_la_0()
    {
        var created = Vouchers.Create(Req(min: null));

        Assert.Equal(0, created.MinOrder);
    }

    // ---- Giảm tối đa (nếu nhập) phải > 0, bỏ trống là không giới hạn ----
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Giam_toi_da_khong_duong_bi_tu_choi(int max)
        => AssertRejected(Req(max: max));

    [Fact]
    public void Giam_toi_da_bo_trong_duoc_chap_nhan()
        => AssertAccepted(Req(max: null));
}
