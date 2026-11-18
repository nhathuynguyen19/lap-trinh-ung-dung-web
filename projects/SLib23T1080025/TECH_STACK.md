# Công nghệ sử dụng — SLib23T1080025

## 1. Tổng quan

SLib23T1080025 là ứng dụng quản lý thư viện, xây dựng bằng **C# và ASP.NET Core MVC trên .NET 8**. Giao diện được render phía máy chủ bằng **Razor Views**, sử dụng **AdminLTE và Bootstrap**. Dữ liệu lưu trong **PostgreSQL**, truy cập bằng **Dapper thông qua Npgsql**.

Tài liệu mô tả cấu hình và mã nguồn hiện có, không phải danh sách công nghệ dự kiến. Hướng dẫn cài đặt, build, chạy và hot reload nằm trong [README.md](README.md).

## 2. Bảng công nghệ chính

| Nhóm | Công nghệ / phiên bản trong dự án | Vai trò |
| --- | --- | --- |
| Ngôn ngữ backend | C# | Controller, nghiệp vụ, repository và mô hình dữ liệu |
| Nền tảng | .NET 8, target `net8.0` | Biên dịch và chạy các project trong solution |
| SDK | `8.0.131`, `rollForward: latestFeature` | Chọn SDK 8.0 phù hợp theo `global.json` |
| Web framework | ASP.NET Core MVC | Xử lý HTTP, routing, model binding và trả về view |
| View engine | Razor (`.cshtml`) | Kết hợp HTML với dữ liệu C# để render giao diện |
| Cơ sở dữ liệu | PostgreSQL | Lưu trữ dữ liệu quan hệ và bảo đảm ràng buộc dữ liệu |
| Truy cập dữ liệu | Dapper `2.1.89` | Thực thi SQL và ánh xạ kết quả sang đối tượng C# |
| PostgreSQL driver | Npgsql `10.0.3` | Cung cấp kết nối PostgreSQL cho mã .NET |
| Cấu hình | `Microsoft.Extensions.Configuration` `10.0.13` được tham chiếu trực tiếp ở DataLayer | Đọc cấu hình, gồm connection string |
| Giao diện quản trị | AdminLTE 4: CSS `4.0.0-beta3`, JS `4.0.0-rc3` | Layout quản trị, sidebar, header và các thành phần giao diện |
| Thành phần UI | Bootstrap JS bundle `5.3.1`, lớp CSS Bootstrap qua stylesheet AdminLTE | Grid, form và các tương tác giao diện |
| Biểu tượng | Bootstrap Icons `1.13.1` | Các biểu tượng trong giao diện |
| Thanh cuộn | OverlayScrollbars `2.11.0` | Thư viện thanh cuộn được nạp trong layout |
| Định vị phần tử nổi | Popper `2.11.8` | Hỗ trợ định vị tooltip, popover và thành phần tương tự |
| Công cụ phát triển | .NET CLI, MSBuild, NuGet, `dotnet watch` | Restore, build, chạy và Hot Reload |

**Cách hiểu phiên bản:**

- Phiên bản NuGet lấy từ các file `.csproj`; phiên bản frontend lấy từ phần đầu các file CSS/JS đang được layout nạp.
- `latestFeature` cho phép chọn SDK 8.0 mới hơn theo chính sách trong `global.json`, không tự chuyển sang SDK 9.
- Phiên bản package (ví dụ Npgsql `10.0.3`) do NuGet quyết định, độc lập với target framework `net8.0` khai báo trong `.csproj`.
- Mã nguồn chưa chốt phiên bản PostgreSQL server cụ thể. Không suy ra phiên bản server từ phiên bản Npgsql.
- AdminLTE đang có CSS và JavaScript khác phiên bản tiền phát hành; không nên mô tả chúng là một bộ bản phát hành đồng nhất.

## 3. Kiến trúc ứng dụng

### 3.1. Phân lớp

Ứng dụng được tổ chức theo **kiến trúc phân lớp**, kết hợp **MVC**, **Service Layer** và **Repository Pattern**:

| Project | Trách nhiệm | Ví dụ |
| --- | --- | --- |
| `SLib23T1080025.WebApp` | Tiếp nhận request, kiểm tra model, điều phối nghiệp vụ và render HTML | `CategoryController`, `Views/Category/` |
| `SLib23T1080025.BusinessLayer` | Xử lý quy tắc nghiệp vụ và kiểm tra dữ liệu | `CategoryService` |
| `SLib23T1080025.DataLayer.Interfaces` | Định nghĩa hợp đồng truy xuất dữ liệu | `ICategoryRepository` |
| `SLib23T1080025.DataLayer.Postgresql` | Triển khai repository bằng SQL, Dapper và Npgsql | `CategoryRepository`, `DbHelper` |
| `SLib23T1080025.Models` | Các lớp thực thể và thuộc tính kiểm tra dữ liệu | `Category`, `Book`, `Member` |

Luồng xử lý điển hình:

