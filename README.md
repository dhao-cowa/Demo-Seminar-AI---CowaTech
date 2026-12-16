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
| `test-driven-development` | Thêm test theo vòng red → green → refactor | TDD là quy tắc viết code, không phải unit test |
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

Repo có sẵn dữ liệu mặc định ở `src/ShopApi/App_Data/shop.json` (4 mặt hàng mẫu, chưa có voucher và đơn hàng), nên chạy được ngay không cần chuẩn bị gì. Khi dùng app, file này bị ghi đè bằng dữ liệu bạn tạo. Muốn quay về dữ liệu mặc định:

```
git checkout -- src/ShopApi/App_Data/shop.json
```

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

Mỗi vấn đề là một tình huống thường gặp khi phát triển phần mềm, kèm phương pháp xử lý và nhánh minh hoạ tương ứng.

### Vấn đề 1: TDD (nhánh `test-driven-development`)

**Vấn đề.** Hệ thống có nhiều trường hợp nghiệp vụ phát sinh dần theo thời gian, vượt quá khả năng ghi nhớ của người làm. Mỗi lần sửa lỗi, người sửa thường chỉ xử lý đúng trường hợp trước mắt mà không nhớ hết các luồng đã có. Hệ quả là một thay đổi mới có thể làm lỗi cũ xuất hiện lại.

**Giải pháp.** Viết test trước khi sửa code, theo chu trình red → green → refactor. Các test được giữ lại trong dự án và đóng vai trò hàng rào, ngăn những lần sửa sau phá vỡ hành vi đã đúng.

**Ví dụ.** API tự kiểm tra dữ liệu khi tạo voucher theo các quy tắc sau:

| Trường | Quy tắc |
|---|---|
| Mã voucher | Tối thiểu 4 ký tự, chỉ gồm A-Z và 0-9 |
| Giá trị (loại giảm theo %) | Từ 1 đến 100 |
| Giá trị (loại giảm theo số tiền) | Từ 1.000 đến 10.000.000 |
| Số lượt dùng | Không quá 1.000 |
| Giảm tối đa | Không bắt buộc. Nếu nhập thì không quá 10.000.000, và không vượt đơn tối thiểu (khi đơn tối thiểu cũng được nhập) |
| Đơn tối thiểu | Không bắt buộc. Nếu nhập thì phải lớn hơn hoặc bằng 0 |
| Hết hạn | Không bắt buộc. Nếu nhập thì phải sau thời điểm hiện tại |

Lưu ý: bộ quy tắc này khác mục "Quy tắc nghiệp vụ (đề bài)" ở trên (ví dụ trước đây đơn tối thiểu phải lớn hơn 0). Đây là kiểu thay đổi yêu cầu mà bộ test cần bảo vệ.

### Vấn đề 2: BDD (nhánh `bdd-tdd`)

**Vấn đề.** Nhiều quy tắc nghiệp vụ xuất phát từ nhu cầu kinh doanh hoặc từ những đánh đổi đã được chấp nhận, nên chỉ đọc code thì không thấy hết lý do đằng sau. Điều này dẫn đến:

- Người đọc code thấy một đoạn có vẻ thừa hoặc không hợp lý và gỡ bỏ, làm hỏng một quy tắc nghiệp vụ.
- Chất lượng tính năng khi bàn giao không đồng đều.
- Dev và BA hiểu khác nhau về cùng một thuật ngữ chuyên môn (ví dụ thẻ ghi nợ và thẻ tín dụng), dẫn đến làm sai yêu cầu.

**Giải pháp.** Dùng BDD để mô tả các tình huống và kết quả mong đợi bằng ngôn ngữ chung của dev và BA. Các mô tả này là thước đo thống nhất khi nghiệm thu, giúp tránh hiểu sai ý giữa hai bên.

**Ví dụ.** Bốn quy tắc nghiệp vụ:

1. **Giới hạn mua hàng.** Mỗi hoá đơn có tối đa 4 sản phẩm, mỗi sản phẩm mua tối đa 4 cái. Có hai lý do:
   - Hạn chế đầu cơ khi các mặt hàng đang khan hiếm (áp dụng cho số lượng mỗi sản phẩm).
   - Hoá đơn hiện chỉ in được 4 dòng, do giới hạn của các công cụ hỗ trợ xung quanh (áp dụng cho số sản phẩm trong một hoá đơn).
2. **Công thức tính giá hoá đơn.** Tổng thanh toán = tiền hàng + thuế − giảm giá. Trong đó:
   - Tiền hàng (tức tổng tiền chưa giảm giá) = tổng của (đơn giá × số lượng) các mặt hàng trong đơn.
   - Thuế = 10% tổng tiền chưa giảm giá.
   - Giảm giá: nếu là giảm theo %, tính theo % của số tiền đã áp thuế (tiền hàng + thuế).

   Ví dụ: tiền hàng 1.000.000đ, thuế 100.000đ, voucher giảm 10% thì giảm 110.000đ (10% của 1.100.000đ), tổng thanh toán là 990.000đ.
3. **Xử lý đơn khi kho không đủ hàng.** Tình huống này có hai nguyên nhân:
   - Số liệu tồn kho và phần mềm bị lệch nhau.
   - Phần mềm lỗi: lẽ ra phải từ chối đơn vì không đủ hàng nhưng lại xác nhận đã nhận.

   Ở cả hai trường hợp, đơn cần được đánh dấu lỗi và hiện trên màn hình lỗi của bộ phận chăm sóc khách hàng, để bộ phận này liên hệ xử lý riêng với khách.
