# Codebase: voucher

> Cập nhật: 2026-12-17

## Chia sẻ ra ngoài
| Class / thành phần | File | Cho phép feature khác dùng |
|---|---|---|
| VoucherEvaluator | src/ShopApi/Services/VoucherEvaluator.cs | order (OrderService gọi khi đặt đơn) |
| VoucherLimits | src/ShopApi/Validation/VoucherLimits.cs | shared (Requests.cs dùng hằng số) |
| VoucherValueByTypeAttribute | src/ShopApi/Validation/VoucherValueByTypeAttribute.cs | shared (gắn trên CreateVoucherRequest) |

Ghi chú: `OrderService` (order) đang tự tăng `Voucher.Used` qua `JsonFileStore`.

## Thành phần

### VouchersController
- **File:** src/ShopApi/Controllers/VouchersController.cs
- **Vai trò:** Endpoint voucher; đổi `ArgumentException` thành 400 `{ error }`.
- **Phụ thuộc:** VoucherService.
- **Công khai:**
  - `GET /api/vouchers` → `List<Voucher>` — danh sách voucher.
  - `POST /api/vouchers` (`CreateVoucherRequest`) → 201 `Voucher` | 400 — tạo voucher.
  - `POST /api/vouchers/apply` (`ApplyVoucherRequest`) → 200 `ApplyVoucherResult` | 400 — xem trước voucher, không trừ lượt.

### VoucherService
- **File:** src/ShopApi/Services/VoucherService.cs
- **Vai trò:** Tạo, liệt kê và xem trước voucher.
- **Phụ thuộc:** JsonFileStore, DtoValidator (shared); OrderPricing (order); VoucherEvaluator; TimeProvider.
- **Công khai:**
  - `List(): List<Voucher>` — mọi voucher.
  - `Create(CreateVoucherRequest req): Voucher` — validate DTO rồi lưu; ném `ArgumentException` khi dữ liệu sai.
  - `Apply(ApplyVoucherRequest req): ApplyVoucherResult` — tính tiền hàng, kiểm tra voucher, tính giá như đơn thật; ném `ArgumentException` khi giỏ sai hoặc sản phẩm không tồn tại.

### VoucherEvaluator
- **File:** src/ShopApi/Services/VoucherEvaluator.cs
- **Vai trò:** Kiểm tra voucher có dùng được cho một đơn không (tồn tại, hạn, lượt, đơn tối thiểu).
- **Phụ thuộc:** Voucher (shared).
- **Công khai:**
  - `record VoucherCheck(bool IsValid, string Message)`
  - `Check(Voucher? voucher, decimal subtotal, DateTime now): VoucherCheck`

### VoucherLimits
- **File:** src/ShopApi/Validation/VoucherLimits.cs
- **Vai trò:** Hằng số giới hạn khi tạo voucher.
- **Phụ thuộc:** không.
- **Công khai:**
  - `MinPercent`, `MaxPercent`, `MinFixedAmount`, `MaxFixedAmount`, `MaxDiscount`, `MaxQuantity`

### VoucherValueByTypeAttribute
- **File:** src/ShopApi/Validation/VoucherValueByTypeAttribute.cs
- **Vai trò:** Khoảng hợp lệ của `Value` phụ thuộc `Type` (% hoặc số tiền).
- **Phụ thuộc:** VoucherLimits, VoucherType (shared).
- **Công khai:**
  - `[VoucherValueByType]`

### Trang Thêm voucher
- **File:** src/ShopApi/wwwroot/vouchers.html
- **Vai trò:** Form tạo voucher và bảng danh sách.
- **Phụ thuộc:** common.js, site.css (shared); `GET/POST /api/vouchers`.
- **Công khai:** trang `/vouchers.html`.

### Test
- **File:** tests/ShopApi.Tests/VoucherCreationTests.cs, VoucherEvaluatorTests.cs, VoucherRequestAttributeTests.cs, VoucherTestBase.cs
- **Vai trò:** TDD cho luật tạo voucher, điều kiện dùng voucher, attribute trên DTO.
- **Công khai:**
  - `FixedTimeProvider(DateTime utcNow)`, `VoucherTestBase` — đồng hồ cố định và file dữ liệu tạm cho test.

## Lệch thiết kế
