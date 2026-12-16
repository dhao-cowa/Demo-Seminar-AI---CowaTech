# Bộ file kiến trúc theo feature — cấu trúc, cách đọc, cách sửa

Tài liệu dùng chung cho `arch-design`, `arch-init`, `arch-follow`, `arch-check` (agent `arch-checker`). Skill KHÔNG định nghĩa khái niệm kiến trúc nào (không
có sẵn "tầng", "facade", "repository"...). Mọi khái niệm, luật, nghiệp vụ do người dùng đặt trong các file dưới đây;
skill chỉ đọc và làm theo đúng từ ngữ của các file đó.

## Vị trí và cách tìm

```
<gốc repo>/.claude/feature/
├── CLAUDE.md                     # hướng dẫn đọc folder + thiết kế tổng quát của repo
├── glossary.md                   # thuật ngữ (ghi rõ phạm vi: toàn dự án hay feature nào)
└── <feature>/                    # tên ngắn, chữ thường, gạch nối
    ├── architecture-design.md    # phạm vi, kiến trúc, quy ước code
    ├── codebase.md               # hiện trạng phần công khai của code trong phạm vi
    └── business.md               # nguyên tắc nghiệp vụ, bản mới nhất
```

Cấu trúc folder không cố định: feature có thể nằm phẳng hoặc lồng trong folder khác tuỳ người dùng sắp xếp.
- **Feature** = 1 folder chứa `architecture-design.md`, ở bất kỳ độ sâu nào dưới `.claude/feature/`. Tên feature = tên
  folder đó; tham chiếu tới feature khác bằng đường dẫn tính từ `.claude/feature/` (vd `billing-flow/plan-change`).
- Lồng folder chỉ là sắp xếp, **không** tự tạo quan hệ kế thừa. Kế thừa chỉ có khi khai báo `> Kế thừa:` (xem dưới).
- `codebase.md` / `business.md` có mặt ở feature nào sở hữu code / nghiệp vụ; feature chỉ làm khuôn kiến trúc chung
  (gốc) có thể không có 2 file này.
- Tìm toàn bộ feature: Glob `.claude/feature/**/architecture-design.md`.

- `<gốc repo>` = thư mục gần nhất chứa `.git` khi đi ngược lên từ file code đang xét. Thư mục đang mở (workspace) có
  thể chứa nhiều repo → mỗi file code tìm theo repo của chính nó; task đụng nhiều repo thì nạp bộ file của từng repo
  và chỉ áp cho file thuộc repo đó.
- Thư mục đang mở cũng có `.claude/feature/` (khác gốc repo) → đọc thêm, áp cho mọi repo bên trong; repo có luật riêng
  thì luật repo thắng.
- Bộ file này được commit cùng repo. Không đưa vào `.gitignore`.
- Mỗi repo có bộ file riêng, kể cả khi 1 chức năng nghiệp vụ trải qua nhiều repo. Thành phần ở repo khác ghi dạng
  `(repo <tên>: <feature>)`, không viết lại.

## Vai trò và quyền sở hữu

| File | Sở hữu | Claude được làm gì |
|---|---|---|
| `CLAUDE.md` | Người dùng | Đề xuất trước → sau, chờ đồng ý rồi mới ghi |
| `glossary.md` | Người dùng | Như trên |
| `architecture-design.md` | Người dùng | Như trên |
| `business.md` | Người dùng | Như trên |
| `codebase.md` | Claude | Tự cập nhật phần hiện trạng; phần công khai **thêm / đổi** phải được duyệt **trước khi code** |

Hook global chặn ghi vào 4 file người dùng sở hữu (bật hộp xác nhận). Hộp xác nhận không thay cho việc trình bày đề
xuất trong chat trước khi ghi.

## Thứ tự ưu tiên luật

