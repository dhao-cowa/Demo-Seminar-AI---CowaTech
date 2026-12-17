# Kiến trúc: voucher

> Trạng thái: NHÁP
> Mô tả: Voucher: tạo voucher theo bộ luật dữ liệu, kiểm tra voucher có dùng được cho một giỏ hàng không, xem trước số tiền giảm trên giỏ hàng.
> Mã: VOUCHER
> Kế thừa: api-module

## Phạm vi
- src/ShopApi/Controllers/VouchersController.cs
- src/ShopApi/Services/VoucherService.cs
- src/ShopApi/Services/VoucherEvaluator.cs
- src/ShopApi/Validation/VoucherLimits.cs
- src/ShopApi/Validation/VoucherValueByTypeAttribute.cs
- src/ShopApi/wwwroot/vouchers.html
- tests/ShopApi.Tests/VoucherCreationTests.cs
- tests/ShopApi.Tests/VoucherEvaluatorTests.cs
- tests/ShopApi.Tests/VoucherRequestAttributeTests.cs
- tests/ShopApi.Tests/VoucherTestBase.cs

## Kiến trúc
<chỉ ghi phần bổ sung / ghi đè so với api-module (nêu mã bị đè)>
- [VOUCHER-AD-1] <luật kiến trúc>

## Quy ước code
- [VOUCHER-QU-1] <quy ước, giới hạn ghi thẳng trong dòng>

## Chờ chốt
- [ ] Q1. <câu hỏi> — ảnh hưởng: <mã luật / thành phần>
