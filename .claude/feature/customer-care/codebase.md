# Codebase: customer-care

> Cập nhật: 2026-12-17

## Chia sẻ ra ngoài
| Class / thành phần | File | Cho phép feature khác dùng |
|---|---|---|
| CareService.ReportError | src/ShopApi/Services/CareService.cs | order (OrdersController, endpoint report-error) |

## Thành phần

### CareController
- **File:** src/ShopApi/Controllers/CareController.cs
- **Vai trò:** Endpoint màn hình chăm sóc khách hàng.
- **Phụ thuộc:** CareService.
- **Công khai:**
  - `GET /api/care/error-orders` → `List<Order>` — đơn bị đánh dấu lỗi.
  - `GET /api/care/vip-customers` → `IReadOnlyList<VipCustomer>` — khách VIP.

### CareService
- **File:** src/ShopApi/Services/CareService.cs
- **Vai trò:** Đọc đơn lỗi, tính khách VIP, đánh dấu lỗi một đơn đã nhận.
- **Phụ thuộc:** JsonFileStore (shared), VipRules, TimeProvider. Đọc và sửa trực tiếp `Order`.
- **Công khai:**
  - `ErrorOrders(): List<Order>` — đơn có `Status = Error`.
  - `VipCustomers(): IReadOnlyList<VipCustomer>` — khách VIP tại thời điểm hiện tại.
  - `ReportError(Guid orderId, string reason): Order?` — đánh dấu lỗi; null khi không tìm thấy đơn.

### VipRules
- **File:** src/ShopApi/Services/VipRules.cs
- **Vai trò:** Luật xét khách VIP từ danh sách đơn.
- **Phụ thuộc:** Order, OrderStatus (shared).
- **Công khai:**
  - `record VipCustomer(string CustomerName, int OrderCount, decimal TotalAmount)`
  - `MinOrderCountExclusive`, `MinTotalExclusive`, `WindowDays`
  - `Find(IEnumerable<Order> orders, DateTime now): IReadOnlyList<VipCustomer>`

### Trang Chăm sóc khách hàng
- **File:** src/ShopApi/wwwroot/care.html
- **Vai trò:** Bảng đơn lỗi và bảng khách VIP.
- **Phụ thuộc:** common.js, site.css (shared); `/api/care/*`.
- **Công khai:** trang `/care.html`.

### Test
- **File:** tests/ShopApi.Tests/VipRulesTests.cs
- **Vai trò:** TDD cho luật VIP.

## Lệch thiết kế