`architecture-design.md` của feature > các `architecture-design.md` nó kế thừa (gần trước, xa sau) >
`.claude/feature/CLAUDE.md` của repo > `.claude/feature/CLAUDE.md` của workspace > CLAUDE.md / rules khác của project
và máy > memory. Cấp hẹp hơn được ghi đè cấp rộng hơn khi ghi rõ là ghi đè. Hai nguồn
nói ngược nhau mà không ghi là ghi đè → dừng, hỏi người dùng, không tự chọn.

## Phạm vi và quan hệ giữa các feature

- Mục `## Phạm vi` trong `architecture-design.md` là danh sách đường dẫn file hoặc glob, **tính từ gốc repo**, mỗi dòng
  1 mục, có thể nằm rải nhiều thư mục. Dòng bắt đầu bằng `!` = loại trừ. Ví dụ:
  ```markdown
  ## Phạm vi
  - src/modules/billing-flows/plan-change/**
  - src/modules/billing-flows/core/billing-request/types/plan-change-billing-request.ts
  - !src/modules/billing-flows/plan-change/**/*.spec.ts
  ```
- Mỗi file code thuộc **đúng 1 feature sở hữu**. Phần dùng chung (core, tiện ích...) có feature riêng của nó.
- Test: test riêng của 1 feature (BDD / TDD kiểm chính feature đó) tính **trong** feature dù nằm ở thư mục khác — ghi
  vào `## Phạm vi` nếu không nằm sẵn trong glob của feature. Test luồng / tích hợp (đi qua nhiều feature) và helper dùng
  chung của chúng tính **ngoài** mọi feature: luật về việc code ngoài feature được dùng gì áp cho chúng như code thường.
- Ranh giới giữa các feature = mục `## Chia sẻ ra ngoài` trong `codebase.md` của feature sở hữu: feature khác chỉ được
  gọi những gì nằm trong danh sách đó, và chỉ khi `architecture-design.md` của bên gọi cho phép quan hệ đó.
- Phạm vi 2 feature chồng nhau → báo người dùng, không tự chọn.

## architecture-design.md

```markdown
# Kiến trúc: <feature>

> Trạng thái: NHÁP | ĐÃ DUYỆT <yyyy-mm-dd>
> Mô tả: <1–3 câu>
> Mã: <TIỀN-TỐ>              # vd PLAN-CHANGE — dùng tạo mã luật, duy nhất trong repo
> Kế thừa: <feature gốc>     # tuỳ chọn, đường dẫn từ .claude/feature/ — vd billing-flow; nhiều gốc cách nhau dấu phẩy

## Phạm vi
- <đường dẫn / glob>

## Kiến trúc
<Thành phần, trách nhiệm, cách giao tiếp giữa các thành phần / service ở mức kỹ thuật. Viết tự do theo cách người
dùng muốn (thẻ, bảng, sơ đồ chữ). Luật cần trích dẫn khi kiểm tra thì đánh mã.>
- [<TIỀN-TỐ>-AD-1] <luật kiến trúc>

## Quy ước code
- [<TIỀN-TỐ>-QU-1] <quy ước, giới hạn ghi thẳng trong dòng — vd "hàm trong *.facade.ts ≤ 15 dòng">

## Chờ chốt
- [ ] Q1. <câu hỏi> — ảnh hưởng: <mã luật / thành phần>
```

**Kế thừa (feature gốc / feature con):**
- Nhiều feature cùng kiến trúc, chỉ khác code và nghiệp vụ → đặt kiến trúc + quy ước chung ở 1 feature gốc; mỗi feature
  con khai báo `> Kế thừa: <gốc>`. Mọi mã luật của gốc áp cho phạm vi của con.
- Feature gốc có thể không có `## Phạm vi` (chỉ là khuôn) hoặc có phạm vi riêng (vd code dùng chung).
- Feature con luôn có `## Phạm vi`; `## Kiến trúc` / `## Quy ước code` của con chỉ ghi phần **bổ sung** hoặc **ghi đè**.
  Ghi đè phải nêu mã bị đè: `[TRIAL-QU-1] Ghi đè BILLING-FLOW-QU-2: ...`. Không nêu thì luật gốc vẫn áp dụng.
