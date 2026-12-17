# Kiến trúc: customer-care

> Trạng thái: NHÁP
> Mô tả: Chăm sóc khách hàng (chỉ đọc): danh sách đơn bị đánh dấu lỗi, danh sách khách VIP. Đánh dấu lỗi khi kho báo lệch thuộc order.
> Mã: CARE
> Kế thừa: api-module

## Phạm vi
- src/ShopApi/Features/CustomerCare/**
- tests/ShopApi.Tests/VipRulesTests.cs

## Kiến trúc
- [CARE-AD-1] Chỉ đọc: danh sách đơn lỗi và khách VIP lấy qua `IOrderServices` (order), không có repository riêng.
- [CARE-AD-2] Luật VIP nằm trong Domain của customer-care (tính trên dữ liệu đọc được), không ghi dữ liệu.

## Quy ước code
- [CARE-QU-1] <quy ước, giới hạn ghi thẳng trong dòng>

## Chờ chốt
