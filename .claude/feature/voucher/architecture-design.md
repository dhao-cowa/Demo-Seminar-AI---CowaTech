# Kiến trúc: voucher

> Trạng thái: NHÁP
> Mô tả: Voucher: tạo voucher theo bộ luật dữ liệu, kiểm tra voucher có dùng được cho một đơn không, trừ lượt khi đơn được nhận. Xem trước giá thuộc checkout.
> Mã: VOUCHER
> Kế thừa: api-module

## Phạm vi
- src/ShopApi/Features/Vouchers/**
- tests/ShopApi.Tests/VoucherCreationTests.cs
- tests/ShopApi.Tests/VoucherEvaluatorTests.cs
- tests/ShopApi.Tests/VoucherTestBase.cs

## Kiến trúc
- [VOUCHER-AD-1] Aggregate Voucher giữ luật tạo (các giới hạn) và luật dùng (hạn, lượt, đơn tối thiểu); trừ lượt qua method của Voucher.
- [VOUCHER-AD-2] `IVoucherServices` cho checkout kiểm voucher dùng được không (`CheckUsable`) và trừ lượt (`Redeem`). Voucher không tính giá.

## Quy ước code
- [VOUCHER-QU-1] <quy ước, giới hạn ghi thẳng trong dòng>

## Chờ chốt
