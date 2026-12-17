# Codebase: shared

> Cập nhật: 2026-12-17

## Chia sẻ ra ngoài
| Class / thành phần | File | Cho phép feature khác dùng |
|---|---|---|
| JsonFileStore | src/ShopApi/Data/JsonFileStore.cs | product, voucher, order, customer-care (đang inject trực tiếp) |
| Product, Voucher, VoucherType, Order, OrderItem, OrderStatus, ShopData | src/ShopApi/Models/Models.cs | tất cả |
| CreateProductRequest, CartLine, CreateVoucherRequest, ApplyVoucherRequest, CreateOrderRequest, ReportOrderErrorRequest, ApplyVoucherResult | src/ShopApi/Models/Requests.cs | tất cả |
| DtoValidator | src/ShopApi/Validation/DtoValidator.cs | voucher, order |
| FutureDateAttribute, NotGreaterThanAttribute | src/ShopApi/Validation/ | tất cả (hiện chỉ Requests.cs dùng) |
| common.js, site.css | src/ShopApi/wwwroot/ | mọi trang HTML |

## Thành phần

### Program (khởi động app)
- **File:** src/ShopApi/Program.cs
- **Vai trò:** Cấu hình JSON (enum dạng chuỗi), chuẩn hoá lỗi validate thành `{ error }`, đăng ký DI, tạo dữ liệu mẫu lần chạy đầu, phục vụ file tĩnh.
- **Phụ thuộc:** JsonFileStore; ProductService (product), VoucherService (voucher), OrderService (order), CareService (customer-care) — chỉ đăng ký DI.
- **Công khai:**
  - Cấu hình `DataFile` — đường dẫn file dữ liệu (mặc định `App_Data/shop.json`).
  - `TimeProvider` singleton — đồng hồ hệ thống, test thay bằng đồng hồ giả.
  - `partial class Program` — để test dùng `WebApplicationFactory<Program>`.

### JsonFileStore
- **File:** src/ShopApi/Data/JsonFileStore.cs
- **Vai trò:** Đọc / ghi toàn bộ dữ liệu (mặt hàng, voucher, đơn) trong một file JSON.
- **Phụ thuộc:** ShopData.
- **Công khai:**
  - `JsonFileStore(string path)` — tạo với đường dẫn file.
  - `Exists: bool` — file dữ liệu đã tồn tại chưa.
  - `Load(): ShopData` — đọc toàn bộ dữ liệu.
  - `Save(ShopData data): void` — ghi đè toàn bộ dữ liệu.

### Entity (Models.cs)
- **File:** src/ShopApi/Models/Models.cs
- **Vai trò:** Dữ liệu lưu trữ; mọi thuộc tính `public get; set;`.
- **Phụ thuộc:** không.
- **Công khai:**
  - `Product { Id, Name, Price, Stock }`
  - `VoucherType { Percent, Fixed }`
  - `Voucher { Code, Type, Value, MinOrder, MaxDiscount, Quantity, Used, ExpiresAt }`
  - `OrderItem { ProductId, Name, UnitPrice, Quantity }`
  - `Order { Id, CustomerName, Items, VoucherCode, Subtotal, Tax, Discount, Total, CreatedAt, Status, ErrorReason }`
  - `OrderStatus { Received, Error }`
  - `ShopData { Products, Vouchers, Orders }` — toàn bộ nội dung file JSON.

### DTO (Requests.cs)
- **File:** src/ShopApi/Models/Requests.cs
- **Vai trò:** Dữ liệu đầu vào của API (class, thuộc tính `init`, gắn attribute validate) và kết quả xem trước voucher.
- **Phụ thuộc:** FutureDateAttribute, NotGreaterThanAttribute; VoucherLimits, VoucherValueByTypeAttribute (voucher); CartLimitsAttribute (order).
- **Công khai:**
  - `CreateProductRequest { Name, Price, Stock }` — không gắn attribute.
  - `CartLine { ProductId, Quantity }`
  - `CreateVoucherRequest { Code, Type, Value, MinOrder, MaxDiscount, Quantity, ExpiresAt }`
  - `ApplyVoucherRequest { Code, Items }` — `Items` gắn `[CartLimits]`.
  - `CreateOrderRequest { CustomerName, Items, VoucherCode }` — `Items` gắn `[CartLimits]`.
  - `ReportOrderErrorRequest { Reason }`
  - `record ApplyVoucherResult(Valid, Message, Subtotal, Tax, Discount, Total)`

### DtoValidator
- **File:** src/ShopApi/Validation/DtoValidator.cs
- **Vai trò:** Chạy attribute validate của DTO ở tầng service, cấp đồng hồ cho attribute cần thời gian hiện tại.
- **Phụ thuộc:** TimeProvider.
- **Công khai:**
  - `Validate(object dto, TimeProvider clock): IReadOnlyList<ValidationResult>` — trả danh sách lỗi.
  - `ValidateOrThrow(object dto, TimeProvider clock): void` — ném `ArgumentException` với lỗi đầu tiên.

### FutureDateAttribute
- **File:** src/ShopApi/Validation/FutureDateAttribute.cs
- **Vai trò:** Ngày (nếu có) phải sau thời điểm hiện tại, lấy từ `TimeProvider`.
- **Phụ thuộc:** TimeProvider.
- **Công khai:**
  - `[FutureDate]`

### NotGreaterThanAttribute
- **File:** src/ShopApi/Validation/NotGreaterThanAttribute.cs
- **Vai trò:** Giá trị (nếu có) không lớn hơn một thuộc tính khác (nếu có).
- **Phụ thuộc:** không.
- **Công khai:**
  - `[NotGreaterThan(string otherProperty)]`

### Tiện ích giao diện
- **File:** src/ShopApi/wwwroot/common.js, src/ShopApi/wwwroot/site.css
- **Vai trò:** Hàm gọi API và hiển thị dùng chung cho các trang HTML; style chung.
- **Phụ thuộc:** không.
- **Công khai:**
  - `$(id)`, `fmt(n)` — lấy element, định dạng tiền.
  - `call(url, method, body)` — gọi API, ném lỗi với nội dung `error`.
  - `setMsg(id, text, ok)`, `renderNav(active)` — hiện thông báo, vẽ thanh điều hướng.

## Lệch thiết kế