- Gốc có thể kế thừa tiếp gốc khác (nhiều cấp); không được tạo vòng. Một con kế thừa nhiều gốc mà 2 gốc mâu thuẫn →
  hỏi người dùng.
- Luật giữ mã của file chứa nó (luật gốc trích mã gốc, luật con trích mã con).

- Mã luật duy nhất trong repo, không tái sử dụng mã đã xoá. Kiểm tra / báo lệch phải trích đúng mã; không trích được
  mã thì đó là câu hỏi cho người dùng, không phải lỗi.
- `## Kiến trúc` đọc theo ý định (2 cách hiểu dẫn tới code khác nhau đáng kể → hỏi). `## Quy ước code` đọc **đúng
  chữ** và áp cho **mọi dòng code trong Phạm vi, kể cả chi tiết nội bộ** (hàm private, biến, tên).
- Phần bị câu hỏi `Chờ chốt` đang mở ảnh hưởng = chưa chốt → không code dựa trên phần đó khi chưa hỏi lại.

## codebase.md

Bản đồ hiện trạng để người dùng / agent nhìn tổng quát thay vì tìm từng file. "Interface" ở đây là cách gọi chung cho
phần một class / module để ngỏ cho code khác dùng (hàm, trường công khai, endpoint, job, sự kiện...) — không bắt buộc
có `interface` thật trong ngôn ngữ.

```markdown
# Codebase: <feature>

> Cập nhật: <yyyy-mm-dd>

## Chia sẻ ra ngoài
| Class / thành phần | File | Cho phép feature khác dùng |
|---|---|---|

## Thành phần

### <Class / thành phần>
- **File:** <đường dẫn từ gốc repo>
- **Vai trò:** <1 dòng, theo từ ngữ architecture-design.md>
- **Phụ thuộc:** <inject / gọi những gì, kèm feature sở hữu nếu khác feature này>
- **Công khai:**
  - `<tên>(<tham số>): <kiểu trả về>` — <1 dòng nghĩa>

## Lệch thiết kế
- `<file>` — <lệch gì so với mã luật nào> — **không bắt chước**
```

- Chỉ ghi phần công khai; không ghi hàm / biến private, không ghi số dòng.
- Task nào đổi phần công khai thì cập nhật `codebase.md` trong chính task đó. Thêm / đổi tên, chữ ký, nghĩa của phần
  công khai → trình bày trước để người dùng duyệt, rồi mới code.
- `## Lệch thiết kế` chỉ ghi chỗ lệch người dùng **chọn để lại sau** hoặc **chấp nhận là ngoại lệ** (kèm lý do). Chỗ
  sẽ sửa ngay không ghi. Mục trống là bình thường, không phải dấu hiệu file lỗi thời. Không sửa code lệch khi chưa được
  yêu cầu, và không dùng code lệch làm mẫu.

## business.md

```markdown
# Nghiệp vụ: <feature>

> Cập nhật: <yyyy-mm-dd>

## Nguyên tắc
- <nguyên tắc tổng quát, 1 dòng — vd "Số tiền mỗi hoá đơn không dưới mức tối thiểu">

## Chờ chốt
- [ ] Q1. <câu hỏi>
```

- Tài liệu đọc chính về nghiệp vụ: chỉ hướng tổng quát, luôn là bản mới nhất, không ghi lịch sử, không ghi chi tiết
  từng quyết định nhỏ (giá trị cụ thể, trường hợp biên, mã lỗi — thuộc về BDD / TDD).
- Thứ tự nguồn nghiệp vụ: `business.md` (nguyên tắc) > BDD / TDD (chi tiết, trường hợp biên). File task / hỏi đáp chỉ
  dùng trong lúc phỏng vấn trước khi làm; khi bắt đầu làm, kết luận phải được đưa vào 2 nguồn chính.

