# Codebase: shared

> Cập nhật: 2026-12-17

## Chia sẻ ra ngoài
| Class / thành phần | File | Cho phép feature khác dùng |
|---|---|---|
| DomainException | src/ShopApi/Shared/DomainException.cs | tất cả (feature và vòng ngoài) |

## Thành phần

### DomainException
- **File:** src/ShopApi/Shared/DomainException.cs
- **Vai trò:** Lỗi nghiệp vụ do Domain / Application ném; vòng ngoài (controller) đổi thành 400 `{ error }`.
- **Phụ thuộc:** không.
- **Công khai:**
  - `DomainException(string message)`

## Lệch thiết kế
