Feature: Khách hàng VIP — nhiều hoá đơn, số tiền lớn → theo dõi để chăm sóc đặc biệt

  # Khách mua liên tục nhiều hoá đơn với số tiền lớn thì được đưa vào diện theo dõi khách VIP,
  # để chăm sóc đặc biệt và có chương trình khuyến mãi.
  # Quy ước đang áp dụng (cần BA xác nhận):
  #  - Phải thoả cả hai điều kiện: hơn 10 hoá đơn VÀ tổng số tiền hơn 1 tỷ đồng.
  #  - "Trong 1 tháng" tính theo 30 ngày gần nhất tính lùi từ thời điểm xem.
  #  - Số tiền là tổng thanh toán (sau thuế và giảm giá) của các hoá đơn được nhận.
  #  - Đơn bị đánh dấu lỗi không được tính.
  #  - Khách được nhận diện theo tên khách trên đơn.

  Background:
    Given cửa hàng có các mặt hàng sau:
      | Tên          | Giá        | Tồn |
      | Đồng hồ      | 25.000.000 | 100 |
      | Ốp lưng      | 100.000    | 100 |
      | Đồng hồ hiếm | 25.000.000 | 40  |

  Scenario: Hơn 10 hoá đơn và hơn 1 tỷ trong 30 ngày → là khách VIP
    Given khách "An" đã lần lượt đặt 11 đơn, cách nhau 1 ngày, mỗi đơn gồm:
      | Mặt hàng | Số lượng |
      | Đồng hồ  | 4        |
    When bộ phận chăm sóc khách hàng xem danh sách khách VIP
    Then khách "An" nằm trong danh sách khách VIP

  Scenario: Đúng 10 hoá đơn → chưa là khách VIP dù tổng tiền vượt 1 tỷ
    Given khách "An" đã lần lượt đặt 10 đơn, cách nhau 1 ngày, mỗi đơn gồm:
      | Mặt hàng | Số lượng |
      | Đồng hồ  | 4        |
    When bộ phận chăm sóc khách hàng xem danh sách khách VIP
    Then khách "An" không nằm trong danh sách khách VIP

  Scenario: Hơn 10 hoá đơn nhưng tổng tiền không vượt 1 tỷ → chưa là khách VIP
    Given khách "An" đã lần lượt đặt 11 đơn, cách nhau 1 ngày, mỗi đơn gồm:
      | Mặt hàng | Số lượng |
      | Ốp lưng  | 4        |
    When bộ phận chăm sóc khách hàng xem danh sách khách VIP
    Then khách "An" không nằm trong danh sách khách VIP

  Scenario: Hoá đơn cũ hơn 30 ngày → không được tính
    Given khách "An" đã lần lượt đặt 11 đơn, cách nhau 1 ngày, mỗi đơn gồm:
      | Mặt hàng | Số lượng |
      | Đồng hồ  | 4        |
    And thời gian đã trôi qua 22 ngày
    When bộ phận chăm sóc khách hàng xem danh sách khách VIP
    Then khách "An" không nằm trong danh sách khách VIP

  # Tồn "Đồng hồ hiếm" chỉ đủ cho 10 đơn đầu (40 cái); đơn thứ 11 bị đánh dấu lỗi nên chỉ còn 10 đơn được tính.
  Scenario: Đơn bị đánh dấu lỗi → không tính vào số hoá đơn
    Given khách "An" đã lần lượt đặt 11 đơn, cách nhau 1 ngày, mỗi đơn gồm:
      | Mặt hàng     | Số lượng |
      | Đồng hồ hiếm | 4        |
    When bộ phận chăm sóc khách hàng xem danh sách khách VIP
    Then khách "An" không nằm trong danh sách khách VIP

  Scenario: Hoá đơn của hai khách khác nhau → không cộng dồn cho nhau
    Given khách "An" đã lần lượt đặt 6 đơn, cách nhau 1 ngày, mỗi đơn gồm:
      | Mặt hàng | Số lượng |
      | Đồng hồ  | 4        |
    And khách "Bình" đã lần lượt đặt 6 đơn, cách nhau 1 ngày, mỗi đơn gồm:
      | Mặt hàng | Số lượng |
      | Đồng hồ  | 4        |
    When bộ phận chăm sóc khách hàng xem danh sách khách VIP
    Then khách "An" không nằm trong danh sách khách VIP
    And khách "Bình" không nằm trong danh sách khách VIP
