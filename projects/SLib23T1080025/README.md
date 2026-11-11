# SLib23T1080025 — Quản lý thư viện

Ứng dụng web **ASP.NET Core MVC (.NET 8)**, truy cập **PostgreSQL** qua **Dapper** và **Npgsql**.

Chi tiết công nghệ, phiên bản thư viện và kiến trúc: [TECH_STACK.md](TECH_STACK.md).

Ranh giới module, trạng thái tính năng và **Feature-to-File Matrix**:
[ARCHITECTURE.md](ARCHITECTURE.md). Quy tắc coding agent: [AGENTS.md](AGENTS.md).

## 1. Yêu cầu môi trường

- **.NET SDK 8.0** (không chỉ cài Runtime). `global.json` yêu cầu `8.0.131`, cho phép chọn SDK 8.0 mới hơn theo `rollForward: latestFeature`; chỉ có SDK 9/10 sẽ không đáp ứng cấu hình này.
- **PostgreSQL server** đang chạy và công cụ dòng lệnh **`psql`**.
- Kết nối Internet khi restore các gói NuGet lần đầu.

Kiểm tra:

```sh
dotnet --list-sdks
dotnet --version
psql --version
```

**Các lệnh bên dưới chạy tại thư mục chứa README này**, nơi có `SLib23T1080025.sln` và `global.json`. Nếu đang đứng ở thư mục gốc repository:

```sh
cd projects/SLib23T1080025
```

## 2. Cấu trúc dự án

| Thư mục | Vai trò |
| --- | --- |
| `SLib23T1080025.WebApp/` | Điểm chạy ứng dụng: controller, Razor view, tài nguyên tĩnh và cấu hình |
| `SLib23T1080025.BusinessLayer/` | Dịch vụ xử lý nghiệp vụ |
| `SLib23T1080025.DataLayer.Interfaces/` | Các interface repository |
| `SLib23T1080025.DataLayer.Postgresql/` | Repository và kết nối PostgreSQL |
| `SLib23T1080025.Models/` | Các lớp mô hình dữ liệu |
| `Database/` | Script khởi tạo cơ sở dữ liệu |

Project khởi động là **`SLib23T1080025.WebApp`**, không phải các project thư viện còn lại. Không cần chạy `npm install` cho cấu hình hiện tại.

## 3. Chuẩn bị PostgreSQL

### Khởi tạo database lần đầu

Thay `YOUR_DB_USER` bằng tài khoản PostgreSQL của bạn. Tài khoản này cần quyền `CREATEDB` nếu database chưa tồn tại, và quyền tạo bảng trong schema `public`.

```sh
psql -h localhost -p 5432 -U YOUR_DB_USER -d postgres -W -v ON_ERROR_STOP=1 -f Database/LibraryManagementDB.Postgresql.sql
```

`-W` yêu cầu nhập mật khẩu tương tác, không đặt mật khẩu vào câu lệnh. Nếu server không ở máy cục bộ hoặc dùng cổng khác, thay `-h` và `-p` tương ứng.

Script sẽ:

- Tạo database **`LibraryManagementDB`** nếu chưa tồn tại rồi chuyển kết nối sang đó.
- Tạo bảng, khóa ngoại, ràng buộc và index trong một transaction.
- **Không thêm dữ liệu mẫu**; danh sách trống sau khi khởi tạo là bình thường.

> **Chỉ dùng để khởi tạo database/schema mới.** Script không xóa dữ liệu nhưng các lệnh `CREATE TABLE` không có `IF NOT EXISTS`; chạy lại khi đã có bảng sẽ báo lỗi. Không xóa database hoặc schema để khắc phục nếu đang có dữ liệu cần giữ. Script có lệnh riêng của `psql` (`\gexec`, `\connect`), không dán nguyên file vào trình chạy SQL thông thường.

### Cấu hình kết nối

Ứng dụng đọc khóa **`ConnectionStrings:DefaultConnection`** từ cấu hình. Nên ghi đè bằng biến môi trường thay vì đưa mật khẩu thật vào file Git.

**Bash/zsh (Linux/macOS):**

```sh
export ConnectionStrings__DefaultConnection='Host=localhost;Port=5432;Database=LibraryManagementDB;Username=YOUR_DB_USER;Password=YOUR_DB_PASSWORD'
```

**PowerShell (Windows):**

