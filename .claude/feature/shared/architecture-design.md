# Kiến trúc: shared

> Trạng thái: NHÁP
> Mô tả: Hạ tầng dùng chung cho mọi feature: khởi động app và đăng ký DI, lưu toàn bộ dữ liệu vào một file JSON, entity và DTO, validate DTO bằng attribute, tiện ích giao diện. Không chứa nghiệp vụ.
> Mã: SHARED

## Phạm vi
- src/ShopApi/Program.cs
- src/ShopApi/Data/JsonFileStore.cs
- src/ShopApi/Models/Models.cs
- src/ShopApi/Models/Requests.cs
- src/ShopApi/Validation/DtoValidator.cs
- src/ShopApi/Validation/FutureDateAttribute.cs
- src/ShopApi/Validation/NotGreaterThanAttribute.cs
- src/ShopApi/wwwroot/common.js
- src/ShopApi/wwwroot/site.css

## Kiến trúc
<thành phần, trách nhiệm, cách giao tiếp>
- [SHARED-AD-1] <luật kiến trúc>

## Quy ước code
- [SHARED-QU-1] <quy ước, giới hạn ghi thẳng trong dòng>

## Chờ chốt
- [ ] Q1. `Models.cs` và `Requests.cs` chứa entity / DTO của mọi feature, tạm xếp vào shared. Có tách từng entity / DTO về feature sở hữu không? — ảnh hưởng: Models.cs, Requests.cs, mọi feature
