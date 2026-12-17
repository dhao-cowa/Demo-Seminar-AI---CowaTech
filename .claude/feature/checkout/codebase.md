# Codebase: checkout

> Cập nhật: 2026-12-17

Namespace `ShopApi.Features.Checkout.*`, folder `src/ShopApi/Features/Checkout/`.

## Chia sẻ ra ngoài
| Class / thành phần | File | Cho phép feature khác dùng |
|---|---|---|

Không feature nào gọi vào checkout. Vòng ngoài dùng: `ICheckoutServices`, `PricePreview`; đăng ký `CheckoutServices`.

## Thành phần

### Cart, CartLine
- **File:** src/ShopApi/Features/Checkout/Domain/Cart.cs
- **Vai trò:** Giỏ hàng hợp lệ (ít nhất 1 sản phẩm, tối đa số sản phẩm, số cái mỗi sản phẩm, không trùng dòng).
- **Phụ thuộc:** DomainException (shared).
- **Công khai:**
  - `record CartLine(int ProductId, int Quantity)`
  - `MaxProducts`, `MaxQuantityPerProduct`
  - `Lines: IReadOnlyList<CartLine>`
  - `Create(IEnumerable<CartLine>? lines): Cart` — sai giới hạn thì ném DomainException.

### Pricing, PriceBreakdown, VoucherDiscount, DiscountType
- **File:** src/ShopApi/Features/Checkout/Domain/Pricing.cs
- **Vai trò:** Tính tiền hàng, thuế, giảm giá, tổng thanh toán (thuần).
- **Công khai:**
  - `enum DiscountType { Percent, Fixed }`; `record VoucherDiscount(DiscountType Type, decimal Value, decimal? MaxDiscount)`
  - `record PriceBreakdown(Subtotal, Tax, Discount, Total)`
  - `TaxRate`; `Calculate(decimal subtotal, VoucherDiscount? voucher): PriceBreakdown`

### PricedCart, ProductSnapshot, PricedLine, CheckoutDecision
- **File:** src/ShopApi/Features/Checkout/Domain/PricedCart.cs
- **Vai trò:** Luật đặt đơn thuần (CHECKOUT-AD-1): gắn giá / tồn vào giỏ, tính giá, quyết định đơn được nhận hay lỗi (thiếu hàng).
- **Phụ thuộc:** Cart, Pricing, DomainException (shared).
- **Công khai:**
  - `record ProductSnapshot(ProductId, Name, Price, Stock)`; `record PricedLine(ProductSnapshot Product, int Quantity)`
  - `record CheckoutDecision(PriceBreakdown Price, IReadOnlyList<PricedLine> Lines, string? ErrorReason, IReadOnlyList<CartLine> StockToDeduct, bool ShouldRedeemVoucher)` — `IsReceived`; đơn lỗi thì `StockToDeduct` rỗng, `ShouldRedeemVoucher = false`.
  - `PricedCart.Create(Cart cart, IEnumerable<ProductSnapshot> products): PricedCart` — sản phẩm không có thì ném DomainException.
  - `Lines: IReadOnlyList<PricedLine>`, `Subtotal`, `CalculatePrice(VoucherDiscount?): PriceBreakdown`, `Decide(VoucherDiscount?): CheckoutDecision`

### ICheckoutServices / CheckoutServices (service)
- **File:** src/ShopApi/Features/Checkout/Application/CheckoutServices.cs
- **Vai trò:** Service của feature (API-QU-6), cài đặt `CheckoutServices` là internal. Đặt đơn: giỏ → giá / tồn → voucher → quyết định → ghi đơn → (được nhận) trừ tồn, trừ lượt. Xem trước giá với voucher, không trừ lượt (CHECKOUT-AD-2, AD-4).
- **Phụ thuộc:** IProductServices.GetStock / DeductStock (product), IVoucherServices.CheckUsable / Redeem (voucher), IOrderServices.Record (order), DomainException (shared), TimeProvider.
- **Công khai:**
  - `record PricePreview(bool IsValid, string Message, decimal Subtotal, decimal Tax, decimal Discount, decimal Total)`
  - `PlaceOrder(string customer_name, IEnumerable<(int ProductId, int Quantity)> lines, string? voucher_code): OrderView`
  - `PreviewPrice(string? voucher_code, IEnumerable<(int ProductId, int Quantity)> lines): PricePreview`

### Test
- **File:** tests/ShopApi.Tests/OrderPricingTests.cs, tests/ShopApi.Tests/CartLimitsTests.cs
- **Vai trò:** TDD cho cách tính giá và giới hạn giỏ hàng.

## Lệch thiết kế
