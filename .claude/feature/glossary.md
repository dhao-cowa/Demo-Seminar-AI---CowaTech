# Thuật ngữ

| Thuật ngữ | Phạm vi | Nghĩa | Không dùng thay |
|---|---|---|---|
| Aggregate | toàn dự án | Cụm đối tượng domain có một gốc, tự giữ bất biến; bên ngoài chỉ thao tác qua gốc | Model, Entity (khi nói cả cụm) |
| Domain service | toàn dự án | Luật nghiệp vụ chạm nhiều aggregate, không thuộc riêng aggregate nào | Manager, Helper |
| Use case | toàn dự án | Một hành động của ứng dụng: một method của service feature (nạp → gọi domain → lưu) | — |
| Service (feature) | toàn dự án | Cửa vào duy nhất của một feature: `I<Feature>Services` + `<Feature>Services` trong Application, gom các use case | Manager, Facade |
| Repository | toàn dự án | Cài đặt cổng repository ở vòng ngoài: đọc / ghi record dữ liệu của một loại aggregate | DAO, Store (trừ JsonFileStore) |
| Interface công khai | toàn dự án | Các method của `I<Feature>Services` mà feature khác được gọi, ghi trong `## Chia sẻ ra ngoài` của `codebase.md` | — |
| Vòng ngoài (framework) | toàn dự án | Code không thuộc feature: controller + DTO HTTP, lưu trữ, đăng ký DI, giao diện, Program.cs (REPO-AD-1…4) | Infrastructure, Api (khi nói như tầng của feature) |
| Record dữ liệu (snapshot) | toàn dự án | Record trong Application mô tả dữ liệu lưu trữ của aggregate (vd ProductData), dùng ở cổng repository | Entity, Model |
| Cổng repository | toàn dự án | Interface repository định nghĩa ở Application của feature, vòng ngoài cài đặt | — |
