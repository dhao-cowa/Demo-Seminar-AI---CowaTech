# Demo Seminar AI — CowaTech

Project minh hoạ cho seminar "Phát triển phần mềm với AI agent: giới hạn của công cụ, vai trò của kiến thức và kỹ năng".

## Bài toán

Một shop nhỏ (trang HTML + ASP.NET Core 9 Web API dùng Controller), dữ liệu lưu trong **một file JSON** ở backend (`src/ShopApi/Database/shop.json`).

Ba tính năng:

1. **Mua hàng** (màn hình chính `/`): danh sách mặt hàng kèm ô số lượng, nhập tên khách, nhập mã voucher, tạo đơn.
   Có thêm trang **Thêm hàng** (`/products.html`): nhập tên, giá và **số lượng tồn**. Màn hình chính hiện số còn lại, mỗi lần mua trừ tồn. Lần chạy đầu tạo sẵn 4 mặt hàng mẫu.
2. **Thêm voucher** (trang `/vouchers.html`): mã, loại (giảm theo % hoặc giảm số tiền), giá trị, đơn tối thiểu, giảm tối đa (cho loại %), số lượt dùng, ngày hết hạn.
3. **Áp dụng voucher**: nhập mã vào giỏ hàng để xem giảm bao nhiêu, và áp dụng khi mua (mỗi lần mua trừ một lượt dùng).

## Quy tắc nghiệp vụ (đề bài)

Đây là hành vi theo đề bài, đã được cài đặt ở nhánh `behavior-driven-development`. Nhánh `main` cố ý chưa làm đúng hết (xem mục "Điểm yếu cố ý" bên dưới). Đặc tả chi tiết từng tình huống nằm trong `tests/ShopApi.Behavior/Features/`.

**Mặt hàng**
- Có tên (không rỗng), giá và số lượng tồn.

**Voucher (khi tạo)**
- Mã tối thiểu 4 ký tự, chỉ gồm A-Z và 0-9.
- Loại **giảm theo %**: giá trị từ 1 đến 100. Loại **giảm số tiền**: giá trị từ 1.000 đến 10.000.000.
- Số lượt dùng từ 1 đến 1.000.
- Đơn tối thiểu không bắt buộc, nếu nhập thì ≥ 0.
- Giảm tối đa không bắt buộc; nếu nhập thì > 0, không quá 10.000.000, và không vượt đơn tối thiểu (khi đơn tối thiểu cũng được nhập).
- Hết hạn không bắt buộc; nếu nhập thì phải sau thời điểm hiện tại.

**Voucher dùng được cho một đơn khi cùng lúc thoả**
1. Mã tồn tại.
2. Chưa hết hạn (thời điểm hết hạn đúng bằng hiện tại là đã hết hạn).
3. Còn lượt dùng (đã dùng < số lượt).
4. Tiền hàng (chưa thuế) ≥ đơn tối thiểu.

**Giới hạn mua hàng** (mỗi hoá đơn)
- Có ít nhất một sản phẩm và tối đa 4 sản phẩm khác nhau (hoá đơn chỉ in được 4 dòng).
- Mỗi sản phẩm mua từ 1 đến 4 cái (các mặt hàng khan hiếm, chống đầu cơ). Cùng một sản phẩm không được tách thành nhiều dòng.

**Cách tính tiền**: tổng thanh toán = tiền hàng + thuế − giảm giá.
- Tiền hàng = tổng của (đơn giá × số lượng), tức tổng tiền chưa giảm giá.
- Thuế = 10% tiền hàng, làm tròn đến đồng (0,5 làm tròn lên).
- Giảm theo %: tính trên số tiền đã áp thuế (tiền hàng + thuế), làm tròn đến đồng, không vượt giảm tối đa nếu có.
- Giảm theo số tiền: đúng số tiền của voucher.
- Giảm giá không vượt quá số tiền đã áp thuế, nên tổng thanh toán không âm.

