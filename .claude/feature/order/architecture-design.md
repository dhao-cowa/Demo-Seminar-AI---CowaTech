# Kiến trúc: order

> Trạng thái: NHÁP
> Mô tả: Đơn hàng: aggregate Order (trạng thái được nhận / bị đánh dấu lỗi), ghi đơn theo kết quả checkout đưa sang, danh sách đơn, đánh dấu lỗi một đơn đã nhận khi kho báo lệch. Đặt đơn và tính giá thuộc checkout.
> Mã: ORDER
> Kế thừa: api-module

## Phạm vi
- src/ShopApi/Features/Orders/**
- tests/ShopApi.Tests/OrderTests.cs

## Kiến trúc
- [ORDER-AD-1] Aggregate Order: tạo đơn, đánh dấu lỗi (thiếu hàng lúc đặt hoặc kho báo lệch) qua method của Order.
- [ORDER-AD-2] `IOrderServices.Record` cho checkout: tạo Order đã nhận hoặc đã đánh dấu lỗi từ kết quả checkout đưa sang.
- [ORDER-AD-3] Đánh dấu lỗi một đơn đã nhận khi kho báo lệch là use case `IOrderServices.ReportError`; vòng ngoài giữ endpoint `POST /api/orders/{id}/report-error`.
- [ORDER-AD-4] `IOrderServices` cho customer-care đọc đơn: đơn lỗi (`GetErrorOrders`), đơn trong khoảng thời gian (`GetCreatedBetween`).

## Quy ước code
- [ORDER-QU-1] <quy ước, giới hạn ghi thẳng trong dòng>

## Chờ chốt
