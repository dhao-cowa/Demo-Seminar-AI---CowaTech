# Codebase: product

> Cập nhật: 2026-12-17

## Chia sẻ ra ngoài
| Class / thành phần | File | Cho phép feature khác dùng |
|---|---|---|

Không có code ngoài feature gọi vào. Ghi chú: `OrderService` (order) đang tự trừ `Product.Stock` qua `JsonFileStore`.

## Thành phần

### ProductsController
- **File:** src/ShopApi/Controllers/ProductsController.cs
- **Vai trò:** Endpoint mặt hàng; đổi `ArgumentException` thành 400 `{ error }`.
- **Phụ thuộc:** ProductService.
- **Công khai:**
  - `GET /api/products` → `List<Product>` — danh sách mặt hàng kèm tồn.
  - `POST /api/products` (`CreateProductRequest`) → 201 `Product` | 400 — thêm mặt hàng.

### ProductService
- **File:** src/ShopApi/Services/ProductService.cs
- **Vai trò:** Thêm và liệt kê mặt hàng.
- **Phụ thuộc:** JsonFileStore (shared).
- **Công khai:**
  - `List(): List<Product>` — mọi mặt hàng.
  - `Create(CreateProductRequest req): Product` — thêm mặt hàng, tự cấp Id; ném `ArgumentException` khi thiếu tên.

### Trang Thêm hàng
- **File:** src/ShopApi/wwwroot/products.html
- **Vai trò:** Form thêm mặt hàng và bảng danh sách.
- **Phụ thuộc:** common.js, site.css (shared); `GET/POST /api/products`.
- **Công khai:** trang `/products.html`.

## Lệch thiết kế