```powershell
$env:ConnectionStrings__DefaultConnection = 'Host=localhost;Port=5432;Database=LibraryManagementDB;Username=YOUR_DB_USER;Password=YOUR_DB_PASSWORD'
```

Thay các giá trị `YOUR_DB_*` trước khi chạy, rồi chạy ứng dụng **trong cùng terminal**. Dấu `__` (hai dấu gạch dưới) ánh xạ sang `:` trong khóa cấu hình. Biến chỉ áp dụng cho terminal hiện tại và các tiến trình con; khi mở terminal mới cần thiết lập lại.

> Không đưa mật khẩu thật vào README, commit hoặc ảnh chụp terminal; lệnh có mật khẩu cũng có thể lưu trong lịch sử shell. `appsettings.json` hiện chứa thông tin kết nối cục bộ: không dùng chung thông tin đó cho môi trường khác. Nếu mật khẩu đã được công khai, cần đổi mật khẩu.

## 4. Restore và build

Tải các gói phụ thuộc:

```sh
dotnet restore SLib23T1080025.sln
```

Build toàn bộ solution ở chế độ Debug:

```sh
dotnet build SLib23T1080025.sln --no-restore
```

Build Release khi cần:

```sh
dotnet build SLib23T1080025.sln -c Release --no-restore
```

Build không cần kết nối database; các chức năng truy vấn dữ liệu mới cần PostgreSQL và schema đã khởi tạo. Nếu thêm hoặc đổi package, chạy lại `dotnet restore` trước khi dùng `--no-restore`.

## 5. Chạy ứng dụng

### HTTP — thuận tiện khi phát triển

```sh
dotnet run --project SLib23T1080025.WebApp --launch-profile http
```

Mở **<http://localhost:5292>**. Profile này đặt `ASPNETCORE_ENVIRONMENT=Development`.

### HTTPS

```sh
dotnet run --project SLib23T1080025.WebApp --launch-profile https
```

Mở **<https://localhost:7002>**. Profile HTTPS cũng lắng nghe HTTP ở cổng `5292`; ứng dụng có middleware chuyển hướng HTTP sang HTTPS.

HTTPS cần development certificate hợp lệ. Có thể kiểm tra hoặc tạo bằng `dotnet dev-certs https`; việc tin cậy certificate còn tùy hệ điều hành/trình duyệt. Nếu chưa cấu hình certificate, dùng profile `http` để phát triển cục bộ.

Sau khi đã build Debug thành công, có thể bỏ bước build khi chạy:

```sh
dotnet run --project SLib23T1080025.WebApp --launch-profile http --no-build
```

`--no-build` dùng bản build sẵn, **không áp dụng thay đổi mã nguồn mới**. Dừng ứng dụng bằng **Ctrl+C**.

## 6. Hot reload khi phát triển

Thay `dotnet run` bằng **`dotnet watch`**:

```sh
dotnet watch --project SLib23T1080025.WebApp run --launch-profile http
```

Hoặc dùng HTTPS:

```sh
dotnet watch --project SLib23T1080025.WebApp run --launch-profile https
```

Giữ terminal chạy, mở trang web rồi sửa và lưu file:

| Thay đổi | Cách áp dụng |
| --- | --- |
| Mã C# được Hot Reload hỗ trợ | Watch cập nhật ứng dụng đang chạy mà không cần khởi động lại |
| Razor view (`.cshtml`), CSS và tài nguyên web được theo dõi | Watch hỗ trợ cập nhật/làm mới trình duyệt; nếu chưa thấy thay đổi, tải lại trang |
| Thay đổi C# không hỗ trợ Hot Reload | Watch hỏi khởi động lại; chọn `Yes` hoặc `Always` |
| Đăng ký dịch vụ trong `Program.cs`, cấu hình khởi động hoặc connection string | Nên khởi động lại để chắc chắn cấu hình được áp dụng |
| Script SQL | Không tự chạy lại; thay đổi database phải thực hiện riêng, không chạy lại script khởi tạo trên DB có dữ liệu |

- **Ctrl+R** trong terminal watch: buộc rebuild và khởi động lại ứng dụng.
- **Ctrl+C**: dừng watch và ứng dụng.
- Không cần tự chạy `dotnet build` sau mỗi lần lưu file khi watch đang hoạt động.
- Hot Reload không đồng nghĩa với mọi thay đổi đều xuất hiện ngay trong trang hiện tại: có thể cần gửi lại request hoặc tải lại trang.

