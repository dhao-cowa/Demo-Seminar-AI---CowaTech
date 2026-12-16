Feature: Tính giá hoá đơn — tổng thanh toán = tiền hàng + thuế − giảm giá

  # Tiền hàng là tổng của (đơn giá × số lượng), tức tổng tiền chưa giảm giá.
  # Thuế là 10% của tiền hàng, làm tròn đến đồng.
  # Giảm giá theo % được tính trên số tiền đã áp thuế (tiền hàng + thuế); giảm giá theo số tiền là đúng số tiền của voucher.
  # Giảm giá không vượt quá số tiền đã áp thuế, nên tổng thanh toán không bao giờ âm.
  # Đơn tối thiểu của voucher so với tiền hàng chưa thuế.

  Background:
    Given cửa hàng có các mặt hàng sau:
      | Tên     | Giá       | Tồn |
      | Máy ảnh | 1.000.000 | 100 |
      | Thẻ nhớ | 20.000    | 100 |
      | Dây cáp | 12.345    | 100 |

  # ---------- Không dùng voucher ----------

  Scenario: Đơn không dùng voucher → chỉ cộng thuế 10%
    When khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Then đơn được nhận
    And hoá đơn có các khoản tiền sau:
      | Tiền hàng | Thuế    | Giảm giá | Tổng thanh toán |
      | 1.000.000 | 100.000 | 0        | 1.100.000       |

  Scenario: Đơn nhiều dòng → tiền hàng là tổng của đơn giá nhân số lượng ở mọi dòng
    When khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 2        |
      | Thẻ nhớ  | 3        |
    Then hoá đơn có các khoản tiền sau:
      | Tiền hàng | Thuế    | Giảm giá | Tổng thanh toán |
      | 2.060.000 | 206.000 | 0        | 2.266.000       |

  # Thuế của 12.345đ là 1.234,5đ; 0,5 làm tròn lên.
  Scenario: Thuế lẻ → làm tròn đến đồng
    When khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Dây cáp  | 1        |
    Then hoá đơn có các khoản tiền sau:
      | Tiền hàng | Thuế  | Giảm giá | Tổng thanh toán |
      | 12.345    | 1.235 | 0        | 13.580          |

  # ---------- Dùng voucher ----------

  # Giảm 10% của số tiền đã áp thuế: 10% của 1.100.000đ = 110.000đ.
  Scenario: Voucher giảm theo % → giảm tính trên số tiền đã áp thuế
    Given có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | GIAM10 | %    | 10      | 0             |             | 5         |                    |
    When khách "An" đặt đơn dùng voucher "GIAM10" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Then hoá đơn có các khoản tiền sau:
      | Tiền hàng | Thuế    | Giảm giá | Tổng thanh toán |
      | 1.000.000 | 100.000 | 110.000  | 990.000         |

  Scenario: Voucher giảm theo % có giảm tối đa → không giảm quá mức đó
    Given có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | MAX50K | %    | 10      | 100.000       | 50.000      | 5         |                    |
    When khách "An" đặt đơn dùng voucher "MAX50K" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Then hoá đơn có các khoản tiền sau:
      | Tiền hàng | Thuế    | Giảm giá | Tổng thanh toán |
      | 1.000.000 | 100.000 | 50.000   | 1.050.000       |

  Scenario: Voucher giảm số tiền → trừ đúng số tiền của voucher
    Given có voucher:
      | Mã     | Loại    | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | TRU50K | Số tiền | 50.000  | 0             |             | 5         |                    |
    When khách "An" đặt đơn dùng voucher "TRU50K" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Then hoá đơn có các khoản tiền sau:
      | Tiền hàng | Thuế    | Giảm giá | Tổng thanh toán |
      | 1.000.000 | 100.000 | 50.000   | 1.050.000       |

  # Số tiền đã áp thuế chỉ có 22.000đ nên chỉ giảm tối đa 22.000đ, tổng thanh toán bằng 0 chứ không âm.
  Scenario: Voucher giảm số tiền lớn hơn đơn hàng → chỉ giảm tối đa bằng số tiền đã áp thuế
    Given có voucher:
      | Mã     | Loại    | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | TRU50K | Số tiền | 50.000  | 0             |             | 5         |                    |
    When khách "An" đặt đơn dùng voucher "TRU50K" gồm:
      | Mặt hàng | Số lượng |
      | Thẻ nhớ  | 1        |
    Then hoá đơn có các khoản tiền sau:
      | Tiền hàng | Thuế  | Giảm giá | Tổng thanh toán |
      | 20.000    | 2.000 | 22.000   | 0               |

  Scenario: Dùng voucher → trừ một lượt dùng
    Given có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | GIAM10 | %    | 10      | 0             |             | 3         |                    |
    When khách "An" đặt đơn dùng voucher "GIAM10" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Then đơn được nhận
    And voucher "GIAM10" đã dùng 1 lượt

  Scenario: Xem trước voucher → kết quả giống đơn thật, không trừ lượt
    Given có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | GIAM10 | %    | 10      | 0             |             | 3         |                    |
    When khách xem trước voucher "GIAM10" cho đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Then kết quả xem trước là hợp lệ
    And hoá đơn có các khoản tiền sau:
      | Tiền hàng | Thuế    | Giảm giá | Tổng thanh toán |
      | 1.000.000 | 100.000 | 110.000  | 990.000         |
    And voucher "GIAM10" đã dùng 0 lượt

  # ---------- Voucher không dùng được: đơn bị từ chối, không trừ lượt ----------

  Scenario: Mã voucher không tồn tại → đơn bị từ chối
    When khách "An" đặt đơn dùng voucher "KHONGCO" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Then đơn bị từ chối với thông báo chứa "không tồn tại"

  Scenario: Đơn chưa đủ đơn tối thiểu → không dùng được voucher, không trừ lượt
    Given có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | TOITHI | %    | 10      | 2.000.000     |             | 5         |                    |
    When khách "An" đặt đơn dùng voucher "TOITHI" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Then đơn bị từ chối với thông báo chứa "Đơn tối thiểu"
    And voucher "TOITHI" đã dùng 0 lượt

  # Tiền hàng 1.000.000đ (tổng đã gồm thuế là 1.100.000đ) thấp hơn đơn tối thiểu 1.050.000đ: bị từ chối,
  # vì đơn tối thiểu so với tiền hàng chưa thuế.
  Scenario: Đơn tối thiểu tính trên tiền hàng chưa thuế → tiền hàng thấp hơn thì từ chối dù tổng đã gồm thuế đủ
    Given có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | TOITHI | %    | 10      | 1.050.000     |             | 5         |                    |
    When khách "An" đặt đơn dùng voucher "TOITHI" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Then đơn bị từ chối với thông báo chứa "Đơn tối thiểu"

  Scenario: Voucher đã hết hạn → đơn bị từ chối
    Given có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | GIAM10 | %    | 10      | 0             |             | 5         | 5                  |
    And thời gian đã trôi qua 6 ngày
    When khách "An" đặt đơn dùng voucher "GIAM10" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Then đơn bị từ chối với thông báo chứa "hết hạn"

  Scenario: Voucher đã hết lượt dùng → đơn bị từ chối
    Given có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | GIAM10 | %    | 10      | 0             |             | 1         |                    |
    And khách "An" đã đặt đơn dùng voucher "GIAM10" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    When khách "Bình" đặt đơn dùng voucher "GIAM10" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Then đơn bị từ chối với thông báo chứa "hết lượt"
