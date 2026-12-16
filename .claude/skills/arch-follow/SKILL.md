---
name: arch-follow
description: Code theo kiến trúc, quy ước và nghiệp vụ người dùng đặt trong <repo>/.claude/feature/. Nạp TRƯỚC khi viết, sửa, refactor hay thêm code / file / class / hàm / truy vấn / tích hợp trong repo có thư mục .claude/feature/ — kể cả task nhỏ, sửa bug, thêm endpoint, thêm job — để biết code mới thuộc feature nào, được gọi gì, quy ước nào áp dụng; thêm / đổi phần công khai hay cần lệch kiến trúc thì phải xin duyệt trước khi code.
---

# arch-follow — code theo feature

Bộ file trong `.claude/feature/` là thiết kế người dùng đã đặt, ưu tiên cao nhất. Dùng nó để đi đúng hướng ngay từ đầu
và **không tự ý đổi kiến trúc hay phần công khai**.

Cấu trúc, ưu tiên, cách đọc, giao thức duyệt: `.claude/skills/arch-design/references/feature-file.md`.

## Quy trình

1. **Tìm feature.** Với từng file sắp đụng tới: gốc repo của file → `<gốc repo>/.claude/feature/`. Không có folder →
   skill không áp dụng cho file đó. Có → đọc `CLAUDE.md` của folder, rồi Grep `## Phạm vi` các
   `.claude/feature/**/architecture-design.md` (folder có thể lồng nhiều cấp) để biết file thuộc feature nào. File mới
   chưa thuộc phạm vi nào → hỏi người dùng nó thuộc feature nào. Feature có `> Kế thừa:` → nạp thêm `architecture-design.md`
   của từng gốc (lần ngược hết chuỗi); luật con ghi đè luật gốc chỉ khi nêu mã bị đè.

2. **Đọc theo việc** (bảng "Đọc theo việc" trong `feature-file.md`), 1 lần cho task. Luôn xem `## Chờ chốt` trước khi
   dựa vào mục nào. Từ đó trả lời trước khi code:
   - Code mới thuộc thành phần nào trong `## Kiến trúc`?
   - Dữ liệu / chức năng cần dùng: đã có ở đâu (`codebase.md`)? Dùng đúng chỗ đó thay vì tự viết lại — nhưng chỉ khi
     cùng mục đích nghiệp vụ; giống kỹ thuật mà khác mục đích thì không dùng lại.
   - Gọi sang feature khác: thứ cần gọi có trong `## Chia sẻ ra ngoài` của feature đó không, kiến trúc bên gọi có cho
     phép không?
   - Mã `QU` nào áp dụng cho file sắp sửa?
   - Code xung quanh có nằm trong `## Lệch thiết kế` không → không lấy làm mẫu.

3. **Xin duyệt trước khi code** khi có bất kỳ mục nào trong danh sách "Cần duyệt" của `feature-file.md`. Trình bày
   gộp 1 lần:
   - Phần công khai thêm / đổi: `<Class>.<tên>(<tham số>): <kiểu>` — 1 dòng nghĩa — thành phần / feature sở hữu.
   - Thứ dùng lại (kèm lý do cùng mục đích) và thứ viết mới (kèm lý do không dùng lại được).
   - Quan hệ mới / lệch mã luật: vướng ở đâu, mã luật nào, đề xuất + phương án khác.
   **Dừng, chờ người dùng đồng ý.** Phần việc không phụ thuộc chỗ đang chờ có thể làm tiếp nếu nói rõ. Đề xuất cần sửa
   file người dùng sở hữu → theo giao thức duyệt (`arch-design`), không tự ghi.

4. **Code** theo phần đã duyệt; mọi dòng trong phạm vi theo đúng chữ của `## Quy ước code` (cả hàm / biến private) và
   thuật ngữ trong `glossary.md`.

5. **Cuối task:**
   - Cập nhật `codebase.md` cho phần công khai đã thêm / đổi / xoá (đúng như đã duyệt) và `## Chia sẻ ra ngoài` nếu đổi.
   - Thay đổi nghiệp vụ tổng quát chưa có trong `business.md` → đề xuất cập nhật (không tự ghi).
   - **Tự kiểm** khi task có ít nhất 1 trong: thêm / đổi / xoá phần công khai; thêm lời gọi sang feature khác; sửa file
     thuộc từ 2 feature trở lên. Khi đó gọi agent `arch-checker` chế độ `thay đổi` với đúng các file đã sửa (theo
     quy trình bước 2–3 của skill `arch-check`: prompt không kèm nhận định của bạn, kiểm lại từng mục agent báo).
     - `code sai` nằm trong phần code task vừa viết → sửa ngay (phần công khai thêm / đổi vẫn phải xin duyệt).
     - `code sai` ở code có sẵn từ trước, `thiết kế mơ hồ` / `thiết kế thiếu`, `codebase.md lỗi thời` → không sửa, liệt
       kê trong báo cáo cuối để người dùng chọn (như `/arch-check`).
     Task không thuộc các trường hợp trên → không gọi agent.
   - Thêm 1–3 dòng "Theo feature": feature + mã luật đã dựa vào; điều đã được duyệt trong task; đã tự kiểm hay không
     (và kết quả).

## Giữ nhẹ

- Không đọc lại mỗi lần sửa file; chỉ mở thêm khi đụng thành phần / feature mới.
- Không trích dẫn dài trong câu trả lời; nói kết luận kèm mã luật ("đặt ở X theo PLAN-CHANGE-AD-2").