Nếu muốn tự khởi động lại khi gặp thay đổi không hỗ trợ, không hỏi tương tác:

```sh
dotnet watch --non-interactive --project SLib23T1080025.WebApp run --launch-profile http
```

Nếu file nằm trên ổ mạng, thư mục mount hoặc môi trường không nhận được sự kiện thay đổi file, bật polling (Bash/zsh):

```sh
DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet watch --project SLib23T1080025.WebApp run --launch-profile http
```

Polling có thể tốn thêm tài nguyên; chỉ bật khi cần. Trên PowerShell, đặt `$env:DOTNET_USE_POLLING_FILE_WATCHER = '1'` rồi chạy lệnh watch như bình thường.

## 7. Lỗi thường gặp

| Hiện tượng | Cách kiểm tra/xử lý |
| --- | --- |
| Không tìm thấy SDK theo `global.json` | Cài .NET SDK 8.0 phù hợp; kiểm tra `dotnet --list-sdks` và chạy từ đúng thư mục |
| Chạy `dotnet run` ở thư mục solution bị lỗi không tìm thấy project | Chỉ rõ `--project SLib23T1080025.WebApp` như các lệnh trên |
| Lỗi NuGet hoặc thiếu `project.assets.json` | Kiểm tra mạng/nguồn NuGet, chạy lại `dotnet restore SLib23T1080025.sln` |
| `Connection refused` khi truy cập dữ liệu | Kiểm tra PostgreSQL đang chạy, host và port trong connection string |
| `password authentication failed` | Kiểm tra tài khoản/mật khẩu và biến `ConnectionStrings__DefaultConnection` trong terminal đang chạy ứng dụng |
| Database hoặc bảng không tồn tại | Kiểm tra đúng tên `LibraryManagementDB`, đúng server và đã chạy script khởi tạo; tên bảng PostgreSQL trong dự án có phân biệt hoa/thường do dùng dấu nháy kép |
| `relation ... already exists` khi chạy script | Schema đã có bảng; dừng và kiểm tra database, không xóa dữ liệu hoặc tiếp tục chạy lại tùy tiện |
| `permission denied to create database` | Nhờ tài khoản có quyền tạo database khởi tạo; tài khoản chạy web chỉ cần quyền phù hợp với các thao tác dữ liệu |
| Cổng `5292` hoặc `7002` đã được dùng | Dừng phiên chạy cũ bằng Ctrl+C hoặc chọn cổng khác bằng `--urls` |
| HTTPS báo lỗi certificate | Cấu hình development certificate hoặc chuyển sang profile `http` |
| Watch không nhận file thay đổi | Kiểm tra đã lưu file, dùng đúng project; thử Ctrl+R hoặc bật polling |
| Trình duyệt vẫn hiển thị CSS/JS cũ | Thử tải lại bỏ cache (thường Ctrl+Shift+R) và xem log watch |

Ví dụ chạy HTTP trên cổng khác:

```sh
dotnet run --project SLib23T1080025.WebApp --launch-profile http --urls http://localhost:5293
```

## 8. Kiểm tra kiến trúc

Sau khi restore, chạy `make check` tại thư mục dự án để kiểm thử linter, kiểm tra
độ phủ đường dẫn trong ma trận/giới hạn 450 dòng và build solution.
Cần Python 3.9+, GNU Make và .NET SDK theo `global.json`; không kết nối database.
Nếu không có Make, chạy riêng:

```sh
python3 -m unittest discover -s scripts/tests -p 'test_*.py' -v
python3 scripts/check_architecture.py
dotnet build SLib23T1080025.sln --no-restore
```

Đây chưa phải bộ test nghiệp vụ: hiện chưa có project test .NET.
Chi tiết phạm vi quét và checklist nghiệm thu nằm ở mục 5 của
[ARCHITECTURE.md](ARCHITECTURE.md).

## 9. Tài liệu tham khảo

- [.NET SDK và công cụ CLI](https://learn.microsoft.com/dotnet/core/tools/)
- [Chọn SDK với global.json](https://learn.microsoft.com/dotnet/core/tools/global-json)
- [dotnet watch và Hot Reload](https://learn.microsoft.com/dotnet/core/tools/dotnet-watch)
- [Cấu hình ASP.NET Core và biến môi trường](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/?view=aspnetcore-8.0)
