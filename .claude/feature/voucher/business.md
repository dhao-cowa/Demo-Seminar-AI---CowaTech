# Nghiệp vụ: voucher

> Cập nhật: 2026-12-17

## Nguyên tắc
- Chỉ tạo được voucher khi dữ liệu thoả bộ luật tạo (mã, giá trị theo loại, số lượt, đơn tối thiểu, giảm tối đa, hết hạn); từng giới hạn nằm trong TDD.
- Đơn tối thiểu, giảm tối đa, hết hạn không bắt buộc; bỏ trống nghĩa là không giới hạn (không có đơn tối thiểu, không giới hạn tiền giảm, không bao giờ hết hạn).
- Giảm tối đa không được vượt đơn tối thiểu.
- Voucher dùng được cho một đơn khi cùng lúc: mã tồn tại, chưa hết hạn, còn lượt, tiền hàng chưa thuế đạt đơn tối thiểu.
- Xem trước voucher cho kết quả giống đơn thật và không trừ lượt.
- Mỗi đơn được nhận có dùng voucher thì trừ một lượt; đơn bị đánh dấu lỗi không trừ.
- Chỉ admin được tạo voucher
## Chờ chốt
- [ ] Q1. Có cấm tạo trùng mã voucher không? (điểm yếu cố ý của nhánh `main`, chưa sửa)
- [ ] Q2. BA xác nhận: đơn tối thiểu so với tiền hàng chưa thuế (chưa gồm thuế).
- [ ] Q3. Xác nhận: đơn tối thiểu bằng 0 vẫn tính là "có giá trị" khi so với giảm tối đa (chỉ bỏ trống mới là không có).
