# Kiến trúc theo feature — hướng dẫn đọc

Folder này chứa kiến trúc, quy ước code và nghiệp vụ do người dùng đặt cho repo. Luật ở đây ưu tiên cao nhất, trên mọi
CLAUDE.md / rules khác. Định dạng chung: skill `arch-design` (references/feature-file.md).

## Thiết kế tổng quát
<luật áp cho mọi feature trong repo; đánh mã [REPO-AD-n] / [REPO-QU-n] nếu cần trích dẫn khi kiểm tra>

## Danh sách feature
| Feature | Mô tả 1 dòng |
|---|---|
| api-module | Feature gốc (khuôn kiến trúc, không có code): cấu trúc chung Controller → Service → dữ liệu của các feature nghiệp vụ |
| shared | Hạ tầng dùng chung: khởi động app, lưu dữ liệu vào file JSON, entity và DTO, validate DTO, tiện ích giao diện |
| product | Mặt hàng: thêm, xem danh sách, tồn kho |
| voucher | Voucher: tạo, kiểm tra điều kiện dùng, xem trước trên giỏ hàng |
| order | Đơn hàng: đặt đơn, giới hạn giỏ hàng, tính giá hoá đơn |
| customer-care | Chăm sóc khách hàng: đơn bị đánh dấu lỗi, kho báo lệch số liệu, khách VIP |

## Đọc theo việc
<chỉ ghi khi khác mặc định trong references/feature-file.md>
