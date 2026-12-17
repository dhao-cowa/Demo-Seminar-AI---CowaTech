# Nghiệp vụ: customer-care

> Cập nhật: 2026-12-17

## Nguyên tắc
- Đơn bị đánh dấu lỗi (thiếu hàng lúc đặt hoặc kho báo lệch sau đó) hiện trên màn hình chăm sóc khách hàng để bộ phận này liên hệ riêng với khách.
- Kho báo số liệu thực tế lệch thì một đơn đã nhận có thể bị đánh dấu lỗi.
- Khách mua nhiều hoá đơn với tổng tiền lớn trong khoảng thời gian gần đây được theo dõi là khách VIP; ngưỡng cụ thể nằm trong BDD.
- Danh sách VIP cho biết số đơn và tổng tiền của từng khách, xếp theo tổng tiền giảm dần.
- Chỉ đơn được nhận mới tính vào VIP; khách được nhận diện theo tên.
- Danh sách VIP tính lại mỗi lần xem, không lưu, không có việc gỡ VIP.

## Chờ chốt
- [ ] Q1. BA xác nhận các quy ước VIP: phải thoả cả hai điều kiện ("và"), "1 tháng" là 30 ngày gần nhất tính lùi từ lúc xem, số tiền là tổng thanh toán của đơn, đơn lỗi không tính, nhận diện theo tên không phân biệt hoa thường và bỏ khoảng trắng hai đầu.
