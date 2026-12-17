# Kiến trúc: order

> Trạng thái: NHÁP
> Mô tả: Đơn hàng: đặt đơn (có hoặc không có voucher), giới hạn giỏ hàng, tính giá hoá đơn (tiền hàng, thuế, giảm giá, tổng thanh toán), đánh dấu lỗi khi kho không đủ hàng.
> Mã: ORDER
> Kế thừa: api-module

## Phạm vi
- src/ShopApi/Controllers/OrdersController.cs
- src/ShopApi/Services/OrderService.cs
- src/ShopApi/Services/OrderPricing.cs
- src/ShopApi/Validation/CartLimitsAttribute.cs
- src/ShopApi/wwwroot/index.html
- tests/ShopApi.Tests/OrderPricingTests.cs
- tests/ShopApi.Tests/CartLimitsTests.cs

## Kiến trúc
<chỉ ghi phần bổ sung / ghi đè so với api-module (nêu mã bị đè)>
- [ORDER-AD-1] <luật kiến trúc>

## Quy ước code
- [ORDER-QU-1] <quy ước, giới hạn ghi thẳng trong dòng>

## Chờ chốt
- [ ] Q1. <câu hỏi> — ảnh hưởng: <mã luật / thành phần>