```text
Trình duyệt → Controller → Service → Repository interface
                                         ↓
                              PostgreSQL Repository
                                         ↓
                                  Dapper + Npgsql
                                         ↓
                                     PostgreSQL

Kết quả → Controller → Razor View → HTML trả về trình duyệt
```

Đây là luồng chính, không phải ranh giới tuyệt đối: một số Razor view còn inject service trực tiếp, chẳng hạn `Views/Category/_Form.cshtml` dùng `CategoryService` để lấy danh mục cha. `WebApp` cũng tham chiếu DataLayer triển khai để đăng ký dependency.

### 3.2. Dependency Injection

Sử dụng **DI container tích hợp của ASP.NET Core**, đăng ký trong `SLib23T1080025.WebApp/Program.cs`:

- `DbHelper`.
- Các cặp interface/repository cho tác giả, thể loại, ngôn ngữ, vị trí, loại thành viên và nhà xuất bản; Member dùng `IMemberRepository`/`MemberRepository` riêng, không kế thừa `ICommonRepository`.
- Các service nghiệp vụ tương ứng, gồm `MemberService` cho tìm kiếm phân trang, hồ sơ, trạng thái thẻ và gia hạn.

Những dependency này dùng **`AddScoped`**: một instance trong mỗi scope, thông thường là một HTTP request của ứng dụng MVC. Controller nhận service qua constructor; service nhận repository thông qua interface.

## 4. Backend và xử lý request

### ASP.NET Core MVC và Razor

- `AddControllersWithViews()` đăng ký MVC với controller và view.
- Routing mặc định: `{controller=Home}/{action=Index}/{id?}`.
- Controller trả về `View(...)`, redirect hoặc mã trạng thái như `NotFound()`.
- Razor dùng model C#, `ViewData`, `TempData`, partial view và layout dùng chung.
- MVC Tag Helpers được bật trong `Views/_ViewImports.cshtml`; form dùng các thuộc tính như `asp-for`, `asp-validation-for` và `asp-validation-summary`.
- Ứng dụng hiện là web render phía máy chủ, không phải SPA React/Vue/Angular hoặc ứng dụng Blazor.

### Kiểm tra dữ liệu và ghi log

- **Data Annotations**: các thuộc tính như `[Required]`, `[StringLength]` trên model.
- **ModelState**: controller kiểm tra tính hợp lệ trước khi gọi service.
- **Service validation**: kiểm tra nghiệp vụ; ví dụ `CategoryService` kiểm tra tên, sự tồn tại của danh mục cha và ngăn chu trình danh mục.
- **`async`/`await`**: sử dụng xuyên suốt luồng controller–service–repository ở chức năng thể loại.
- **`ILogger<T>`**: ghi nhận lỗi xử lý trong controller bằng logging tích hợp của ASP.NET Core.

### Các cơ chế bảo vệ đã có

- Các action POST của `CategoryController` dùng `[ValidateAntiForgeryToken]`.
- `[Bind(...)]` giới hạn các trường được bind trong các action thêm/sửa của controller này.
- Middleware có chuyển hướng HTTPS; ngoài môi trường Development có HSTS và trang xử lý exception.

**Giới hạn:** `Program.cs` có `UseAuthorization()` nhưng chưa cấu hình authentication scheme/Identity và chưa có `UseAuthentication()`. Không xem đây là hệ thống đăng nhập, JWT hoặc phân quyền hoàn chỉnh.

## 5. Truy cập dữ liệu và PostgreSQL

### Dapper + Npgsql

- **Npgsql** tạo `NpgsqlConnection`; `DbHelper` cung cấp kết nối dưới dạng `IDbConnection`.
- **Dapper** thực thi SQL viết trực tiếp trong repository và ánh xạ kết quả sang model.
- Ví dụ ở `CategoryRepository`: `QueryAsync<T>`, `QueryFirstOrDefaultAsync<T>`, `ExecuteScalarAsync<T>` và `ExecuteAsync`.
- Truy vấn có tham số như `@Id`, `@CategoryName`, truyền bằng anonymous object hoặc model thay vì ghép trực tiếp giá trị đầu vào vào SQL.
- Kết nối trong repository được đặt trong `using` để giải phóng sau thao tác.

Dự án không dùng Entity Framework Core/`DbContext` cho lớp truy cập dữ liệu hiện tại; vì vậy không áp dụng quy trình EF migrations cho script đang có.

### Schema và tính toàn vẹn

Script nguồn: [`Database/LibraryManagementDB.Postgresql.sql`](Database/LibraryManagementDB.Postgresql.sql).

