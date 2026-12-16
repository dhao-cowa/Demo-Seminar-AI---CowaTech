# Demo Seminar AI — CowaTech

Project minh hoạ cho seminar "Phát triển phần mềm với AI agent: giới hạn của công cụ, vai trò của kiến thức và kỹ năng".

## Bài toán

Một shop nhỏ (trang HTML + ASP.NET Core 9 Web API dùng Controller), dữ liệu lưu trong **một file JSON** ở backend (`src/ShopApi/App_Data/shop.json`).

Ba tính năng:

1. **Mua hàng** (màn hình chính `/`): danh sách mặt hàng kèm ô số lượng, nhập tên khách, nhập mã voucher, tạo đơn.
   Có thêm trang **Thêm hàng** (`/products.html`): nhập tên, giá và **số lượng tồn**. Màn hình chính hiện số còn lại, mỗi lần mua trừ tồn. Lần chạy đầu tạo sẵn 4 mặt hàng mẫu.
2. **Thêm voucher** (trang `/vouchers.html`): mã, loại (giảm theo % hoặc giảm số tiền), giá trị, đơn tối thiểu, giảm tối đa (cho loại %), số lượt dùng, ngày hết hạn.
3. **Áp dụng voucher**: nhập mã vào giỏ hàng để xem giảm bao nhiêu, và áp dụng khi mua (mỗi lần mua trừ một lượt dùng).

## Quy tắc nghiệp vụ (đề bài)

Đây là hành vi **đúng theo đề bài**. Nhánh `main` cố ý chưa làm đúng hết (xem mục "Điểm yếu cố ý" bên dưới).

**Mặt hàng**
- Có tên (không rỗng), giá và số lượng tồn.
- Mua hàng thì trừ tồn đúng số lượng đã mua.

**Voucher** (khi tạo)
- Mã không rỗng và không trùng với voucher khác.
- Loại **giảm theo %**: giá trị từ 1 đến 100. Loại **giảm số tiền**: giá trị là số tiền giảm.
- Đơn tối thiểu phải lớn hơn 0.
- Giảm tối đa (chỉ cho loại %) là tuỳ chọn; nếu nhập thì phải lớn hơn 0; bỏ trống nghĩa là không giới hạn.
- Số lượt dùng, và ngày hết hạn (tuỳ chọn, bỏ trống là không hết hạn).

**Voucher hợp lệ để áp dụng khi cùng lúc thoả**
1. Mã tồn tại.
2. Chưa hết hạn.
3. Còn lượt dùng (đã dùng < số lượt).
4. Tạm tính của đơn ≥ đơn tối thiểu.

**Cách tính tiền**
- Tạm tính = tổng (đơn giá × số lượng) của các mặt hàng.
- Giảm theo %: tạm tính × % ; nếu có giảm tối đa thì không vượt quá mức đó.
- Giảm số tiền: đúng số tiền của voucher.
- Tiền giảm không vượt quá tạm tính (tổng đơn không âm).
- Tổng = tạm tính − tiền giảm.

**Mua hàng**
- Đơn phải có ít nhất một mặt hàng; số lượng mua > 0 và không vượt tồn.
- Mỗi đơn dùng tối đa một voucher. Nếu nhập mã không hợp lệ thì báo lỗi, không tạo đơn.
- Mua thành công thì trừ một lượt dùng của voucher.

## API

| Method | Đường dẫn | Mô tả |
|---|---|---|
| GET | `/api/products` | Danh sách mặt hàng (kèm tồn) |
| POST | `/api/products` | Thêm mặt hàng `{ name, price, stock }` |
| GET | `/api/vouchers` | Danh sách voucher |
| POST | `/api/vouchers` | Thêm voucher `{ code, type, value, minOrder, maxDiscount, quantity, expiresAt }` |
| POST | `/api/vouchers/apply` | Áp dụng thử voucher lên giỏ `{ code, items:[{productId, quantity}] }`, không trừ lượt |
| GET | `/api/orders` | Danh sách đơn đã mua |
| POST | `/api/orders` | Mua hàng `{ customerName, items:[{productId, quantity}], voucherCode }` |

`type` của voucher là `Percent` hoặc `Fixed`. Lỗi dữ liệu trả về 400 kèm `{ "error": "..." }`.

## Các nhánh (đi theo thứ tự, mỗi nhánh tách từ nhánh trước)

| Nhánh | Nội dung | Ý trong seminar |
|---|---|---|
| `main` | Bài toán gốc, **chưa có test**, module "nông" (mọi trường `public set`, luật nằm rải ở các service) | Code viết nhanh, chưa kiểm chứng |
| `tdd` | Thêm test theo vòng red → green → refactor | TDD là quy tắc viết code, không phải unit test |
| `bdd-tdd` | Thêm BDD (Gherkin) cho luồng nghiệp vụ qua API, TDD cho logic hệ thống | BDD thống nhất kết quả nghiệm thu trước khi làm |
| `bdd-tdd-sdd` | Thêm spec, ngôn ngữ chung, `CLAUDE.md`, hook feedback loop | SDD + feedback loop cho agent |
| `deep-module` | Refactor thành module sâu (`private set`, luật nằm trong chính đối tượng) | Code dễ kiểm thử, module sâu vs nông |

## Skill và agent cho Claude Code (`.claude/`)

Dùng bằng cách gõ `/<tên skill>` trong Claude Code mở tại thư mục repo.