4. **Khách hàng VIP.** Khách mua liên tục trong 1 tháng, với hơn 10 hoá đơn và tổng số tiền hơn 1 tỷ đồng, được đưa vào diện theo dõi khách VIP để chăm sóc đặc biệt và có chương trình khuyến mãi.

Lưu ý: bốn quy tắc này chưa có trong mục "Quy tắc nghiệp vụ (đề bài)" ở trên (hiện chưa có thuế, chưa có giới hạn 4, chưa có đánh dấu lỗi hay màn hình lỗi, và chưa quản lý khách hàng nên chưa nhận diện được khách VIP).

### Vấn đề 3: SDD (nhánh `bdd-tdd-sdd`)

**Vấn đề.** Agent viết code (vibe coding) không tuân thủ kiến trúc của dự án ngay từ đầu, và dev không dọn dẹp hoặc không review kỹ phần code do agent tạo ra. Vòng lặp xấu diễn ra như sau:

- Agent nhìn thấy các mẫu sai đã có trong code, rồi dùng lại hoặc viết lại y hệt.
- Agent gợi ý các phương án không hợp lý, hoặc tái sử dụng code mà không được kiểm soát.
- Kết quả là sinh ra god class, god function; code ngày càng rối, khó đọc và khó bảo trì.

**Giải pháp.** Dùng SDD: đặt ra các bản thiết kế ngắn gọn và các rule rõ ràng, làm nguồn chuẩn để agent luôn đi đúng hướng.

- Các rule phải kiểm tra được, để phát hiện sai phạm; bao gồm rule bắt code bẩn và rule bắt các hàm dùng không hợp lý.
- Có một nơi đặc tả nghiệp vụ chung (chi tiết từng tình huống đã có ở phần BDD).
- Nơi đặc tả này cũng là chỗ dev review nhanh mức độ tuân thủ kiến trúc của agent, nắm được phần giao tiếp giữa các thành phần và có cái nhìn tổng quan.

**Ví dụ.** Ba kiểu sai phạm mà rule cần chặn:

1. **Validate dữ liệu đầu vào không nhất quán.** Quy ước mặc định là dữ liệu đầu vào được kiểm tra thông qua DTO (Data Transfer Object). Nếu về sau có trường hợp gọi vào bằng một hàm không đi qua DTO, hoặc nới rộng quy tắc của DTO mà không kiểm tra hết các nơi dùng bên trong, thì sửa một tính năng có thể phát sinh rất nhiều lỗi.
2. **Truy vấn dữ liệu tuỳ ý.** Agent viết code không theo quy tắc, nên các bảng được truy vấn ở khắp nơi mà không có rào cản. Khi cần sửa một trường hoặc một điều kiện, phải sửa rất nhiều chỗ, và việc đó lại gây ra thêm lỗi. Cuối cùng không ai dám sửa.
3. **Thiếu thống nhất giữa các thành phần.** Mỗi thành phần tự validate và tự dựng rào cản để vá lỗi của riêng mình, dẫn đến trùng lặp code và khó bảo trì.

Lưu ý: nhánh `main` đã có sẵn các dấu hiệu tương tự (ví dụ logic tính giảm giá chép ở hai nơi, mỗi service tự đọc và ghi file dữ liệu), và repo hiện chưa có bộ thiết kế nào trong `.claude/feature/`. Các skill `arch-*` trong `.claude/` là công cụ để soạn thiết kế, giúp agent code theo thiết kế và rà soát sai phạm.

### Vấn đề 4: Module sâu, kiến trúc codebase (nhánh `deep-module`)

**Vấn đề.** Khi nghiệp vụ phát triển và tính năng mới liên tục được thêm vào, code phình to rất nhanh nếu không được quy hoạch. Các biểu hiện thường gặp:

- Các rule không được đặt đúng chỗ nên bị lặp code.
- Phạm vi không rõ ràng: luồng nào cũng có thể sửa dữ liệu, không có rào cản. Nếu có rào cản thì cũng bị lặp ở nhiều nơi.
- Hàm và class không rõ mục đích, nên không ai dám dùng lại, hoặc dùng lại sai ý.
- Sửa một tính năng có thể làm hỏng hàng loạt tính năng khác.
- Giá trị bị truyền sai nhưng lỗi nằm ẩn, đến khi một luồng ít gặp chạy trên production mới bị phát hiện.
- Khó đổi công cụ, framework hay công nghệ vì code bị gắn chặt vào một công nghệ cụ thể. Ví dụ không chuyển được database vì database mới không hỗ trợ các công cụ của database cũ.

**Giải pháp.** Xây dựng kiến trúc rõ ràng, mỗi thành phần có phạm vi và vai trò riêng, và tách nghiệp vụ khỏi công nghệ, công cụ.

**Ví dụ.** Các hướng kiến trúc và nguyên tắc thiết kế có thể dùng:

| Nhóm | Hướng áp dụng |
|---|---|
| Kiến trúc tổng thể | Clean Architecture; N-tier (Layered); MVC; Event-Driven Design |
| Mô hình hoá nghiệp vụ | Domain-Driven Design (DDD); Rich Domain Model |
| Nguyên tắc viết code | Lập trình hướng đối tượng (OOP); Design Pattern (GoF); Clean Code |

Lưu ý: nhánh `main` đang ở dạng ngược lại (module nông). Các đối tượng như `Voucher`, `Order` cho gán mọi trường từ bên ngoài, luật nghiệp vụ nằm rải ở các service, và mọi service đều đọc ghi thẳng file dữ liệu nên khó đổi sang công nghệ lưu trữ khác.