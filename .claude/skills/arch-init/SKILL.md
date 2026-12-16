---
name: arch-init
description: Dựng feature cho code đã có sẵn trong <repo>/.claude/feature/ — hỏi người dùng cách tách feature, quét code để điền codebase.md (hiện trạng phần công khai, class chia sẻ ra ngoài) và soạn business.md (nguyên tắc nghiệp vụ) từ câu trả lời của người dùng. Dùng khi người dùng gọi /arch-init, muốn "dựng feature", "chia feature", "lập codebase.md", "cập nhật lại codebase.md theo code hiện tại" cho 1 module / vùng code. Không soạn architecture-design.md (việc của arch-design).
---

# arch-init — dựng feature từ code có sẵn

Mục tiêu: người dùng có bản đồ hiện trạng (`codebase.md`) và nguyên tắc nghiệp vụ (`business.md`) cho vùng code đã có,
để sau đó tự thiết kế (`arch-design`) và để agent code đúng ranh giới (`arch-follow`). Cách tách feature do người dùng
quyết; bạn chỉ đề xuất dựa trên dữ kiện trong code.

Đọc trước: `.claude/skills/arch-design/references/feature-file.md`.
Mẫu: `.claude/skills/arch-design/assets/` (`codebase.md`, `business.md`, `architecture-design.md`, `CLAUDE.md`).

## Đầu vào

`/arch-init <vùng code>` — thư mục, danh sách file hoặc mô tả. Không nêu → hỏi.

## Quy trình

1. **Khảo sát** vùng code ở mức thành phần: class / file, ai inject / import / gọi ai (kể cả ngoài vùng), entry point
   (controller, job, webhook, event). Grep dấu hiệu (constructor, import, decorator) là đủ; không đọc từng hàm. Đối chiếu
   feature đã có trong `.claude/feature/` để tránh chồng phạm vi.

2. **Đề xuất cách tách feature** — trình bày bảng, KHÔNG ghi file:

   | Feature đề xuất | Phạm vi (file / glob) | Lý do (dữ kiện trong code) | Phụ thuộc feature khác |
   |---|---|---|---|

   Kèm: phần dùng chung nên thành feature riêng; nhóm feature có cấu trúc code giống nhau (ứng viên chung 1 feature
   gốc để kế thừa kiến trúc); file khó xếp (đề xuất + lựa chọn khác). Hỏi người dùng chốt tên, vị trí folder (phẳng /
   lồng), phạm vi, tiền tố mã, feature gốc. Chờ trả lời.

3. **Hỏi nghiệp vụ** cho từng feature đã chốt: nguyên tắc tổng quát người dùng muốn giữ. Có thể gợi ý từ nguồn có sẵn
   (BDD `.feature`, tài liệu, memory, quyết định đã chốt trong hội thoại / task) — ghi rõ nguồn từng gợi ý, người dùng
   chọn giữ / sửa / bỏ. Chỉ nguyên tắc tổng quát; chi tiết, giá trị, trường hợp biên để BDD / TDD.

4. **Ghi file** cho từng feature (gốc repo của vùng code):
   - `<feature>/architecture-design.md` — chỉ phần đầu (Trạng thái NHÁP, Mô tả, Mã, `Kế thừa` nếu có) + `## Phạm vi`
     đã chốt; các mục khác để trống theo mẫu, người dùng điền sau qua `arch-design`. Feature gốc chỉ làm khuôn: chỉ tạo
     `architecture-design.md` (không Phạm vi, không codebase / business).
   - `<feature>/codebase.md` — hiện trạng theo mẫu: `## Chia sẻ ra ngoài` = những gì code ngoài feature đang thực sự
     dùng (theo bằng chứng grep); từng thành phần + phần công khai; `## Lệch thiết kế` để trống (chỉ ghi khi người dùng
     chọn để lại sau / ngoại lệ). Test riêng của feature nằm ngoài thư mục code → hỏi người dùng để thêm vào Phạm vi.
   - `<feature>/business.md` — nguyên tắc người dùng đã chốt ở bước 3; câu chưa trả lời → `## Chờ chốt`.
   - Cập nhật danh sách feature trong `.claude/feature/CLAUDE.md` (tạo từ mẫu nếu chưa có).
   Ghi `business.md`, `architecture-design.md`, `CLAUDE.md` đều theo giao thức duyệt (hook sẽ hỏi xác nhận).

5. **Báo lại ngắn:** feature đã tạo + phạm vi; số thành phần / phần công khai đã ghi; chỗ code dùng chéo feature đáng xem
   (ứng viên lệch thiết kế); câu hỏi còn mở. Feature đã dựng xong, dùng được ngay — không nhắc việc "điền kiến trúc";
   chỉ gợi ý tuỳ chọn: muốn sửa / bổ sung kiến trúc, quy ước → `/arch-design <feature>`; muốn rà code theo luật hiện có
   → `/arch-check <feature>`.

## Cập nhật lại codebase.md

Khi người dùng yêu cầu rà lại hiện trạng: khảo sát như bước 1 trong phạm vi feature, so với `codebase.md` hiện có, báo
chênh lệch (thêm / mất / đổi chữ ký / dùng chéo mới) rồi cập nhật. Chỗ code lệch `architecture-design.md` → báo người
dùng kèm mã luật (gợi ý `/arch-check` để rà đầy đủ); chỉ ghi vào `## Lệch thiết kế` chỗ người dùng chọn để lại sau /
ngoại lệ. Không sửa code.
