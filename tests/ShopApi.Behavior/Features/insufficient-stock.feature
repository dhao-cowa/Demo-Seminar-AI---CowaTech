Feature: Đơn đặt khi kho không đủ hàng — đánh dấu lỗi để chăm sóc khách hàng liên hệ

  # Có hai nguyên nhân khiến một đơn không giao được vì thiếu hàng:
  #  - Số liệu tồn giữa kho và phần mềm bị lệch.
  #  - Phần mềm có lỗi: lẽ ra không được nhận đơn vì không đủ hàng nhưng vẫn xác nhận đã nhận.
  # Ở cả hai trường hợp, đơn phải được đánh dấu lỗi và hiện trên màn hình lỗi của bộ phận chăm sóc khách hàng,
  # để bộ phận này liên hệ xử lý riêng với khách.

  Background:
    Given cửa hàng có các mặt hàng sau:
      | Tên     | Giá       | Tồn |
      | Máy ảnh | 1.000.000 | 3   |

  Scenario: Đặt vượt số lượng tồn → đơn đánh dấu lỗi, không trừ tồn, hiện ở màn hình chăm sóc khách hàng
    When khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 4        |
    Then đơn ở trạng thái lỗi với lý do chứa "Kho không đủ hàng"
    And tồn kho của "Máy ảnh" là 3
    And màn hình chăm sóc khách hàng có đơn lỗi của khách "An"

  Scenario: Đặt đủ số lượng tồn → đơn được nhận bình thường
    When khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 2        |
    Then đơn được nhận
    And tồn kho của "Máy ảnh" là 1
    And màn hình chăm sóc khách hàng không có đơn lỗi nào

  Scenario: Đặt đúng bằng số lượng tồn → vẫn được nhận, tồn về 0
    When khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 3        |
    Then đơn được nhận
    And tồn kho của "Máy ảnh" là 0

  Scenario: Hàng đã được khách khác lấy → đơn đặt sau bị đánh dấu lỗi, đơn đặt trước vẫn bình thường
    When khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 2        |
    And khách "Bình" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 2        |
    Then đơn ở trạng thái lỗi với lý do chứa "Kho không đủ hàng"
    And màn hình chăm sóc khách hàng có đơn lỗi của khách "Bình"
    And màn hình chăm sóc khách hàng không có đơn lỗi của khách "An"

  Scenario: Đơn bị đánh dấu lỗi → không dùng lượt voucher
    Given có voucher:
      | Mã     | Loại | Giá trị | Đơn tối thiểu | Giảm tối đa | Lượt dùng | Hết hạn sau (ngày) |
      | GIAM10 | %    | 10      | 0             |             | 1         |                    |
    When khách "An" đặt đơn dùng voucher "GIAM10" gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 4        |
    Then đơn ở trạng thái lỗi với lý do chứa "Kho không đủ hàng"
    And voucher "GIAM10" đã dùng 0 lượt

  # Phần mềm tưởng còn hàng nên đã nhận đơn, nhưng kho báo thực tế thiếu hàng.
  Scenario: Kho báo số liệu thực tế lệch với phần mềm → đơn đã nhận bị đánh dấu lỗi
    When khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Máy ảnh  | 2        |
    Then đơn được nhận
    When kho báo lệch số liệu cho đơn gần nhất với lý do "Kho thực tế thiếu hàng"
    Then đơn gần nhất ở trạng thái lỗi với lý do chứa "Kho thực tế thiếu hàng"
    And màn hình chăm sóc khách hàng có đơn lỗi của khách "An"
