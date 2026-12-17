# Kiến trúc: shared

> Trạng thái: NHÁP
> Mô tả: Shared kernel dùng chung cho Domain / Application của mọi feature: `DomainException`. Không chứa nghiệp vụ, không chứa code vòng ngoài.
> Mã: SHARED

## Phạm vi
- src/ShopApi/Shared/**

## Kiến trúc
- [SHARED-AD-1] shared chỉ chứa thứ dùng chung cho vòng trong, không có nghiệp vụ: `DomainException`.
- [SHARED-AD-2] shared không tham chiếu feature nào và không tham chiếu vòng ngoài.
- [SHARED-AD-3] Entity nằm trong Domain của feature sở hữu; DTO HTTP, lưu trữ, khởi động app nằm ở vòng ngoài (REPO-AD-1…4), không ở shared.

## Quy ước code
- [SHARED-QU-1] <quy ước, giới hạn ghi thẳng trong dòng>

## Chờ chốt
