using System.Text.Json;
using Reqnroll;

namespace ShopApi.Behavior.StepDefinitions;

/// Hàm phụ dùng chung cho các lớp step definition.
internal static class StepHelpers
{
    /// Đọc số tiền viết theo kiểu Việt Nam: "1.000.000" thành 1000000.
    public static decimal Money(string text) => decimal.Parse(text.Replace(".", ""));

    /// Ô bảng để trống nghĩa là "không nhập": trả về null.
    public static decimal? OptionalMoney(string cell)
        => string.IsNullOrWhiteSpace(cell) ? null : Money(cell);

    public static int? OptionalInt(string cell)
        => string.IsNullOrWhiteSpace(cell) ? null : int.Parse(cell);

    /// Đọc bảng giỏ hàng (cột: Mặt hàng, Số lượng).
    public static IEnumerable<(string Product, int Quantity)> Lines(DataTable table)
        => table.Rows.Select(row => (Product: row["Mặt hàng"], Quantity: int.Parse(row["Số lượng"])));

    /// Tên trường JSON của từng khoản tiền trong phản hồi (đơn hàng hoặc kết quả xem trước voucher).
    public static string AmountProperty(string label) => label switch
    {
        "tiền hàng" or "Tiền hàng" => "subtotal",
        "thuế" or "Thuế" => "tax",
        "giảm giá" or "Giảm giá" => "discount",
        "tổng thanh toán" or "Tổng thanh toán" => "total",
        _ => throw new ArgumentException($"Không biết khoản tiền '{label}'")
    };

    /// So một khoản tiền trong phản hồi với giá trị mong đợi, báo rõ khoản nào sai.
    public static void AssertAmount(JsonElement response, string label, decimal expected)
    {
        var property = AmountProperty(label);

        Assert.True(response.TryGetProperty(property, out var actual), $"Phản hồi không có trường '{property}': {response}");
        Assert.True(expected == actual.GetDecimal(), $"{label}: mong đợi {expected:N0} nhưng là {actual.GetDecimal():N0}");
    }
}
