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

    // ---- Đơn tối thiểu: hiện phải > 0 ----
    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Don_toi_thieu_khong_duong_bi_tu_choi(int min)
        => AssertRejected(Req(min: min));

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
