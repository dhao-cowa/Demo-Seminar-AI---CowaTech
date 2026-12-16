---
name: c-bdd-tdd
description: Nhận 1 yêu cầu, chọn đúng loại test (BDD cho luồng nghiệp vụ người dùng, TDD cho logic hệ thống; FE hỏi người dùng), dừng 1 lần cho người dùng duyệt thiết kế, rồi triển khai Red-Green-Refactor liền mạch tới cuối. Dùng khi người dùng gọi /c-bdd-tdd.
effort: max
---

# c-bdd-tdd — triển khai theo BDD / TDD

Chỉ dừng hỏi ở: chọn loại test cho FE (Bước 1), cổng duyệt thiết kế (cuối Bước 2), và khi yêu cầu không đủ rõ để viết
test. Còn lại chạy liền mạch, người dùng review kết quả cuối.

## Hạ tầng test

Vị trí file, thư viện, lệnh chạy, cách dựng service / mock trong test là của từng project → đọc từ CLAUDE.md của
workspace / repo (và ví dụ mẫu project chỉ định). Không có → hỏi người dùng, không tự dựng hạ tầng mới. CLAUDE.md của
workspace và của repo nói khác nhau về cùng 1 việc → hỏi.

## Bước 0 — File task

Tạo `.claude/task/<tên>.md` với checklist Bước 1–9 (BE và FE mỗi bên 1 section riêng nếu làm cả hai). Đánh `[x]` ngay
sau từng bước, kèm file đã tạo / sửa và kết quả RED / GREEN — đây là điểm resume khi phiên bị ngắt.

## Bước 1 — Phạm vi, loại test, rule

- Phân loại: API, dữ liệu, rule nghiệp vụ, quyền, tính toán server → BE; màn hình, hiển thị, tương tác, validate client
  → FE; "tính năng cho người dùng" chưa rõ tầng → cả hai. Cả hai → BE trước (đủ Bước 2–8), FE sau gọi thẳng API BE vừa
  GREEN.
- Loại test:
  - BE, luồng nghiệp vụ người dùng trực tiếp thao tác → BDD (`.feature` + steps).
  - BE, logic hệ thống / API nội bộ người dùng không trực tiếp thao tác → chỉ TDD (unit spec), không `.feature`.
  - FE → **hỏi người dùng**: BDD, TDD hay không viết test. Không tự chọn, không tự tạo.
- Nạp rule và hiện trạng như `c-task` Bước 1 (`arch-follow` nếu có `.claude/feature/`, BDD / TDD đang có của vùng
  liên quan, CLAUDE.md / rules) — không dựa vào memory để biết thiết kế / nghiệp vụ.

## Bước 2 — Viết đặc tả test

- BDD: viết `.feature` (tiếng Việt, Given / When / Then) từ yêu cầu đã chốt + `business.md` / `glossary.md` nếu có.
  **Không đọc code trước khi viết `.feature`.** Gồm case phụ (lỗi, biên) yêu cầu có ngụ ý.
  - Ngày so với thời điểm thật (tương lai, tới hạn, ân hạn) viết dạng "hôm nay ± N", tính trong step; ngày chỉ là dữ
    liệu thì cố định.
  - "Đã có N <bản ghi>" chỉ đếm bản ghi chưa xoá (mềm / cứng).
- TDD-only: liệt kê các case sẽ test (tên case + kỳ vọng).
- **Cổng duyệt thiết kế (bắt buộc dừng)** — trình bày gộp 1 lần: file đặc tả vừa viết; đề xuất sửa `business.md` nếu
  đổi / thêm nguyên tắc nghiệp vụ (trước → sau); phần công khai sẽ thêm / đổi (`<Class>.<tên>(<tham số>): <kiểu>` —
  1 dòng nghĩa — feature sở hữu), thứ dùng lại (lý do cùng mục đích) / viết mới, quan hệ mới hoặc chỗ làm khác mã luật.
  Chờ duyệt / sửa. Được duyệt mới ghi `business.md` và sang Bước 3.

## Bước 3 — Viết test ở trạng thái RED

- Từ bước này mới đọc code (mẫu test, chữ ký cần gọi).
- Ưu tiên test thẳng hàm / class chứa logic (domain, service, facade), không đi qua controller / framework — tầng đó
  có guard, chặn quyền phức tạp làm test khó dựng và khó đọc. Chỉ test qua controller / HTTP khi chính logic cần kiểm
  nằm ở tầng đó.
- Mặc định mock mọi hệ thống ngoài (DB, Redis, hàng đợi, cổng thanh toán...). Chỉ nối hệ thống thật (theo hạ tầng test
  thật project quy định) khi mock quá khó dựng đúng hành vi, hoặc khi mục đích của test là kiểm với hệ thống thật — ghi
  rõ lý do trong file task.
- Chữ ký mới / phức tạp: thiết kế chữ ký → viết stub rỗng (ném "not implemented" hoặc trả sai) đủ compile → viết test
  gọi stub. Không viết logic thật trước khi có RED.
- Nhiều vấn đề / case liên quan trong 1 lần → viết RED cho tất cả trước, rồi mới sửa từng cái; không xen viết-sửa-viết.

## Bước 4 — Chạy, xác nhận RED

Chạy đúng file test vừa viết. Fail phải đúng lý do (thiếu logic), không phải lỗi cú pháp / cấu hình — sai thì sửa Bước
2–3. Không đạt được RED cho 1 case → dừng, báo người dùng vướng ở đâu; không chuyển sang viết logic trước.

## Bước 5 — Code tối thiểu để GREEN

Theo rule đã nạp và `arch-follow` (phần công khai đúng như đã duyệt ở cổng thiết kế).

## Bước 6 — Chạy, xác nhận GREEN

## Bước 7 — Refactor

Dọn tên, tách hàm mà không đổi hành vi; chạy lại test vừa viết sau mỗi lần refactor.

## Bước 8 — Regression

- Chạy toàn bộ test suite liên quan tới module / domain vừa sửa (không chỉ test mới viết). Test nối hệ thống thật chạy
  tuần tự.
- Sửa test cũ bị vỡ: chỉ thêm / sửa khai báo, mock, trường còn thiếu — không đổi Given / When / Then hay assertion. Cần
  đổi hành vi test cũ → hỏi người dùng.
- Sửa bug → scenario / test tái hiện bug được giữ lại vĩnh viễn.

## Bước 9 — Báo cáo

- Đặc tả đã viết, code đã tạo / sửa, kết quả RED → GREEN → regression (BE / FE tách riêng nếu làm cả hai), việc còn lại.
- Bước cuối task của `arch-follow` (cập nhật `codebase.md`, tự kiểm khi đủ điều kiện) chạy trước khi báo cáo.

## Lưu ý

- Không bỏ Bước 4 / 6 dù chắc chắn.
- Mỗi lần chạy ứng với 1 yêu cầu; không gộp các yêu cầu không liên quan.
- Typecheck / format theo đúng quy định project (CLAUDE.md).
