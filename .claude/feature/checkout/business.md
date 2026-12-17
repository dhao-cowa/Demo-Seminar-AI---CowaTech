# Nghiệp vụ: checkout

> Cập nhật: 2026-12-17

## Nguyên tắc
- Mỗi hoá đơn giới hạn số sản phẩm khác nhau và số cái của mỗi sản phẩm (chống đầu cơ, giới hạn in hoá đơn); một sản phẩm không được tách thành nhiều dòng.
- Tiền hàng = tổng (đơn giá × số lượng); tổng thanh toán = tiền hàng + thuế − giảm giá.
- Thuế tính theo tỉ lệ trên tiền hàng; thuế và giảm giá làm tròn đến đồng.
- Giảm theo % tính trên số tiền đã áp thuế và không vượt giảm tối đa (nếu có); giảm theo số tiền là đúng số tiền của voucher.
- Giảm giá không vượt số tiền đã áp thuế, nên tổng không bao giờ âm.
- Sản phẩm trong đơn phải tồn tại; dữ liệu sai hoặc voucher không dùng được thì từ chối, không tạo đơn.
- Mỗi đơn dùng tối đa một voucher.
- Đủ hàng: trừ tồn kho và trừ một lượt voucher.
- Kho không đủ hàng thì vẫn ghi nhận đơn nhưng đánh dấu lỗi kèm lý do, không trừ tồn, không dùng lượt voucher.
- Xem trước giá với voucher cho kết quả giống đơn thật và không trừ lượt.

## Chờ chốt
- [ ] Q1. BA xác nhận quy ước: kho không đủ hàng thì ghi nhận đơn ở trạng thái lỗi (không từ chối), đơn đã đánh dấu lỗi không hoàn lại tồn kho.
- [ ] Q2. BA xác nhận: "4 sản phẩm" là 4 mặt hàng khác nhau trong một hoá đơn.
