# language: vi
Tính năng: Tính giá hoá đơn
  Tổng thanh toán = tiền hàng + thuế − giảm giá.
  - Tiền hàng là tổng của (đơn giá × số lượng) các mặt hàng, tức tổng tiền chưa giảm giá.
  - Thuế là 10% của tiền hàng, làm tròn đến đồng.
  - Giảm giá theo % được tính trên số tiền đã áp thuế (tiền hàng + thuế); giảm giá theo số tiền là đúng số tiền của voucher.
  - Giảm giá không vượt quá số tiền đã áp thuế, nên tổng thanh toán không bao giờ âm.
  - Đơn tối thiểu của voucher so với tiền hàng chưa thuế.

  Bối cảnh:
    Cho cửa hàng có các mặt hàng sau:
      | Tên     | Giá       | Tồn |
      | Máy ảnh | 1.000.000 | 100 |
      | Thẻ nhớ | 20.000    | 100 |
      | Dây cáp | 12.345    | 100 |

  # ---------- Không dùng voucher ----------

  Tình huống: Đơn không dùng voucher chỉ cộng thuế 10%
    Khi khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Thì đơn được nhận
    Và tiền hàng là 1.000.000đ
    Và thuế là 100.000đ
    Và giảm giá là 0đ
    Và tổng thanh toán là 1.100.000đ

  Tình huống: Tiền hàng là tổng của đơn giá nhân số lượng ở mọi dòng
    Khi khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 2        |
      | Thẻ nhớ  | 3        |
    Thì tiền hàng là 2.060.000đ
    Và thuế là 206.000đ
    Và tổng thanh toán là 2.266.000đ

  Tình huống: Thuế lẻ được làm tròn đến đồng
    Khi khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Dây cáp  | 1        |
    Thì tiền hàng là 12.345đ
    Và thuế là 1.235đ
    Và tổng thanh toán là 13.580đ

  # ---------- Dùng voucher ----------

  Tình huống: Voucher giảm theo % được tính trên số tiền đã áp thuế
    Cho có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | GIAM10 | %    | 10      | 0             |             | 5         |                    |
    Khi khách "An" đặt đơn dùng voucher "GIAM10" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Thì tiền hàng là 1.000.000đ
    Và thuế là 100.000đ
    Và giảm giá là 110.000đ
    Và tổng thanh toán là 990.000đ

  Tình huống: Voucher giảm theo % có giảm tối đa thì không giảm quá mức đó
    Cho có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | MAX50K | %    | 10      | 100.000       | 50.000      | 5         |                    |
    Khi khách "An" đặt đơn dùng voucher "MAX50K" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Thì giảm giá là 50.000đ
    Và tổng thanh toán là 1.050.000đ

  Tình huống: Voucher giảm số tiền trừ đúng số tiền của voucher
    Cho có voucher:
      | Mã     | Loại    | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | TRU50K | Số tiền | 50.000  | 0             |             | 5         |                    |
    Khi khách "An" đặt đơn dùng voucher "TRU50K" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Thì giảm giá là 50.000đ
    Và tổng thanh toán là 1.050.000đ

  Tình huống: Voucher giảm số tiền lớn hơn đơn hàng thì chỉ giảm tối đa bằng số tiền đã áp thuế
    Cho có voucher:
      | Mã     | Loại    | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | TRU50K | Số tiền | 50.000  | 0             |             | 5         |                    |
    Khi khách "An" đặt đơn dùng voucher "TRU50K" gồm:
      | Mặt hàng | Số lượng |
      | Thẻ nhớ  | 1        |
    Thì tiền hàng là 20.000đ
    Và thuế là 2.000đ
    Và giảm giá là 22.000đ
    Và tổng thanh toán là 0đ

  Tình huống: Dùng voucher thì trừ một lượt dùng
    Cho có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | GIAM10 | %    | 10      | 0             |             | 3         |                    |
    Khi khách "An" đặt đơn dùng voucher "GIAM10" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Thì đơn được nhận
    Và voucher "GIAM10" đã dùng 1 lượt

  Tình huống: Xem trước voucher cho kết quả giống đơn thật
    Cho có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | GIAM10 | %    | 10      | 0             |             | 3         |                    |
    Khi khách xem trước voucher "GIAM10" cho đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Thì kết quả xem trước là hợp lệ
    Và thuế là 100.000đ
    Và giảm giá là 110.000đ
    Và tổng thanh toán là 990.000đ
    Và voucher "GIAM10" đã dùng 0 lượt

  # ---------- Voucher không dùng được: đơn bị từ chối, không trừ lượt ----------

  Tình huống: Mã voucher không tồn tại thì đơn bị từ chối
    Khi khách "An" đặt đơn dùng voucher "KHONGCO" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Thì đơn bị từ chối với thông báo chứa "không tồn tại"

  Tình huống: Đơn chưa đủ đơn tối thiểu thì không dùng được voucher
    Cho có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | TOITHI | %    | 10      | 2.000.000     |             | 5         |                    |
    Khi khách "An" đặt đơn dùng voucher "TOITHI" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Thì đơn bị từ chối với thông báo chứa "Đơn tối thiểu"
    Và voucher "TOITHI" đã dùng 0 lượt

  Tình huống: Đơn tối thiểu so với tiền hàng chưa thuế
    Cho có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | TOITHI | %    | 10      | 1.050.000     |             | 5         |                    |
    Khi khách "An" đặt đơn dùng voucher "TOITHI" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Thì đơn bị từ chối với thông báo chứa "Đơn tối thiểu"

  Tình huống: Voucher đã hết hạn thì đơn bị từ chối
    Cho có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | GIAM10 | %    | 10      | 0             |             | 5         | 5                  |
    Khi thời gian trôi qua 6 ngày
    Và khách "An" đặt đơn dùng voucher "GIAM10" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Thì đơn bị từ chối với thông báo chứa "hết hạn"

  Tình huống: Voucher đã hết lượt dùng thì đơn bị từ chối
    Cho có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | GIAM10 | %    | 10      | 0             |             | 1         |                    |
    Khi khách "An" đặt đơn dùng voucher "GIAM10" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Và khách "Bình" đặt đơn dùng voucher "GIAM10" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 1        |
    Thì đơn bị từ chối với thông báo chứa "hết lượt"