**Mua hàng**
- Tên khách bắt buộc; sản phẩm phải tồn tại; mỗi đơn dùng tối đa một voucher.
- Dữ liệu sai hoặc voucher không dùng được thì báo lỗi (400), không tạo đơn.
- Đủ hàng: trừ tồn kho và trừ một lượt dùng của voucher.
- **Kho không đủ hàng**: đơn vẫn được ghi nhận nhưng đánh dấu lỗi (`status = Error`, kèm lý do), không trừ tồn, không dùng lượt voucher, và hiện trên màn hình **Chăm sóc khách hàng** để bộ phận này liên hệ riêng với khách.
- Kho báo số liệu thực tế lệch với phần mềm: đánh dấu lỗi một đơn đã nhận qua `POST /api/orders/{id}/report-error`.

**Khách VIP** (màn hình Chăm sóc khách hàng): trong 30 ngày gần nhất có hơn 10 hoá đơn và tổng tiền hơn 1 tỷ đồng.

**Quy ước tôi đã chọn, cần BA xác nhận** (mỗi quy ước đều có tình huống hoặc test ghi lại, đổi quy ước thì sửa đúng chỗ đó):
- Đơn tối thiểu của voucher so với tiền hàng chưa thuế (chưa phải số tiền đã gồm thuế).
- Kho không đủ hàng thì ghi nhận đơn ở trạng thái lỗi, không từ chối đơn. Đơn đã đánh dấu lỗi không hoàn lại tồn kho.
- VIP: phải thoả cả hai điều kiện ("và"); "1 tháng" là 30 ngày gần nhất tính lùi từ lúc xem; số tiền là tổng thanh toán của đơn; đơn lỗi không tính; khách nhận diện theo tên (không phân biệt hoa thường); danh sách tính lại mỗi lần xem, không lưu và không có việc gỡ VIP.
- "4 sản phẩm" là 4 mặt hàng khác nhau trong một hoá đơn.

## API

| Method | Đường dẫn | Mô tả |
|---|---|---|
| GET | `/api/products` | Danh sách mặt hàng (kèm tồn) |
| POST | `/api/products` | Thêm mặt hàng `{ name, price, stock }` |
| GET | `/api/vouchers` | Danh sách voucher |
| POST | `/api/vouchers` | Thêm voucher `{ code, type, value, minOrder, maxDiscount, quantity, expiresAt }` |
| POST | `/api/vouchers/apply` | Xem trước voucher trên giỏ `{ code, items:[{productId, quantity}] }`, trả `{ valid, message, subtotal, tax, discount, total }`, không trừ lượt |
| GET | `/api/orders` | Danh sách đơn đã mua |
| POST | `/api/orders` | Mua hàng `{ customerName, items:[{productId, quantity}], voucherCode }`; kho không đủ hàng vẫn trả 201 nhưng `status = Error` |
| POST | `/api/orders/{id}/report-error` | Đánh dấu lỗi một đơn đã nhận `{ reason }` |
| GET | `/api/care/error-orders` | Các đơn bị đánh dấu lỗi (màn hình chăm sóc khách hàng) |
| GET | `/api/care/vip-customers` | Khách VIP |

`type` của voucher là `Percent` hoặc `Fixed`. Lỗi dữ liệu trả về 400 kèm `{ "error": "..." }`.
## Các nhánh (đi theo thứ tự, mỗi nhánh tách từ nhánh trước)

| Nhánh | Nội dung | Ý trong seminar |
|---|---|---|
| `main` | Bài toán gốc, **chưa có test**, module "nông" (mọi trường `public set`, luật nằm rải ở các service) | Code viết nhanh, chưa kiểm chứng |
| `test-driven-development` | Thêm test theo vòng red → green → refactor | TDD là quy tắc viết code, không phải unit test |
| `behavior-driven-development` | Thêm BDD (Gherkin, Reqnroll) cho luồng nghiệp vụ qua API, TDD cho logic hệ thống | BDD thống nhất kết quả nghiệm thu trước khi làm |
| `spec-driven-development` | Thêm spec, ngôn ngữ chung, `CLAUDE.md`, hook feedback loop | SDD + feedback loop cho agent |
| `architecture` | Refactor thành module sâu (`private set`, luật nằm trong chính đối tượng) | Code dễ kiểm thử, module sâu vs nông |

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

Repo có sẵn dữ liệu mặc định ở `src/ShopApi/Database/shop.json` (4 mặt hàng mẫu, chưa có voucher và đơn hàng), nên chạy được ngay không cần chuẩn bị gì. Khi dùng app, file này bị ghi đè bằng dữ liệu bạn tạo. Muốn quay về dữ liệu mặc định:

