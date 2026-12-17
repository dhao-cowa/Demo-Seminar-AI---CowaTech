# Kiến trúc: product

> Trạng thái: NHÁP
> Mô tả: Mặt hàng: thêm mặt hàng (tên, giá, số lượng tồn) và xem danh sách kèm tồn kho.
> Mã: PRODUCT
> Kế thừa: api-module

## Phạm vi
- src/ShopApi/Features/Products/**

## Kiến trúc
- [PRODUCT-AD-1] Aggregate Product giữ tồn kho; trừ tồn qua method của Product, không cho tồn âm.
- [PRODUCT-AD-2] `IProductServices` cho checkout đọc giá + tồn (`GetStock`) và trừ tồn (`DeductStock`).

## Quy ước code
- [PRODUCT-QU-1] <quy ước, giới hạn ghi thẳng trong dòng>

## Chờ chốt
