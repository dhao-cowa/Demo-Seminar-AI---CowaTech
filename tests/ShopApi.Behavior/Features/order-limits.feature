Feature: Giới hạn mua hàng — tối đa 4 sản phẩm mỗi hoá đơn, mỗi sản phẩm tối đa 4 cái

  # Các mặt hàng đang khan hiếm nên cần hạn chế đầu cơ (giới hạn số cái của mỗi sản phẩm).
  # Hoá đơn hiện chỉ in được 4 dòng do giới hạn của các công cụ hỗ trợ xung quanh (giới hạn số sản phẩm của mỗi hoá đơn).

  Background:
    Given cửa hàng có các mặt hàng sau:
      | Tên       | Giá     | Tồn |
      | Bàn phím  | 100.000 | 100 |
      | Chuột     | 100.000 | 100 |
      | Tai nghe  | 100.000 | 100 |
      | Lót chuột | 100.000 | 100 |
      | Webcam    | 100.000 | 100 |

  Scenario: Mua đúng 4 sản phẩm, mỗi sản phẩm 4 cái → đơn được nhận
    When khách "An" đặt đơn gồm:
      | Mặt hàng  | Số lượng |
      | Bàn phím  | 4        |
      | Chuột     | 4        |
      | Tai nghe  | 4        |
      | Lót chuột | 4        |
    Then đơn được nhận
    And tiền hàng là 1.600.000đ

  Scenario: Mua 5 sản phẩm khác nhau → từ chối, không trừ tồn kho
    When khách "An" đặt đơn gồm:
      | Mặt hàng  | Số lượng |
      | Bàn phím  | 1        |
      | Chuột     | 1        |
      | Tai nghe  | 1        |
      | Lót chuột | 1        |
      | Webcam    | 1        |
    Then đơn bị từ chối với thông báo chứa "tối đa 4 sản phẩm"
    And tồn kho của "Webcam" là 100

  Scenario Outline: Số lượng mua của một sản phẩm không hợp lệ → từ chối, không trừ tồn kho
    When khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng   |
      | Bàn phím | <Số lượng> |
    Then đơn bị từ chối với thông báo chứa "<Thông báo>"
    And tồn kho của "Bàn phím" là 100

    Examples:
      | Số lượng | Thông báo    |
      | 5        | tối đa 4 cái |
      | 0        | lớn hơn 0    |
      | -1       | lớn hơn 0    |

  Scenario: Đơn không có sản phẩm nào → từ chối
    When khách "An" đặt đơn trống
    Then đơn bị từ chối với thông báo chứa "ít nhất một sản phẩm"

  # Chia cùng một sản phẩm thành nhiều dòng sẽ lách được giới hạn số cái, nên không cho phép.
  Scenario: Cùng một sản phẩm tách thành nhiều dòng → từ chối
    When khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Bàn phím | 3        |
      | Bàn phím | 3        |
    Then đơn bị từ chối với thông báo chứa "một lần"
