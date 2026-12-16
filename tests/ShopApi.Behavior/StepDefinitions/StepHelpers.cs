using Reqnroll;

namespace ShopApi.Behavior.StepDefinitions;

/// Hàm phụ dùng chung cho các lớp step definition.
internal static class StepHelpers
{
    /// Đọc số tiền viết theo kiểu Việt Nam: "1.000.000" thành 1000000.
    public static decimal Money(string text) => decimal.Parse(text.Replace(".", ""));

    /// Đọc bảng giỏ hàng (cột: Mặt hàng, Số lượng).
    public static IEnumerable<(string Product, int Quantity)> Lines(DataTable table)
        => table.Rows.Select(r => (r["Mặt hàng"], int.Parse(r["Số lượng"])));
}