- Các nhóm dữ liệu chính: sách, tác giả, thể loại, nhà xuất bản, ngôn ngữ; bản sao sách và vị trí; thành viên, loại thành viên; nhân viên, phiếu mượn và chi tiết mượn.
- Dùng primary key, foreign key, `IDENTITY`, `CHECK`, unique index và index phục vụ truy vấn.
- Có bảng liên kết cho quan hệ nhiều–nhiều, ví dụ `BookAuthors`, `BookCategories`.
- Tên bảng/cột sử dụng dấu nháy kép để giữ cách viết hoa/thường.
- Script sử dụng `psql`, tạo database nếu chưa có và tạo các bảng trong transaction; không chứa dữ liệu mẫu.
- Đây là script khởi tạo, không phải hệ thống migration có quản lý phiên bản. Chạy lại khi bảng đã tồn tại sẽ báo lỗi.

## 6. Frontend

### Các thư viện đang được nạp

Layout chính là `SLib23T1080025.WebApp/Views/Shared/_Layout.cshtml`, tách thành các partial cho header, sidebar, footer, styles và scripts.

- **HTML, CSS và JavaScript**, kết hợp Razor để hiển thị dữ liệu từ server.
- **AdminLTE 4** cung cấp giao diện quản trị; stylesheet hiện nạp là `lib/adminlte/css/adminlte.css`.
- **Bootstrap** cung cấp các quy ước grid/form/component; JavaScript hiện nạp là `lib/bootstrap/bootstrap.bundle.min.js`.
- **Bootstrap Icons**, **OverlayScrollbars**, **Popper** được tham chiếu trong `_PartialStyles.cshtml` và `_PartialScripts.cshtml`.
- Các thư viện được lưu và phục vụ trực tiếp từ `wwwroot/lib`; cấu hình hiện tại không có `package.json` hoặc pipeline build frontend bằng npm/Vite/Webpack.

Bootstrap bundle đã kèm Popper, trong khi `_PartialScripts.cshtml` còn nạp một file Popper riêng. Đây là mô tả cấu hình hiện có, không phải yêu cầu phải nạp Popper hai lần.

### Có sẵn trong mã nguồn nhưng chưa tích hợp vào layout hiện tại

| Thư viện | Phiên bản nhận diện từ file | Trạng thái |
| --- | --- | --- |
| jQuery | `3.6.0` | Có trong `wwwroot/lib/jquery`, chưa được layout chính nạp |
| jQuery Validation | `1.19.5` | Có file và được tham chiếu trong `_ValidationScriptsPartial.cshtml` |
| jQuery Unobtrusive Validation | `4.0.0` | Có file và được tham chiếu trong `_ValidationScriptsPartial.cshtml` |

Các view hiện chưa gọi `_ValidationScriptsPartial`; không khẳng định validation phía trình duyệt bằng jQuery đã hoạt động. Validation phía server qua ModelState, Data Annotations và service vẫn là cơ chế riêng.

## 7. Cấu hình và công cụ phát triển

- **Cấu hình ASP.NET Core**: `appsettings.json`, `appsettings.Development.json` và biến môi trường.
- **Kết nối database**: khóa `ConnectionStrings:DefaultConnection`; có thể ghi đè bằng `ConnectionStrings__DefaultConnection`. Không đưa mật khẩu thật vào tài liệu hoặc Git.
- **Launch profiles**: `http` tại `http://localhost:5292`, `https` tại `https://localhost:7002`; cả hai đặt môi trường `Development`.
- **.NET CLI / MSBuild / NuGet**: restore package, build solution và chạy project web.
- **`dotnet watch`**: theo dõi thay đổi mã nguồn và hỗ trợ Hot Reload khi phát triển.
- **`psql`**: thực thi script khởi tạo PostgreSQL.
- **`.editorconfig`**: cấu hình quy ước định dạng mã nguồn.

Trong phạm vi thư mục dự án này chưa có cấu hình Docker/Compose, project test tự động, cache Redis hoặc Swagger/OpenAPI. Không coi các công nghệ đó là một phần stack hiện tại.

## 8. Nguồn đối chiếu

| Nội dung | File nguồn |
| --- | --- |
| SDK và target framework | `global.json`, các file `.csproj` |
| Package backend | `SLib23T1080025.WebApp/SLib23T1080025.WebApp.csproj`, `SLib23T1080025.DataLayer.Postgresql/SLib23T1080025.DataLayer.Postgresql.csproj` |
| DI, routing, middleware | `SLib23T1080025.WebApp/Program.cs` |
| Luồng xử lý mẫu | `CategoryController.cs`, `CategoryService.cs`, `CategoryRepository.cs` trong các project tương ứng |
| Model validation | `SLib23T1080025.Models/Entities/Category.cs` |
| Thư viện frontend đang nạp | `SLib23T1080025.WebApp/Views/Shared/_PartialStyles.cshtml`, `_PartialScripts.cshtml` |
| Phiên bản frontend | Header các file CSS/JS tương ứng trong `SLib23T1080025.WebApp/wwwroot/lib/` |
| Database | `Database/LibraryManagementDB.Postgresql.sql` |

Tham khảo khái niệm: [ASP.NET Core MVC](https://learn.microsoft.com/aspnet/core/mvc/overview?view=aspnetcore-10.0), [Dependency Injection](https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0).
