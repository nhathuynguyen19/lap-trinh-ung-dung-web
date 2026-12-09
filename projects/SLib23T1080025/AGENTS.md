# Quy tắc agent — SLib23T1080025

Phạm vi: chỉ cây dự án này; không thay thế các hướng dẫn cấp trên/harness.
Stack: C# / ASP.NET Core MVC .NET 8, Razor, Dapper/Npgsql, PostgreSQL.

## Môi trường và lệnh build (không guess)

- .NET SDK **8.0.131** theo `global.json` (`rollForward: latestFeature`). SDK 9/10 không đáp ứng.
- Chạy tất cả lệnh .NET tại thư mục chứa `SLib23T1080025.sln`.
- Restore trước khi build lần đầu:
  `dotnet restore SLib23T1080025.sln`
- Build Debug (không cần DB):
  `dotnet build SLib23T1080025.sln --no-restore`
- Chạy HTTP (mở `http://localhost:5292`):
  `dotnet run --project SLib23T1080025.WebApp --launch-profile http`
- Chạy HTTPS (mở `https://localhost:7002`):
  `dotnet run --project SLib23T1080025.WebApp --launch-profile https`
- Hot reload khi phát triển:
  `dotnet watch --project SLib23T1080025.WebApp run --launch-profile http`
  (Ctrl+R rebuild buông, Ctrl+C dừng; không cần `dotnet build` sau mỗi lần lưu khi watch đang chạy.)
- Nếu file trên ổ mạng/mount không nhận sự kiện thay đổi:
  `DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet watch ...`

## Biến môi trường bắt buộc (không để vào Git/chat)

- `ConnectionStrings__DefaultConnection` — ghi đè khóa `ConnectionStrings:DefaultConnection` trong `appsettings.json`. Chỉ thiết lập trong terminal chạy ứng dụng, không in/ghi log giá trị thật.
- `ASPNETCORE_ENVIRONMENT=Development` — đã đặt trong launch profiles.

## Cơ sở dữ PostgreSQL

- Server phải chạy (`pg_isready -h localhost -p 5432`), `psql` có sẵn.
- Khởi tạo schema lần đầu:
  `psql -h localhost -p 5432 -U YOUR_DB_USER -d postgres -W -v ON_ERROR_STOP=1 -f Database/LibraryManagementDB.Postgresql.sql`
- Script là khởi tạo, **không phải migration**: không chạy lại khi bảng đã tồn tại (`relation already exists`), không xóa/reset/import DB, không tự chạy script SQL trên DB có dữ liệu.
- Build không cần DB; chỉ chức năng truy vấn dữ liệu mới cần schema đã khởi tạo.

## Kiểm tra bắt buộc trước khi báo hoàn tất

- `make check` (gộp): `python3 -m unittest discover -s scripts/tests -p 'test_*.py' -v` → `python3 scripts/check_architecture.py` → `dotnet build SLib23T1080025.sln --no-restore`.
- Không có project test .NET. `dotnet test` exit code 0 trên solution không test **không phải** bằng chứng kiểm thử nghiệp vụ.
- Build xanh không đồng nghĩa tính năng hoạt động hay test xanh; nêu rõ kiểm tra chưa chạy, lý do và giới hạn.
- Mỗi file nguồn tối đa **450 dòng vật lý** (`.arch_config.json` `max_lines_default`). Tách theo trách nhiệm, không nén mã, không tăng giới hạn.
- Thêm/đổi tên/xóa file phải cập nhật đường dẫn đầy đủ trong ma trận ARCHITECTURE.md mục 4. Thêm service/repository phải cập nhật DI và project reference trong `Program.cs`.
- Linter quét `.cs`, `.cshtml`, `.html`, `.htm`, `.css`, `.js`, `.sql`, `.py`; trừ `bin/`, `obj/`, cache và **chỉ cây** `wwwroot/lib`. CSS/JS nội bộ không được bỏ qua.

## Kiến trúc và ranh giới (không tự thay đổi)

- Program.cs là composition root: `AddControllersWithViews()`, DI `AddScoped` cho `DbHelper` + 6 cặp interface/repository và service (tác giả, thể loại, ngôn ngữ, vị trí, loại thành viên, nhà xuất bản), routing `{controller=Home}/{action=Index}/{id?}`, localization `vi-VN`.
- Luồng: Controller → Service → Repository (interface) → Dapper/Npgsql → PostgreSQL → Razor → HTML.
- Không dùng Entity Framework Core/DbContext, không áp dụng EF migrations.
- `Program.cs` chỉ có `UseAuthorization()`, **chưa có** `UseAuthentication()`/scheme/Identity — không coi là hệ thống đăng nhập/JWT/phân quyền hoàn chỉnh.
- Một số Razor view inject service trực tiếp (ví dụ `Views/Category/_Form.cshtml` dùng `CategoryService`) — ghi nhận hiện trạng, không tự mở rộng.
- Giữ kiến trúc phân lớp hiện có. Không tự đổi framework, thêm EF/CQRS/SPA, refactor tính năng khác, commit hoặc sửa dự án lân cận.
- Không chỉnh sửa thủ công `bin/`, `obj/` hoặc `wwwroot/lib`.

## Bảo mật

- Không in/ghi log thông tin xác thực hoặc connection string thực. `appsettings.json` chứa thông tin kết nối cục bộ; không dùng chung cho môi trường khác.
- Quyền sửa file không phải quyền sửa dữ liệu.

## Tài liệu tham chiếu (đọc khi liên quan)

- Đọc/sửa mã hay điều tra tính năng: ARCHITECTURE.md mục 1–4.
- Thêm/sửa/xóa mã, cấu trúc, tài liệu kiến trúc: ARCHITECTURE.md mục 5.
- Restore/build/chạy/hot reload/DB: README.md.
- Công nghệ/package/tích hợp: TECH_STACK.md.
- CLAUDE.md chỉ trỏ đến AGENTS.md, không sao chép quy tắc lại.
