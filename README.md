# Demo Seminar AI — CowaTech

Project minh hoạ cho seminar "Phát triển phần mềm với AI agent: giới hạn của công cụ, vai trò của kiến thức và kỹ năng".

## Bài toán

Một shop nhỏ (trang HTML + ASP.NET Core 9 Web API dùng Controller), dữ liệu lưu trong **một file JSON** ở backend (`src/ShopApi/App_Data/shop.json`).

Ba tính năng:

1. **Mua hàng** (màn hình chính `/`): danh sách mặt hàng kèm ô số lượng, nhập tên khách, nhập mã voucher, tạo đơn.
   Có thêm trang **Thêm hàng** (`/products.html`): nhập tên, giá và **số lượng tồn**. Màn hình chính hiện số còn lại, mỗi lần mua trừ tồn. Lần chạy đầu tạo sẵn 4 mặt hàng mẫu.
2. **Thêm voucher** (trang `/vouchers.html`): mã, loại (giảm theo % hoặc giảm số tiền), giá trị, đơn tối thiểu, giảm tối đa (cho loại %), số lượt dùng, ngày hết hạn.
3. **Áp dụng voucher**: nhập mã vào giỏ hàng để xem giảm bao nhiêu, và áp dụng khi mua (mỗi lần mua trừ một lượt dùng).

## Các nhánh (đi theo thứ tự, mỗi nhánh tách từ nhánh trước)

| Nhánh | Nội dung | Ý trong seminar |
|---|---|---|
| `main` | Bài toán gốc, **chưa có test**, module "nông" (mọi trường `public set`, luật nằm rải ở các service) | Code viết nhanh, chưa kiểm chứng |
| `tdd` | Thêm test theo vòng red → green → refactor | TDD là quy tắc viết code, không phải unit test |
| `bdd-tdd` | Thêm BDD (Gherkin) cho luồng nghiệp vụ qua API, TDD cho logic hệ thống | BDD thống nhất kết quả nghiệm thu trước khi làm |
| `bdd-tdd-sdd` | Thêm spec, ngôn ngữ chung, `CLAUDE.md`, hook feedback loop | SDD + feedback loop cho agent |
| `deep-module` | Refactor thành module sâu (`private set`, luật nằm trong chính đối tượng) | Code dễ kiểm thử, module sâu vs nông |

## Chạy

```
dotnet run --project src/ShopApi
```

Mở địa chỉ in ra ở console. Muốn đổi nơi lưu file: đặt cấu hình `DataFile`.

## Điểm yếu cố ý của nhánh `main`

Logic tính giảm giá bị chép ở hai nơi (`VoucherService.Apply` và `OrderService.Create`) và hai nơi kiểm tra không giống nhau.
Đây là chất liệu cho các nhánh sau:

- Mua hàng không kiểm tra hết hạn của voucher, trong khi áp dụng thử thì có.
- Voucher giảm số tiền có thể lớn hơn tiền hàng, làm tổng đơn âm.
- Mã voucher phân biệt hoa/thường; tạo trùng mã được.
- Có kiểm tra khi tạo voucher: % giảm từ 1 đến 100, đơn tối thiểu > 0, giảm tối đa (nếu nhập) > 0. Chưa kiểm tra: số tiền giảm của loại cố định, số lượt dùng, ngày hết hạn trong quá khứ.
- Mua hàng với mã sai thì lặng lẽ bỏ qua, không báo lỗi.
- Đơn không có sản phẩm, số lượng ≤ 0, sản phẩm không tồn tại vẫn được chấp nhận.
- Thêm hàng với giá âm, số lượng âm hoặc tên trùng vẫn được chấp nhận.
- Mua vượt số lượng tồn vẫn được (backend không kiểm tra, chỉ ô nhập trên trang giới hạn max), tồn kho thành số âm.