## glossary.md

```markdown
| Thuật ngữ | Phạm vi | Nghĩa | Không dùng thay |
|---|---|---|---|
| Cancel | toàn dự án | ... | Stop, End |
| Stale | billing-request | ... | Overdue |
```

- Cùng 1 từ được mang nghĩa khác nhau ở các feature khác nhau, nhưng mỗi dòng phải ghi rõ phạm vi.
- Tên hàm / biến / class mới chỉ dùng thuật ngữ có trong bảng (đúng phạm vi). Cần thuật ngữ mới → đề xuất người dùng.

## CLAUDE.md (của folder feature)

Hướng dẫn đọc riêng của repo: thiết kế tổng quát áp cho mọi feature, danh sách feature + tóm tắt 1 dòng, việc nào đọc
file nào (nếu khác mặc định dưới đây). Claude Code không tự nạp file này khi sửa code ở thư mục khác → skill phải chủ
động đọc.

## Đọc theo việc (mặc định)

| Việc | Đọc |
|---|---|
| Mọi việc | `.claude/feature/CLAUDE.md`; mục `## Phạm vi` của các `architecture-design.md` để tìm feature |
| Viết / sửa code | + `architecture-design.md` của feature và mọi feature nó kế thừa; `codebase.md` phần thành phần sẽ đụng + `## Chia sẻ ra ngoài` của feature sẽ gọi; `glossary.md` khi đặt tên mới |
| Đổi logic nghiệp vụ | + `business.md` |
| Thiết kế / dựng feature | toàn bộ file của feature đó |

Đọc tiết kiệm: Grep heading (`^## `, `^### `) lấy số dòng rồi Read đúng đoạn cần; đọc 1 lần cho mỗi task.

## Giao thức duyệt (file người dùng sở hữu)

- **Tạo file mới** (người dùng yêu cầu): ghi với `Trạng thái: NHÁP`; chỗ chưa rõ đưa vào `## Chờ chốt`, không tự quyết.
- **Sửa file có sẵn** (kể cả NHÁP): trình bày trong chat phần đổi dạng trước → sau, kèm lý do và ảnh hưởng tới mã luật /
  feature khác; chờ người dùng đồng ý rõ ràng rồi mới ghi.
- **Người dùng trả lời Chờ chốt**: đưa câu trả lời vào đúng mục (vẫn theo trước → sau), xoá câu đã chốt.
- **Người dùng duyệt toàn bộ**: `Trạng thái: ĐÃ DUYỆT <ngày>`.

## Cần duyệt và tự làm

Cần duyệt trước khi code: thêm / bỏ thành phần; quan hệ mới giữa 2 thành phần hoặc gọi sang feature khác; dùng thứ
không nằm trong `## Chia sẻ ra ngoài` của feature sở hữu; truy vấn dữ liệu chưa được kiến trúc cho phép; chuyển việc giữa
các thành phần; thêm / đổi phần công khai trong `codebase.md`; làm khác một mã luật.

Tự làm (vẫn theo `## Quy ước code`): hàm / biến / helper private bên trong 1 thành phần; đổi cách cài đặt bên trong mà
phần công khai không đổi; test.

## Kiểm tra nhất quán (khi tạo / sửa file người dùng sở hữu)

Báo người dùng, không tự quyết: mã luật trùng hoặc thiếu tiền tố; luật mâu thuẫn với cấp trên (kể cả feature gốc) mà
không ghi là ghi đè; `Kế thừa` trỏ tới feature không tồn tại hoặc tạo vòng; sửa feature gốc → liệt kê mọi feature con bị
ảnh hưởng;
Phạm vi chồng feature khác; quan hệ tới thứ không có trong `## Chia sẻ ra ngoài` của feature kia; thuật ngữ trùng phạm vi
với nghĩa khác; business.md chứa chi tiết thuộc về BDD / TDD.
