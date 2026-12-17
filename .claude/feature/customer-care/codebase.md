# Codebase: customer-care

> Cập nhật: 2026-12-17

Namespace `ShopApi.Features.CustomerCare.*`, folder `src/ShopApi/Features/CustomerCare/`.

## Chia sẻ ra ngoài
| Class / thành phần | File | Cho phép feature khác dùng |
|---|---|---|

Không feature nào gọi vào customer-care. Vòng ngoài dùng: `ICustomerCareServices`, `VipCustomerView`; đăng ký `CustomerCareServices`.

## Thành phần

### VipRules, OrderSummary, VipCustomer
- **File:** src/ShopApi/Features/CustomerCare/Domain/VipRules.cs
- **Vai trò:** Luật VIP tính trên dữ liệu đơn đọc được, không ghi (CARE-AD-2).
- **Công khai:**
  - `record OrderSummary(string CustomerName, decimal Total, DateTime CreatedAt, bool IsReceived)`
  - `record VipCustomer(string CustomerName, int OrderCount, decimal TotalAmount)`
  - `MinOrderCountExclusive`, `MinTotalExclusive`, `WindowDays`
  - `Find(IEnumerable<OrderSummary> orders, DateTime now): IReadOnlyList<VipCustomer>`

### ICustomerCareServices / CustomerCareServices (service)
- **File:** src/ShopApi/Features/CustomerCare/Application/CustomerCareServices.cs
- **Vai trò:** Service của feature (API-QU-6), cài đặt `CustomerCareServices` là internal. Đơn lỗi; khách VIP tại thời điểm hiện tại (CARE-AD-1).
- **Phụ thuộc:** IOrderServices.GetErrorOrders / GetCreatedBetween, OrderView (order); TimeProvider. Khách VIP đọc đơn trong `VipRules.WindowDays` ngày gần nhất.
- **Công khai:**
  - `record VipCustomerView(string CustomerName, int OrderCount, decimal TotalAmount)`
  - `GetErrorOrders(): IReadOnlyList<OrderView>`
  - `GetVipCustomers(): IReadOnlyList<VipCustomerView>`

### Test
- **File:** tests/ShopApi.Tests/VipRulesTests.cs
- **Vai trò:** TDD cho luật VIP.

## Lệch thiết kế
