# Quy tắc agent — SLib23T1080025

Phạm vi: chỉ cây dự án này; không thay thế các hướng dẫn cấp trên/harness.
Stack: C# / ASP.NET Core MVC .NET 8, Razor, Dapper/Npgsql, PostgreSQL.

## Luôn áp dụng

- Không nạp toàn bộ mã nguồn vào context. Xác định đúng tính năng và tập file
  tối thiểu trước khi đọc/sửa; giữ mã nguồn tối đa 450 dòng vật lý mỗi file.
- Giữ kiến trúc phân lớp hiện có và các thay đổi của người dùng. Không tự đổi
  framework, thêm EF/CQRS/SPA, refactor tính năng khác, commit hoặc sửa dự án lân cận.
- Không chỉnh sửa thủ công output `bin/`, `obj/` hoặc thư viện bên thứ ba
  `wwwroot/lib`; output do build sinh ra không phải mã nguồn để refactor.
- Không in/ghi log thông tin xác thực hoặc connection string thực. Không tự
  chạy script SQL, reset/drop DB hay coi quyền sửa file là quyền sửa dữ liệu.
- Không báo hoàn tất nếu kiểm tra bắt buộc còn lỗi; nêu rõ kiểm tra chưa chạy,
  lý do và giới hạn. Build xanh không đồng nghĩa tính năng hoạt động hay test xanh.

## Nạp theo tác vụ

- Khi đọc/sửa mã nguồn hoặc điều tra tính năng: **bắt buộc đọc** mục 1–4 của
  [ARCHITECTURE.md](ARCHITECTURE.md).
- Khi thêm/sửa/xóa mã, cấu trúc hoặc tài liệu kiến trúc: **bắt buộc đọc** mục 5
  của [ARCHITECTURE.md](ARCHITECTURE.md).
- Khi cần restore, build, chạy web, hot reload hoặc chuẩn bị database:
  **bắt buộc đọc** phần tương ứng của [README.md](README.md).
- Khi cần đối chiếu công nghệ, package hoặc trạng thái tích hợp:
  **bắt buộc đọc** phần tương ứng của [TECH_STACK.md](TECH_STACK.md).
