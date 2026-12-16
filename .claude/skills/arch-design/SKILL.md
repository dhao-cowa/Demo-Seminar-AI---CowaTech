---
name: arch-design
description: Soạn và sửa các file thiết kế do người dùng sở hữu trong <repo>/.claude/feature/ — CLAUDE.md (thiết kế tổng quát), glossary.md (thuật ngữ), <feature>/architecture-design.md (phạm vi, kiến trúc, quy ước code). Dùng khi người dùng gọi /arch-design, muốn thiết kế / sửa kiến trúc, thêm luật hay quy ước code cho 1 feature hoặc cả repo, thêm thuật ngữ, chốt câu hỏi thiết kế đang chờ. Không dùng để dựng feature từ code có sẵn (arch-init) hay để code (arch-follow).
---

# arch-design — soạn / sửa thiết kế

Các file này là thiết kế của người dùng. Nội dung đến từ người dùng; việc của bạn là viết lại cho gọn, chỉ ra chỗ mơ hồ /
mâu thuẫn, và chỉ ghi khi được duyệt. Không tự thêm luật, không tự chọn hướng.

Đọc trước: `.claude/skills/arch-design/references/feature-file.md` (cấu trúc, quyền sở hữu, giao thức duyệt).
Mẫu: `.claude/skills/arch-design/assets/` (`CLAUDE.md`, `glossary.md`, `architecture-design.md`).

## Quy trình

1. **Xác định file và repo.** Gốc repo của code liên quan → `<gốc repo>/.claude/feature/`. Việc thuộc feature nào: đối
   chiếu `## Phạm vi` của các `architecture-design.md` có sẵn (Glob `.claude/feature/**/architecture-design.md`).
   Feature chưa có → hỏi người dùng tên, vị trí folder (phẳng hay lồng trong folder khác), phạm vi và feature gốc kế
   thừa nếu có (không đoán từ cấu trúc thư mục). Chưa có `CLAUDE.md` / `glossary.md` của folder → tạo từ mẫu.
   Luật muốn áp chung cho nhiều feature cùng kiến trúc → đề xuất đặt ở 1 feature gốc và cho các con `> Kế thừa:`, thay
   vì chép lặp vào từng con. Sửa feature con → đọc cả các gốc nó kế thừa để không ghi trùng / ghi đè ngầm.

2. **Thu thập ý định**, theo thứ tự ưu tiên:
   - Điều người dùng nói trong lượt này.
   - Nguyên tắc người dùng đã nêu trước đó (CLAUDE.md, rules, memory, hội thoại) — dùng được, ghi rõ nguồn khi báo lại.
   - Code hiện có — chỉ để biết **có những gì**, KHÔNG coi là thiết kế đúng.
   Chỗ chưa rõ → `## Chờ chốt` (câu hỏi nêu các lựa chọn + hệ quả), không tự quyết.

3. **Phác thảo** đúng mẫu:
   - `## Kiến trúc`: viết theo từ ngữ người dùng, mức thành phần / cách giao tiếp; luật cần kiểm tra được thì đánh mã
     `[<TIỀN-TỐ>-AD-n]`. Ghi rõ điều KHÔNG được làm khi đó là chỗ hay bị làm sai.
   - `## Quy ước code`: mỗi dòng 1 quy ước có mã `[<TIỀN-TỐ>-QU-n]`, giới hạn ghi thẳng trong dòng, viết đủ rõ để đọc
     đúng chữ.
   - Mã mới: lấy số tiếp theo, không dùng lại mã đã xoá; tiền tố duy nhất trong repo.
   - Feature con: chỉ ghi phần bổ sung / ghi đè; ghi đè luôn nêu mã gốc bị đè (`Ghi đè <MÃ-GỐC>: ...`).
   - Sửa feature gốc: liệt kê mọi feature con kế thừa nó (Grep `> Kế thừa:`) và ảnh hưởng tới từng con.
   - Thuật ngữ mới phát sinh khi thiết kế → đề xuất thêm vào `glossary.md` (ghi phạm vi).

4. **Kiểm tra nhất quán** theo mục tương ứng trong `feature-file.md`.

5. **Ghi theo giao thức duyệt.** File mới → ghi với `Trạng thái: NHÁP`. Sửa file có sẵn → trình bày trước → sau (chỉ
   phần đổi) kèm ảnh hưởng, chờ đồng ý rõ ràng rồi mới ghi. Hook sẽ bật hộp xác nhận khi ghi — đó là xác nhận lần 2,
   không thay cho bước trình bày.

6. **Báo lại ngắn:** file / mục đã tạo hoặc sửa; câu hỏi `Chờ chốt` đánh số; điểm nhất quán phát hiện.

## Khi người dùng trả lời Chờ chốt

Đưa câu trả lời vào đúng mục (đề xuất trước → sau như mọi lần sửa), xoá câu đã chốt. Hết câu hỏi và người dùng nói
duyệt → `Trạng thái: ĐÃ DUYỆT <ngày>`.

## Sau khi đổi thiết kế

Không sửa code, không sửa `codebase.md` / `business.md` trong skill này. Thay đổi làm code hiện có lệch → liệt kê file
có khả năng lệch kèm mã luật; người dùng quyết định có sửa không.
