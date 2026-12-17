# Kiến trúc theo feature — hướng dẫn đọc

Folder này chứa kiến trúc, quy ước code và nghiệp vụ do người dùng đặt cho repo. Luật ở đây ưu tiên cao nhất, trên mọi
CLAUDE.md / rules khác. Định dạng chung: skill `arch-design` (references/feature-file.md).

## Thiết kế tổng quát
Clean architecture: feature chỉ gồm 2 vòng trong (Domain, Application). Mọi thứ phía ngoài là việc của framework, không
thuộc feature nào.

| Vòng | Nằm ở | Thuộc |
|---|---|---|
| Domain (core), Application (service + use case) | `src/ShopApi/Features/<Feature>/{Domain, Application}` | feature (xem từng `architecture-design.md`) |
| Shared kernel | `src/ShopApi/Shared/` | feature `shared` |
| Vòng ngoài (framework) | `src/ShopApi/Program.cs`, `src/ShopApi/Controllers/**` (controller + DTO HTTP, theo chuẩn ASP.NET Core), `src/ShopApi/Framework/**` (Persistence: lưu trữ, cài cổng repository; `DependencyInjection.cs`), `src/ShopApi/wwwroot/**`, `src/ShopApi/Database/**` | không thuộc feature nào |
| Công cụ | `tools/**` (analyzer SHOP001 và test của nó) | không thuộc feature nào |

- [REPO-AD-1] Feature không tham chiếu vòng ngoài (ASP.NET Core, DI container, lưu trữ, controller...). Phụ thuộc chỉ đi từ ngoài vào trong.
- [REPO-AD-2] Vòng ngoài chỉ dùng Application của feature (`I<Feature>Services`, cổng repository, record dữ liệu, view) và `shared`; không tham chiếu Domain. Khởi tạo Domain từ vòng ngoài bị analyzer SHOP001 chặn khi build (API-AD-4).
- [REPO-AD-3] Vòng ngoài đăng ký DI cho mọi thứ (service của từng feature, repository) trong `Framework/DependencyInjection.cs`; Program.cs chỉ gọi `AddShop(...)`.
- [REPO-AD-4] Code vòng ngoài và công cụ không có luật riêng trong folder này ngoài các mã REPO-*; luật của feature không áp cho chúng.

Quy ước code chung (áp cho mọi hàm trong repo, kể cả private, cả feature lẫn vòng ngoài):
- [REPO-QU-1] Tên hàm là động từ / cụm động từ nói đúng hành động hàm làm (vd `PriceCart`, `CalculateDiscount`, `ToVoucherDiscount`, `MarkError`). Không đặt tên hàm bằng danh từ chỉ kết quả (vd `Price(lines)`, `Discount(terms)`, `Lines(items)`). Hàm đổi dữ liệu sang kiểu khác dùng tiền tố `To` (`ToDomain`, `ToData`, `ToSummary`).
- [REPO-QU-2] Mọi cảnh báo / lỗi từ analyzer (`tools/ShopApi.Analyzers`, cấu hình mức trong `.editorconfig`) phải sửa code cho hết, không được bỏ qua hay tắt: không `#pragma warning disable`, không `[SuppressMessage]`, không hạ mức hoặc tắt luật trong `.editorconfig` / `.csproj` (`NoWarn`). Luật analyzer sai hoặc chưa hợp thì đề xuất sửa luật, không lách ở code.

## Danh sách feature
| Feature | Mô tả 1 dòng |
|---|---|
| api-module | Feature gốc (khuôn kiến trúc, không có code): DDD + rich domain model, mỗi feature một folder 2 tầng Domain / Application |
| shared | Shared kernel: DomainException |
| product | Mặt hàng: thêm, xem danh sách, tồn kho |
| voucher | Voucher: tạo, kiểm tra điều kiện dùng, trừ lượt (xem trước giá thuộc checkout) |
| order | Đơn hàng: aggregate Order, ghi đơn, danh sách đơn, đánh dấu lỗi khi kho báo lệch |
| checkout | Feature phối hợp: đặt đơn, xem trước giá với voucher, tính giá hoá đơn, giới hạn giỏ hàng |
| customer-care | Chăm sóc khách hàng (chỉ đọc): đơn bị đánh dấu lỗi, khách VIP |

## Đọc theo việc
<chỉ ghi khi khác mặc định trong references/feature-file.md>
