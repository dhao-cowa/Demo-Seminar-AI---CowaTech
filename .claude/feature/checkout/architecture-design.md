# Kiến trúc: checkout

> Trạng thái: NHÁP
> Mô tả: Feature phối hợp (API-AD-5): đặt đơn và xem trước giá với voucher. Phối hợp product (giá, tồn), voucher (điều kiện dùng, lượt), order (ghi đơn); tính giá hoá đơn và giới hạn giỏ hàng. Không có aggregate riêng.
> Mã: CHECKOUT
> Kế thừa: api-module

## Phạm vi
- src/ShopApi/Features/Checkout/**
- tests/ShopApi.Tests/OrderPricingTests.cs
- tests/ShopApi.Tests/CartLimitsTests.cs

## Kiến trúc
- [CHECKOUT-AD-1] Luật đặt đơn và tính giá nằm trong Domain của checkout dưới dạng thuần: nhận số liệu (giỏ hàng, giá và tồn, thông tin voucher, thời điểm), trả quyết định (giá, đơn được nhận hay lỗi, cần trừ tồn / lượt gì).
- [CHECKOUT-AD-2] `CheckoutServices` đọc số liệu và thực hiện quyết định chỉ qua service của feature khác: `IProductServices` (product), `IVoucherServices` (voucher), `IOrderServices` (order).
- [CHECKOUT-AD-3] Không có repository: checkout không lưu dữ liệu của riêng mình.
- [CHECKOUT-AD-4] Đặt đơn và xem trước giá là use case `ICheckoutServices.PlaceOrder`, `ICheckoutServices.PreviewPrice`; vòng ngoài giữ URL cũ `POST /api/orders`, `POST /api/vouchers/apply` để không đổi giao diện và BDD.

## Quy ước code
- [CHECKOUT-QU-1] <quy ước, giới hạn ghi thẳng trong dòng>

## Chờ chốt
