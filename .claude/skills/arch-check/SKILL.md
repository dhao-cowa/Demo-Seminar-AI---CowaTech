---
name: arch-check
description: Rà soát code đã có so với thiết kế trong <repo>/.claude/feature/ bằng 1 agent kiểm tra độc lập, liệt kê chỗ lệch kèm mã luật để người dùng chọn sửa hoặc ghi nợ. Chỉ chạy khi người dùng gọi /arch-check.
disable-model-invocation: true
---

# arch-check — rà soát code theo feature

Người kiểm tra phải độc lập với người code: việc so code với luật giao cho agent `arch-checker` (context trống, chỉ đọc).
Session chính chỉ chuẩn bị đầu vào, kiểm lại kết quả, trình bày và xử lý theo lựa chọn của người dùng.

Định dạng bộ file: `.claude/skills/arch-design/references/feature-file.md`.

## Đầu vào

`/arch-check <feature | file / thư mục code | "thay đổi hiện tại">`
- Tên / đường dẫn feature → chế độ `toàn feature`.
- File / thư mục code → tìm feature chứa nó (Grep `## Phạm vi`), chế độ `thay đổi` với đúng các file đó.
- "thay đổi hiện tại" → file đã sửa trong task / hội thoại này (có git thì đối chiếu `git status`), nhóm theo feature,
  chế độ `thay đổi`.
- Không nêu → hỏi.

## Quy trình

1. **Chuẩn bị:** gốc repo, feature (+ feature gốc kế thừa), danh sách file cần kiểm. Feature chưa có luật nào (`## Kiến
   trúc` / `## Quy ước code` trống) → báo người dùng, gợi ý `/arch-design`, dừng.

2. **Gọi agent** `arch-checker` (Agent tool, `subagent_type: "arch-checker"`), mỗi feature 1 lần gọi, gọi song song nếu
   nhiều feature. Prompt chỉ gồm: gốc repo, đường dẫn feature, chế độ, danh sách file cần kiểm (chế độ `thay đổi`).
   KHÔNG đưa kết luận, nghi ngờ hay lịch sử hội thoại của bạn vào prompt.

3. **Kiểm lại** từng dòng agent báo: mở đúng `file:dòng` trích dẫn, xác nhận code đúng như mô tả và mã luật đúng nghĩa.
   Sai → bỏ và ghi lý do; không xác minh được → giữ, đánh dấu `chưa xác minh`. Không tự thêm phát hiện mới ở bước này —
   thấy thiếu thì ghi riêng "session chính nghi thêm" để người dùng biết nguồn.

4. **Trình bày** 1 bảng đánh số (giữ cột của agent + cột Xác minh), sau đó: luật không kiểm được, chỗ đã ghi nhận nay đã
   được sửa, chỗ đã bỏ ở bước 3. Hỏi người dùng chọn cho từng mục: **sửa** / **ghi nợ** / **bỏ qua** (vd "sửa 1, 3; ghi
   nợ 2; bỏ 4"). Dừng chờ trả lời.

5. **Xử lý theo lựa chọn:**
   - `sửa` + `code sai` → sửa code theo skill `arch-follow` (phần công khai thêm / đổi vẫn phải xin duyệt trước khi code),
     cập nhật `codebase.md`, gỡ dòng tương ứng khỏi `## Lệch thiết kế` nếu có.
   - `sửa` + `thiết kế mơ hồ` / `thiết kế thiếu` → làm rõ / bổ sung luật qua `arch-design` (giao thức duyệt) trước, rồi
     mới sửa code nếu còn cần.
   - `sửa` + `codebase.md lỗi thời` → cập nhật `codebase.md`.
   - `ghi nợ` → thêm vào `## Lệch thiết kế` của `codebase.md`: `<file>` — <lệch gì> (<mã luật>) — không bắt chước.
   - `bỏ qua` → không làm gì.
   Không chạy test trừ khi người dùng yêu cầu.

6. **Báo lại:** đã sửa / ghi nợ / bỏ qua những mục nào; file code và file feature đã đổi.