```
git checkout -- src/ShopApi/Database/shop.json
```

## Quy ước viết BDD (Reqnroll)

Các tình huống BDD chạy bằng [Reqnroll](https://reqnroll.net/) (gói `Reqnroll.xUnit`, chạy trên xUnit 2.x). Khi build, Reqnroll sinh code-behind từ mỗi file `.feature` (nằm trong `obj/`, không đưa vào git); mỗi tình huống là một test xUnit. Phần phong cách Gherkin lấy từ hướng dẫn [Better Gherkin](https://cucumber.io/docs/bdd/better-gherkin/) của Cucumber và [Gherkin Reference](https://docs.reqnroll.net/latest/gherkin/gherkin-reference.html).

**File `.feature`** (thư mục `tests/ShopApi.Behavior/Features/`)
- Từ khoá tiếng Anh (`Feature`, `Background`, `Scenario`, `Scenario Outline`, `Examples`, `Given`, `When`, `Then`, `And`), nội dung viết bằng ngôn ngữ nghiệp vụ (tiếng Việt). Không dùng `# language:`.
- Mỗi tình huống chỉ **một `When`**. Hành động chuẩn bị đặt ở `Given`: câu viết ở thì đã xảy ra ("khách đã đặt đơn").
- `Given` là bối cảnh, `When` là hành động, `Then` là kết quả quan sát được; `And`/`But` chỉ nối tiếp để dễ đọc.
- Mỗi tình huống ngắn, khoảng 3 đến 5 step; `Background` ngắn. Dữ liệu nhiều dòng thì dùng bảng thay vì lặp step.
- Viết cái gì thay vì làm thế nào: không nhắc URL, JSON, mã HTTP trong câu. Chi tiết kỹ thuật nằm trong code của step.
- Chỉ một `Feature` mỗi file. Comment `#` đứng đầu dòng. Phần mô tả đặt ngay dưới `Feature:`.
- Tên tình huống dạng "điều kiện → kết quả". Tên file tiếng Anh kebab-case.

**Step definition** (thư mục `tests/ShopApi.Behavior/StepDefinitions/`)
- **Step chia theo miền nghiệp vụ, không theo file `.feature`.** Mỗi class gắn `[Binding]`, chứa các step nói về cùng một đối tượng nghiệp vụ, dùng lại được cho mọi feature:
  - `ProductSteps.cs`: dựng mặt hàng, tồn kho.
  - `VoucherSteps.cs`: tạo voucher, xem trước voucher, số lượt đã dùng.
  - `OrderSteps.cs`: các kiểu đặt đơn, kho báo lệch số liệu, đơn được nhận / bị từ chối / bị đánh dấu lỗi.
  - `InvoiceSteps.cs`: các khoản tiền của hoá đơn.
  - `CustomerCareSteps.cs`: màn hình chăm sóc khách hàng (đơn lỗi, khách VIP).
  - `TimeSteps.cs`: thời gian trôi.
- Viết feature mới thì **dùng lại câu step có sẵn trước**. Câu mới thì đặt vào class của miền mà câu đó nói tới (ví dụ câu về voucher vào `VoucherSteps`), không tạo class theo tên feature.
- **Step definition của Reqnroll là toàn cục**: file `.feature` nào cũng dùng được step của mọi class `[Binding]`, nên không viết hai step trùng câu (báo "Ambiguous step definition"). Tên class chỉ để dễ tìm, không giới hạn phạm vi.
- Nội dung `[Given]`, `[When]`, `[Then]` là [Cucumber expression](https://docs.reqnroll.net/latest/automation/cucumber-expressions.html), không gồm từ khoá: `{string}` khớp chuỗi trong ngoặc kép, `{int}` khớp số nguyên. Chỗ cần regex (ví dụ chọn một trong vài từ, số tiền `1.600.000đ`) thì viết regex .NET bắt đầu bằng `^` và kết thúc bằng `$`.
- Số tham số của hàm bằng số tham số trong câu step, cộng một `DataTable` (đứng cuối) nếu step có bảng. `DataTable` là kiểu của Reqnroll, có `Header` (tên cột) và `Rows` (dòng dữ liệu); hàm `Rows(table)` trong `Support/GherkinHelpers.cs` đọc bảng thành các dòng tra theo tên cột.
- **`And`/`But` dùng lại từ khoá của step đứng trước**, nên mỗi hàm chỉ cần attribute `[Given]`, `[When]` hoặc `[Then]`, không có `[And]`.
- Một hành động dùng ở cả `Given` và `When` thì gắn nhiều attribute lên một hàm, với câu khác nhau ("đặt đơn" cho `When`, "đã đặt đơn" cho `Given`).
- Hàm step viết **gọn** theo project mẫu `ReqnrollDemo` (`CartSteps`): tên hàm tiếng Anh có tiền tố từ khoá (`GivenXxx`, `WhenXxx`, `ThenXxx`), không comment `// Arrange`, `// Act`, `// Assert`. Step một câu lệnh viết dạng biểu thức `=>`; step `Then` thì dựng dữ liệu cần so ở đầu hàm rồi `Assert`. Comment tiếng Việt dạng `/* */`, chỉ ghi chỗ không hiển nhiên.
- **Context injection:** trạng thái dùng chung giữa các step không để trong biến static mà tiêm qua constructor. `ShopDriver` (file dữ liệu tạm và đồng hồ giả riêng) được Reqnroll tạo mới cho mỗi tình huống, dùng chung cho mọi class `[Binding]` trong tình huống đó và tự `Dispose` khi tình huống kết thúc.
- Hàm step bất đồng bộ trả về `Task`.

**File `*.feature.cs`**
- Reqnroll sinh các file này khi build, không sửa tay và không đưa vào git (`.gitignore` đã chặn). Khi đổi từ thư viện khác sang Reqnroll hoặc đổi cấu hình, xoá `bin/` và `obj/` của project trước khi build lại: bản `.feature` cũ còn sót trong `bin/` sẽ bị Reqnroll nhặt thêm và mỗi tình huống chạy hai lần.

## Chạy test

```
dotnet test
```

Chạy cả hai bộ: `tests/ShopApi.Tests` (TDD, logic hệ thống) và `tests/ShopApi.Behavior` (BDD, tình huống Gherkin qua API). Chạy riêng một bộ: `dotnet test tests/ShopApi.Behavior`. Lọc theo tên: `dotnet test --filter "FullyQualifiedName~VipRules"`.

Test không cần chạy app và không đụng vào `Database/shop.json`: mỗi test dùng file dữ liệu tạm riêng. Nếu app đang chạy bằng `dotnet run` và khoá file build thì thêm `-o <thư mục khác>`, ví dụ `dotnet test tests/ShopApi.Tests -o D:\temp\testout`.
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

Lưu ý: bộ quy tắc này đã thay đổi yêu cầu cũ (ví dụ trước đây đơn tối thiểu phải lớn hơn 0). Đây là kiểu thay đổi mà bộ test cần bảo vệ. Mục "Quy tắc nghiệp vụ (đề bài)" ở trên đã được cập nhật theo bộ quy tắc mới.

### Vấn đề 2: BDD (nhánh `behavior-driven-development`)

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

**Cách xử lý ở nhánh này.** Mỗi quy tắc được viết thành đặc tả Gherkin (từ khoá Given/When/Then, nội dung tiếng Việt, 33 tình huống), chạy qua API thật với dữ liệu tạm và đồng hồ giả:

| Quy tắc | File đặc tả |
|---|---|
| Giới hạn mua hàng | `tests/ShopApi.Behavior/Features/order-limits.feature` |
| Công thức tính giá hoá đơn | `tests/ShopApi.Behavior/Features/order-pricing.feature` |
| Đơn khi kho không đủ hàng | `tests/ShopApi.Behavior/Features/insufficient-stock.feature` |
| Khách VIP | `tests/ShopApi.Behavior/Features/vip-customers.feature` |

Phần logic hệ thống (tính giá, kiểm tra voucher, giới hạn giỏ hàng, luật VIP) được kiểm bằng TDD ở `tests/ShopApi.Tests`. Các quy ước tôi tự chọn khi đề còn mơ hồ nằm trong mục "Quy tắc nghiệp vụ (đề bài)" ở trên, để BA xác nhận.

### Vấn đề 3: SDD (nhánh `spec-driven-development`)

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

### Vấn đề 4: Module sâu, kiến trúc codebase (nhánh `architecture`)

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