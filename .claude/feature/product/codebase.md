# Codebase: product

> Cập nhật: 2026-12-17

Namespace `ShopApi.Features.Products.*`, folder `src/ShopApi/Features/Products/`.

## Chia sẻ ra ngoài
| Class / thành phần | File | Cho phép feature khác dùng |
|---|---|---|
| IProductServices.GetStock, IProductServices.DeductStock; ProductStock, StockDeduction | src/ShopApi/Features/Products/Application/ProductServices.cs | checkout |

Vòng ngoài dùng: `IProductServices` (List, Create), `ProductView`; cổng `IProductRepository` + `ProductData` (cài đặt); đăng ký `ProductServices`.

## Thành phần

### Product (aggregate)
- **File:** src/ShopApi/Features/Products/Domain/Product.cs
- **Vai trò:** Mặt hàng; tồn kho chỉ giảm qua `DeductStock`, không âm (PRODUCT-AD-1).
- **Phụ thuộc:** DomainException (shared).
- **Công khai:**
  - `Id`, `Name`, `Price`, `Stock` — chỉ đọc.
  - `Create(int id, string name, decimal price, int stock): Product` — tên rỗng thì ném DomainException.
  - `Restore(int id, string name, decimal price, int stock): Product` — dựng lại từ dữ liệu đã lưu.
  - `DeductStock(int quantity): void` — trừ tồn; quá tồn hoặc ≤ 0 thì ném DomainException.

### IProductServices / ProductServices (service)
- **File:** src/ShopApi/Features/Products/Application/ProductServices.cs
- **Vai trò:** Service của feature (API-QU-6); cài đặt `ProductServices` là internal.
- **Phụ thuộc:** IProductRepository, DomainException (shared).
- **Công khai:**
  - `record ProductStock(int ProductId, string Name, decimal Price, int Stock)`; `record StockDeduction(int ProductId, int Quantity)`
  - `List(): IReadOnlyList<ProductView>` — danh sách mặt hàng kèm tồn.
  - `Create(string name, decimal price, int stock): ProductView` — thêm mặt hàng, tự cấp Id.
  - `GetStock(IEnumerable<int> product_ids): IReadOnlyList<ProductStock>` — chỉ trả mặt hàng có thật (PRODUCT-AD-2).
  - `DeductStock(IEnumerable<StockDeduction> lines): void` — mã không có hoặc quá tồn thì ném DomainException (PRODUCT-AD-2).

### ProductView, ProductData, IProductRepository
- **File:** src/ShopApi/Features/Products/Application/ProductContracts.cs
- **Vai trò:** View trả ra ngoài; cổng lưu trữ bằng record dữ liệu (API-AD-6), feature tự đổi record ↔ aggregate (`ProductMapping`, internal).
- **Công khai:**
  - `record ProductView(int Id, string Name, decimal Price, int Stock)`
  - `record ProductData(int Id, string Name, decimal Price, int Stock)`
  - `IProductRepository`: `GetAll(): IReadOnlyList<ProductData>`, `GetNextId(): int`, `Add(ProductData)`, `Update(IEnumerable<ProductData>)`

## Lệch thiết kế
