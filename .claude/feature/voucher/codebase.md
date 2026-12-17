# Codebase: voucher

> Cập nhật: 2026-12-17

Namespace `ShopApi.Features.Vouchers.*`, folder `src/ShopApi/Features/Vouchers/`.

## Chia sẻ ra ngoài
| Class / thành phần | File | Cho phép feature khác dùng |
|---|---|---|
| IVoucherServices.CheckUsable, IVoucherServices.Redeem; VoucherUsability, VoucherTerms, DiscountKind | src/ShopApi/Features/Vouchers/Application/VoucherServices.cs | checkout |

Vòng ngoài dùng: `IVoucherServices` (List, Create), `VoucherView`; cổng `IVoucherRepository` + `VoucherData` (cài đặt); đăng ký `VoucherServices`.

## Thành phần

### Voucher (aggregate), VoucherType, VoucherLimits, VoucherUsabilityCheck
- **File:** src/ShopApi/Features/Vouchers/Domain/Voucher.cs
- **Vai trò:** Luật tạo (mã, loại, giá trị theo loại, đơn tối thiểu, giảm tối đa, lượt, hết hạn) và luật dùng (hạn, lượt, đơn tối thiểu); trừ lượt (VOUCHER-AD-1).
- **Phụ thuộc:** DomainException (shared).
- **Công khai:**
  - `enum VoucherType { Percent, Fixed }`; `VoucherLimits` — hằng số giới hạn khi tạo.
  - `Code`, `Type`, `Value`, `MinOrder`, `MaxDiscount`, `Quantity`, `Used`, `ExpiresAt` — chỉ đọc.
  - `Create(code, string type_name, value, min_order?, max_discount?, quantity, expires_at?, DateTime now): Voucher` — type_name là "Percent" hoặc "Fixed"; sai luật tạo (kể cả loại) thì ném DomainException; đơn tối thiểu bỏ trống lưu là 0.
  - `Restore(code, type, value, min_order, max_discount?, quantity, used, expires_at?): Voucher`
  - `CheckUsable(decimal subtotal, DateTime now): VoucherUsabilityCheck` — `record VoucherUsabilityCheck(bool IsUsable, string Message)`.
  - `Redeem(): void` — trừ một lượt; hết lượt thì ném DomainException.

### IVoucherServices / VoucherServices (service)
- **File:** src/ShopApi/Features/Vouchers/Application/VoucherServices.cs
- **Vai trò:** Service của feature (API-QU-6); cài đặt `VoucherServices` là internal. Voucher không tính giá (VOUCHER-AD-2).
- **Phụ thuộc:** IVoucherRepository, DomainException (shared), TimeProvider.
- **Công khai:**
  - `enum DiscountKind { Percent, Fixed }`
  - `record VoucherTerms(string Code, DiscountKind Kind, decimal Value, decimal? MaxDiscount)`
  - `record VoucherUsability(bool IsUsable, string Message, VoucherTerms? Terms)`
  - `List(): IReadOnlyList<VoucherView>`
  - `Create(string code, string type, decimal value, decimal? min_order, decimal? max_discount, int quantity, DateTime? expires_at): VoucherView` — chuyển tiếp sang `Voucher.Create`.
  - `CheckUsable(string? code, decimal subtotal, DateTime now): VoucherUsability` — mã không có thì "Mã không tồn tại".
  - `Redeem(string code): void`

### VoucherView, VoucherData, IVoucherRepository
- **File:** src/ShopApi/Features/Vouchers/Application/VoucherContracts.cs
- **Vai trò:** View trả ra ngoài; cổng lưu trữ bằng record dữ liệu (API-AD-6), feature tự đổi record ↔ aggregate (`VoucherMapping`, internal).
- **Công khai:**
  - `record VoucherView(Code, Type, Value, MinOrder, MaxDiscount, Quantity, Used, ExpiresAt)` — Type dạng chuỗi.
  - `record VoucherData(Code, Type, Value, MinOrder, MaxDiscount, Quantity, Used, ExpiresAt)` — Type dạng chuỗi.
  - `IVoucherRepository`: `GetAll(): IReadOnlyList<VoucherData>`, `Find(code): VoucherData?`, `Add(VoucherData)`, `Update(VoucherData)`

### Test
- **File:** tests/ShopApi.Tests/VoucherCreationTests.cs, VoucherEvaluatorTests.cs, VoucherTestBase.cs
- **Vai trò:** TDD cho luật tạo và luật dùng qua `IVoucherServices`, dữ liệu trong bộ nhớ.
- **Công khai:** `FixedTimeProvider(DateTime utcNow)`, `InMemoryVoucherRepository(params VoucherData[])`, `VoucherTestBase`.

## Lệch thiết kế
