# Kiến trúc: api-module

> Trạng thái: NHÁP
> Mô tả: Feature gốc, chỉ làm khuôn kiến trúc cho các feature nghiệp vụ (product, voucher, order, checkout, customer-care): DDD + rich domain model, mỗi feature chỉ gồm 2 vòng trong của clean architecture. Không sở hữu code.
> Mã: API

## Kiến trúc
Mỗi feature là 1 folder `src/ShopApi/Features/<Feature>/`, namespace `ShopApi.Features.<Feature>.<Tầng>`, gồm 2 tầng.
Controller, DTO HTTP, lưu trữ, DI là vòng ngoài (framework), không thuộc feature (REPO-AD-1…4 trong `.claude/feature/CLAUDE.md`).

| Tầng | Chứa | Được phụ thuộc vào |
|---|---|---|
| Domain | Aggregate, entity, value object, domain service | chỉ Domain của chính feature, `shared` (DomainException) |
| Application | Service của feature (`I<Feature>Services` + cài đặt `<Feature>Services`; mỗi method là một use case: nạp → gọi domain → lưu), cổng repository + record dữ liệu, view và record trao đổi | Domain của feature, `I<Feature>Services` của feature khác (method được chia sẻ), `shared` |

- [API-AD-1] Domain là rich domain model: aggregate tự giữ bất biến và hành vi của mình (method nghiệp vụ, không có setter công khai); không tạo được object ở trạng thái sai.
- [API-AD-2] Luật nghiệp vụ nằm trong Domain. Vòng ngoài (DTO) chỉ kiểm định dạng (bắt buộc, kiểu dữ liệu).
- [API-AD-3] Feature khác chỉ dùng feature này qua service `I<Feature>Services`, và chỉ các method ghi trong `## Chia sẻ ra ngoài` của `codebase.md`. Không dùng class Domain, cổng repository, cài đặt service của feature khác. Analyzer chỉ chặn khởi tạo (API-AD-4); phần còn lại của luật này kiểm bằng `/arch-check`.
- [API-AD-4] Không khởi tạo (new / gọi factory) class nằm trong `ShopApi.Features.<A>.Domain` từ ngoài `ShopApi.Features.<A>` (kể cả vòng ngoài). Kiểm bằng Roslyn analyzer `tools/ShopApi.Analyzers`, mức error (build lỗi).
- [API-AD-5] Nghiệp vụ phối hợp nhiều feature có feature riêng (feature phối hợp), không đặt trong feature của aggregate nào. Feature phối hợp chỉ dùng service của các feature kia; luật phối hợp nằm trong Domain của nó dưới dạng thuần (nhận số liệu, trả quyết định), service của nó gọi service feature kia để đọc số liệu và thực hiện quyết định.
- [API-AD-6] Feature đọc / ghi dữ liệu lưu trữ qua cổng repository định nghĩa ở Application, làm việc bằng record dữ liệu (snapshot), không bằng aggregate. Feature tự đổi record ↔ aggregate; vòng ngoài cài đặt cổng. Không dùng unit of work: mỗi lần lưu là một lần ghi (project mẫu).
- [API-AD-7] Cổng repository của feature chỉ chứa dữ liệu của feature mình.

## Quy ước code
- [API-QU-1] Thuộc tính của entity không có `public set`; collection trả ra dạng `IReadOnlyList<T>`.
- [API-QU-2] Tạo aggregate qua static factory (`Create(...)`) hoặc constructor có kiểm tra; dữ liệu sai thì ném `DomainException`.
- [API-QU-3] Domain và Application không tham chiếu ASP.NET Core, DI container, `System.IO`, code lưu trữ (REPO-AD-1); Domain không dùng `TimeProvider`, cần thời gian thì nhận `DateTime now` qua tham số.
- [API-QU-6] Mỗi feature có đúng một service trong Application: interface `I<Feature>Services` (public) và cài đặt `<Feature>Services` (internal). Tên class / interface service luôn có hậu tố `Services`. Vòng ngoài và feature khác chỉ gọi qua interface.

## Chờ chốt