| Skill | Dùng để |
|---|---|
| `/arch-design` | Soạn và sửa thiết kế, quy ước code, thuật ngữ trong `.claude/feature/` |
| `/arch-init` | Dựng feature từ code đã có (`codebase.md`, `business.md`) |
| `/arch-follow` | Code theo thiết kế đã chốt (nạp trước khi viết hoặc sửa code) |
| `/arch-check` | Rà code so với thiết kế bằng agent độc lập `arch-checker` (`.claude/agents/`) |
| `/c-bdd-tdd` | Nhận một yêu cầu, chọn BDD hoặc TDD, dừng một lần để duyệt thiết kế, rồi làm red → green → refactor |
| `/grill-me` | Agent hỏi dồn về kế hoạch cho đến khi hai bên hiểu như nhau (gọi skill `grilling`) |

`grill-me` và `grilling` lấy từ https://github.com/mattpocock/skills (giấy phép MIT, © Matt Pocock), giữ nguyên nội dung.
Các skill `arch-*` và agent `arch-checker` chép từ bộ cá nhân, chỉ đổi đường dẫn `~/.claude/skills/arch-design/` thành `.claude/skills/arch-design/` để chạy được trong repo.
`c-bdd-tdd` đọc cách chạy test của project từ `CLAUDE.md` của repo, nên cần có `CLAUDE.md` mô tả hạ tầng test trước khi dùng.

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

## Bộ vấn đề (xếp từ dễ đến khó)

Mỗi vấn đề là một tình huống phát sinh khi phát triển phần mềm, kèm phương pháp dùng để giải quyết và nhánh tương ứng.

### Vấn đề 1: TDD (nhánh `tdd`)

**Vấn đề.** Khi có quá nhiều trường hợp phát sinh mà người làm không quản hết được, mỗi lần sửa lỗi chỉ sửa đúng trường hợp đang cần. Lần sau quên mất luồng cũ nên sửa lại bị dính lỗi cũ.

**Giải pháp.** Viết test trước khi sửa code, theo vòng lặp red → green → refactor. Các test này được giữ lại để chặn những lần sửa khác làm phát sinh lại lỗi cũ.

**Ví dụ.** API tự kiểm tra dữ liệu khi tạo voucher:

| Trường | Quy tắc |
|---|---|
| Mã voucher | Ít nhất 4 ký tự, chỉ gồm A-Z và 0-9 |
| Giá trị, loại giảm theo % | Từ 1 đến 100 |
| Giá trị, loại giảm theo số tiền | Từ 1.000 đến 10.000.000 |
| Số lượt dùng | Tối đa 1.000 |
| Giảm tối đa | Tối đa 10.000.000; không bắt buộc; nếu có giá trị thì phải nhỏ hơn hoặc bằng đơn tối thiểu (khi đơn tối thiểu cũng có giá trị) |
| Đơn tối thiểu | Lớn hơn hoặc bằng 0; không bắt buộc |
| Hết hạn | Được bỏ trống; nếu nhập thì phải lớn hơn ngày hiện tại |

Lưu ý: bộ quy tắc này khác với mục "Quy tắc nghiệp vụ (đề bài)" ở trên (ví dụ đơn tối thiểu trước đây phải lớn hơn 0). Đây chính là kiểu thay đổi yêu cầu mà test phải bảo vệ.

### Vấn đề 2: BDD (nhánh `bdd-tdd`)

**Vấn đề.** Các quy tắc nghiệp vụ theo nhu cầu, hoặc do chấp nhận đánh đổi, không phải lúc nào cũng mô tả rõ được trong code. Hệ quả:

- Đọc một đoạn code, thấy có dòng thừa hoặc không hợp lý, tưởng nên loại bỏ. Loại bỏ xong thì gây lỗi.
- Chất lượng tính năng bàn giao kém.
- Dev hiểu sai yêu cầu nghiệp vụ do khác biệt về từ ngữ chuyên môn (ví dụ thẻ ghi nợ và thẻ tín dụng).

**Giải pháp.** Dùng BDD mô tả các trường hợp và kết quả mong đợi, để thống nhất chất lượng bàn giao và tránh hiểu sai ý giữa dev và BA.

**Ví dụ.** Ba quy tắc nghiệp vụ:

1. **Giới hạn mua.** Mỗi hoá đơn chỉ được mua tối đa 4 sản phẩm, mỗi sản phẩm tối đa 4 cái. Lý do: các mặt hàng đang khan hiếm, cần tránh đầu cơ.
2. **Công thức tính giá hoá đơn.** `(tổng của (mặt hàng × số lượng tương ứng) × thuế 10%) − giảm giá`.
3. **Đặt hàng khi kho không đủ.** Có hai tình huống:
   - Khách đặt hàng nhưng kho không đủ hàng (thông tin giữa kho và phần mềm bị lệch).
   - Phần mềm có lỗi: đúng ra không được nhận đơn vì không đủ hàng nhưng vẫn xác nhận đã nhận.

   Cả hai trường hợp đều phải đánh dấu lỗi, để bên chăm sóc khách hàng liên hệ riêng thông qua màn hình lỗi của họ.

Lưu ý: ba quy tắc này chưa có trong mục "Quy tắc nghiệp vụ (đề bài)" ở trên (hiện chưa có thuế, chưa có giới hạn 4, chưa có đánh dấu lỗi và màn hình lỗi).