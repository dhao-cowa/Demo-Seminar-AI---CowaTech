# language: vi
Tính năng: Đơn đặt khi kho không đủ hàng
  Có hai nguyên nhân khiến một đơn không giao được vì thiếu hàng:
  - Số liệu tồn giữa kho và phần mềm bị lệch.
  - Phần mềm có lỗi: lẽ ra không được nhận đơn vì không đủ hàng nhưng vẫn xác nhận đã nhận.
  Ở cả hai trường hợp, đơn phải được đánh dấu lỗi và hiện trên màn hình lỗi của bộ phận chăm sóc khách hàng,
  để bộ phận này liên hệ xử lý riêng với khách.

  Bối cảnh:
    Cho cửa hàng có các mặt hàng sau:
      | Tên     | Giá       | Tồn |
      | Máy ảnh | 1.000.000 | 3   |

  Tình huống: Đặt vượt số lượng tồn thì đơn bị đánh dấu lỗi để chăm sóc khách hàng liên hệ
    Khi khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 4        |
    Thì đơn ở trạng thái lỗi với lý do chứa "Kho không đủ hàng"
    Và tồn kho của "Máy ảnh" là 3
    Và màn hình chăm sóc khách hàng có đơn lỗi của khách "An"

  Tình huống: Đặt đủ số lượng tồn thì đơn được nhận bình thường
    Khi khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 2        |
    Thì đơn được nhận
    Và tồn kho của "Máy ảnh" là 1
    Và màn hình chăm sóc khách hàng không có đơn lỗi nào

  Tình huống: Đặt đúng bằng số lượng tồn thì vẫn được nhận
    Khi khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 3        |
    Thì đơn được nhận
    Và tồn kho của "Máy ảnh" là 0

  Tình huống: Khách đặt sau khi hàng đã được khách khác lấy thì đơn bị đánh dấu lỗi
    Khi khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 2        |
    Và khách "Bình" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 2        |
    Thì đơn ở trạng thái lỗi với lý do chứa "Kho không đủ hàng"
    Và màn hình chăm sóc khách hàng có đơn lỗi của khách "Bình"
    Và màn hình chăm sóc khách hàng không có đơn lỗi của khách "An"

  Tình huống: Đơn bị đánh dấu lỗi thì không dùng lượt voucher
    Cho có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | GIAM10 | %    | 10      | 0             |             | 1         |                    |
    Khi khách "An" đặt đơn dùng voucher "GIAM10" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 4        |
    Thì đơn ở trạng thái lỗi với lý do chứa "Kho không đủ hàng"
    Và voucher "GIAM10" đã dùng 0 lượt

  Tình huống: Kho báo số liệu thực tế lệch với phần mềm thì đơn đã nhận bị đánh dấu lỗi
    Khi khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 2        |
    Thì đơn được nhận
    Khi kho báo lệch số liệu cho đơn gần nhất với lý do "Kho thực tế thiếu hàng"
    Thì đơn gần nhất ở trạng thái lỗi với lý do chứa "Kho thực tế thiếu hàng"
    Và màn hình chăm sóc khách hàng có đơn lỗi của khách "An"
