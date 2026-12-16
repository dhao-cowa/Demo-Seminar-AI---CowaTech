# language: vi
Tính năng: Giới hạn mua hàng
  Các mặt hàng đang khan hiếm nên cần hạn chế đầu cơ, và hoá đơn hiện chỉ in được 4 dòng
  (giới hạn của các công cụ hỗ trợ xung quanh).
  Vì vậy mỗi hoá đơn có tối đa 4 sản phẩm (mỗi sản phẩm một dòng), mỗi sản phẩm mua tối đa 4 cái.

  Bối cảnh:
    Cho cửa hàng có các mặt hàng sau:
      | Tên       | Giá     | Tồn |
      | Bàn phím  | 100.000 | 100 |
      | Chuột     | 100.000 | 100 |
      | Tai nghe  | 100.000 | 100 |
      | Lót chuột | 100.000 | 100 |
      | Webcam    | 100.000 | 100 |

  Tình huống: Mua đúng 4 sản phẩm, mỗi sản phẩm 4 cái thì được nhận
    Khi khách "An" đặt đơn gồm:
      | Mặt hàng  | Số lượng |
      | Bàn phím  | 4        |
      | Chuột     | 4        |
      | Tai nghe  | 4        |
      | Lót chuột | 4        |
    Thì đơn được nhận
    Và tiền hàng là 1.600.000đ

  Tình huống: Mua 5 sản phẩm khác nhau thì bị từ chối
    Khi khách "An" đặt đơn gồm:
      | Mặt hàng  | Số lượng |
      | Bàn phím  | 1        |
      | Chuột     | 1        |
      | Tai nghe  | 1        |
      | Lót chuột | 1        |
      | Webcam    | 1        |
    Thì đơn bị từ chối với thông báo chứa "tối đa 4 sản phẩm"
    Và tồn kho của "Webcam" là 100

  Khung tình huống: Số lượng mua của một sản phẩm không hợp lệ thì bị từ chối
    Khi khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng   |
      | Bàn phím | <Số lượng> |
    Thì đơn bị từ chối với thông báo chứa "<Thông báo>"
    Và tồn kho của "Bàn phím" là 100

    Dữ liệu:
      | Số lượng | Thông báo    |
      | 5        | tối đa 4 cái |
      | 0        | lớn hơn 0    |
      | -1       | lớn hơn 0    |

  Tình huống: Đơn không có sản phẩm nào thì bị từ chối
    Khi khách "An" đặt đơn trống
    Thì đơn bị từ chối với thông báo chứa "ít nhất một sản phẩm"

  Tình huống: Cùng một sản phẩm không được tách thành nhiều dòng để lách giới hạn số cái
    Khi khách "An" đặt đơn gồm:
      | Mặt hàng | Số lượng |
      | Bàn phím | 3        |
      | Bàn phím | 3        |
    Thì đơn bị từ chối với thông báo chứa "một lần"
