# Codebase: order

> Cập nhật: 2026-12-17

Namespace `ShopApi.Features.Orders.*`, folder `src/ShopApi/Features/Orders/`.

## Chia sẻ ra ngoài
| Class / thành phần | File | Cho phép feature khác dùng |
|---|---|---|
| IOrderServices.Record; OrderRecord, OrderLineRecord | src/ShopApi/Features/Orders/Application/OrderServices.cs | checkout |
| IOrderServices.GetErrorOrders, IOrderServices.GetCreatedBetween | src/ShopApi/Features/Orders/Application/OrderServices.cs | customer-care |
| OrderView, OrderItemView | src/ShopApi/Features/Orders/Application/OrderContracts.cs | checkout, customer-care |

Vòng ngoài dùng: `IOrderServices` (List, ReportError), `OrderView`; cổng `IOrderRepository` + `OrderData`, `OrderItemData` (cài đặt); đăng ký `OrderServices`.

## Thành phần

### Order (aggregate), OrderItem, OrderStatus
- **File:** src/ShopApi/Features/Orders/Domain/Order.cs
- **Vai trò:** Đơn hàng; trạng thái chỉ đổi qua `MarkError` (ORDER-AD-1).
- **Phụ thuộc:** DomainException (shared).
- **Công khai:**
  - `enum OrderStatus { Received, Error }`; `record OrderItem(int ProductId, string Name, decimal UnitPrice, int Quantity)`
  - `Id`, `CustomerName`, `Items`, `VoucherCode`, `Subtotal`, `Tax`, `Discount`, `Total`, `CreatedAt`, `Status`, `ErrorReason` — chỉ đọc.
  - `Create(customer_name, items, voucher_code?, subtotal, tax, discount, total, created_at): Order` — tên khách trống thì ném DomainException.
  - `Restore(...)`: Order — dựng lại từ dữ liệu đã lưu.
  - `MarkError(string reason): void` — đơn đã lỗi hoặc lý do trống thì ném DomainException.

### IOrderServices / OrderServices (service)
- **File:** src/ShopApi/Features/Orders/Application/OrderServices.cs
- **Vai trò:** Service của feature (API-QU-6); cài đặt `OrderServices` là internal.
- **Phụ thuộc:** IOrderRepository.
- **Công khai:**
  - `record OrderLineRecord(ProductId, Name, UnitPrice, Quantity)`
  - `record OrderRecord(CustomerName, Items, VoucherCode, Subtotal, Tax, Discount, Total, CreatedAt, ErrorReason)` — ErrorReason khác null thì đơn bị đánh dấu lỗi khi ghi.
  - `List(): IReadOnlyList<OrderView>` — mới nhất trước.
  - `ReportError(Guid order_id, string reason): OrderView?` — null khi không có đơn (ORDER-AD-3).
  - `Record(OrderRecord record): OrderView` (ORDER-AD-2)
  - `GetErrorOrders(): IReadOnlyList<OrderView>` — mới nhất trước (ORDER-AD-4).
  - `GetCreatedBetween(DateTime from, DateTime to): IReadOnlyList<OrderView>` — tính cả hai đầu (ORDER-AD-4).

### OrderView, OrderData, IOrderRepository
- **File:** src/ShopApi/Features/Orders/Application/OrderContracts.cs
- **Vai trò:** View trả ra ngoài; cổng lưu trữ bằng record dữ liệu (API-AD-6), feature tự đổi record ↔ aggregate (`OrderMapping`, internal).
- **Công khai:**
  - `record OrderItemView(ProductId, Name, UnitPrice, Quantity)`
  - `record OrderView(Id, CustomerName, Items, VoucherCode, Subtotal, Tax, Discount, Total, CreatedAt, Status, ErrorReason)` — Status dạng chuỗi.
  - `record OrderItemData(ProductId, Name, UnitPrice, Quantity)`; `record OrderData(...)` — cùng các trường như OrderView, Status dạng chuỗi.
  - `IOrderRepository`: `GetAll(): IReadOnlyList<OrderData>`, `Find(Guid): OrderData?`, `Add(OrderData)`, `Update(OrderData)`

### Test
- **File:** tests/ShopApi.Tests/OrderTests.cs
- **Vai trò:** TDD cho tên khách bắt buộc khi tạo Order.

## Lệch thiết kế
