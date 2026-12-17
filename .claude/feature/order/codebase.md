# Codebase: order

> Cập nhật: 2026-12-17

## Chia sẻ ra ngoài
| Class / thành phần | File | Cho phép feature khác dùng |
|---|---|---|
| OrderPricing, PriceBreakdown | src/ShopApi/Services/OrderPricing.cs | voucher (VoucherService.Apply xem trước giá) |
| CartLimitsAttribute | src/ShopApi/Validation/CartLimitsAttribute.cs | shared (gắn trên ApplyVoucherRequest, CreateOrderRequest) |

## Thành phần

### OrdersController
- **File:** src/ShopApi/Controllers/OrdersController.cs
- **Vai trò:** Endpoint đơn hàng; đổi `ArgumentException` thành 400 `{ error }`.
- **Phụ thuộc:** OrderService; CareService (customer-care) cho endpoint báo lỗi.
- **Công khai:**
  - `GET /api/orders` → `List<Order>` — đơn mới nhất trước.
  - `POST /api/orders` (`CreateOrderRequest`) → 201 `Order` | 400 — đặt đơn; kho không đủ hàng vẫn 201 với `status = Error`.
  - `POST /api/orders/{id}/report-error` (`ReportOrderErrorRequest`) → 200 `Order` | 404 | 400 — kho báo lệch, đánh dấu lỗi một đơn (gọi `CareService.ReportError`).

### OrderService
- **File:** src/ShopApi/Services/OrderService.cs
- **Vai trò:** Đặt đơn: validate, tìm sản phẩm, kiểm tra voucher, tính giá, trừ tồn và lượt voucher hoặc đánh dấu lỗi khi thiếu hàng.
- **Phụ thuộc:** JsonFileStore, DtoValidator (shared); VoucherEvaluator (voucher); OrderPricing; TimeProvider. Ghi trực tiếp `Product.Stock` và `Voucher.Used`.
- **Công khai:**
  - `List(): List<Order>` — đơn sắp xếp mới nhất trước.
  - `Create(CreateOrderRequest req): Order` — ném `ArgumentException` khi dữ liệu sai, voucher không dùng được hoặc sản phẩm không tồn tại.

### OrderPricing
- **File:** src/ShopApi/Services/OrderPricing.cs
- **Vai trò:** Tính tiền hàng, thuế, giảm giá, tổng thanh toán.
- **Phụ thuộc:** Voucher (shared).
- **Công khai:**
  - `record PriceBreakdown(decimal Subtotal, decimal Tax, decimal Discount, decimal Total)`
  - `TaxRate` — thuế suất.
  - `Calculate(decimal subtotal, Voucher? voucher): PriceBreakdown`

### CartLimitsAttribute
- **File:** src/ShopApi/Validation/CartLimitsAttribute.cs
- **Vai trò:** Giới hạn giỏ hàng: có sản phẩm, tối đa số sản phẩm, số cái mỗi sản phẩm, không trùng dòng.
- **Phụ thuộc:** CartLine (shared).
- **Công khai:**
  - `[CartLimits]`
  - `MaxProducts`, `MaxQuantityPerProduct`

### Trang Mua hàng
- **File:** src/ShopApi/wwwroot/index.html
- **Vai trò:** Danh sách mặt hàng, giỏ hàng, xem trước voucher, đặt đơn, danh sách đơn.
- **Phụ thuộc:** common.js, site.css (shared); `/api/products` (product), `/api/vouchers/apply` (voucher), `/api/orders`.
- **Công khai:** trang `/`.

### Test
- **File:** tests/ShopApi.Tests/OrderPricingTests.cs, tests/ShopApi.Tests/CartLimitsTests.cs
- **Vai trò:** TDD cho cách tính giá và giới hạn giỏ hàng (kể cả tên khách bắt buộc).

## Lệch thiết kế
