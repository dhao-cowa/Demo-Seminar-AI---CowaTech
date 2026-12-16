# language: vi
Tính năng: Khách hàng VIP
  Khách mua liên tục nhiều hoá đơn với số tiền lớn thì được đưa vào diện theo dõi khách VIP,
  để chăm sóc đặc biệt và có chương trình khuyến mãi.
  Quy ước đang áp dụng (cần BA xác nhận):
  - Phải thoả cả hai điều kiện: hơn 10 hoá đơn VÀ tổng số tiền hơn 1 tỷ đồng.
  - "Trong 1 tháng" tính theo 30 ngày gần nhất tính lùi từ thời điểm xem.
  - Số tiền là tổng thanh toán (sau thuế và giảm giá) của các hoá đơn được nhận.
  - Đơn bị đánh dấu lỗi không được tính.
  - Khách được nhận diện theo tên khách trên đơn.

  Bối cảnh:
    Cho cửa hàng có các mặt hàng sau:
      | Tên        | Giá        | Tồn |
      | Đồng hồ    | 25.000.000 | 100 |
      | Ốp lưng    | 100.000    | 100 |
      | Đồng hồ hiếm | 25.000.000 | 40 |

  Tình huống: Khách có hơn 10 hoá đơn và hơn 1 tỷ trong 30 ngày là khách VIP
    Khi khách "An" lần lượt đặt 11 đơn, cách nhau 1 ngày, mỗi đơn gồm:
      | Mặt hàng | Số lượng |
      | Đồng hồ  | 4        |
    Thì khách "An" nằm trong danh sách khách VIP

  Tình huống: Đúng 10 hoá đơn thì chưa phải khách VIP dù tổng tiền vượt 1 tỷ
    Khi khách "An" lần lượt đặt 10 đơn, cách nhau 1 ngày, mỗi đơn gồm:
      | Mặt hàng | Số lượng |
      | Đồng hồ  | 4        |
    Thì khách "An" không nằm trong danh sách khách VIP

  Tình huống: Nhiều hơn 10 hoá đơn nhưng tổng tiền không vượt 1 tỷ thì chưa phải khách VIP
    Khi khách "An" lần lượt đặt 11 đơn, cách nhau 1 ngày, mỗi đơn gồm:
      | Mặt hàng | Số lượng |
      | Ốp lưng  | 4        |
    Thì khách "An" không nằm trong danh sách khách VIP

  Tình huống: Các hoá đơn cũ hơn 30 ngày không được tính
    Khi khách "An" lần lượt đặt 11 đơn, cách nhau 1 ngày, mỗi đơn gồm:
      | Mặt hàng | Số lượng |
      | Đồng hồ  | 4        |
    Và thời gian trôi qua 22 ngày
    Thì khách "An" không nằm trong danh sách khách VIP

  Tình huống: Đơn bị đánh dấu lỗi không được tính vào số hoá đơn
    Khi khách "An" lần lượt đặt 11 đơn, cách nhau 1 ngày, mỗi đơn gồm:
      | Mặt hàng     | Số lượng |
      | Đồng hồ hiếm | 4        |
    Thì khách "An" không nằm trong danh sách khách VIP

  Tình huống: Hoá đơn của hai khách khác nhau không cộng dồn cho nhau
    Khi khách "An" lần lượt đặt 6 đơn, cách nhau 1 ngày, mỗi đơn gồm:
      | Mặt hàng | Số lượng |
      | Đồng hồ  | 4        |
    Và khách "Bình" lần lượt đặt 6 đơn, cách nhau 1 ngày, mỗi đơn gồm:
      | Mặt hàng | Số lượng |
      | Đồng hồ  | 4        |
    Thì khách "An" không nằm trong danh sách khách VIP
    Và khách "Bình" không nằm trong danh sách khách VIP
