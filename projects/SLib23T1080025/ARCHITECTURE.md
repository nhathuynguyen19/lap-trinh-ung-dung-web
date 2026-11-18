# Kiến trúc — SLib23T1080025

## 1. Phạm vi và ranh giới

Ứng dụng quản lý thư viện C# / ASP.NET Core MVC (.NET 8), Razor, PostgreSQL,
Dapper và Npgsql. Đây là **kiến trúc phân lớp hiện có**, không phải scaffold
Clean Architecture, CQRS, EF Core hay SPA. Công nghệ: [TECH_STACK.md](TECH_STACK.md).
Build/chạy/kết nối: [README.md](README.md). Quy tắc agent: [AGENTS.md](AGENTS.md).

- Controller điều phối HTTP; service kiểm tra nghiệp vụ; repository thực thi SQL
  qua interface; Models chứa thực thể và Data Annotations.
- BusinessLayer không tham chiếu DataLayer.Postgresql. Không đặt SQL trong
  controller/view hoặc cho repository phụ thuộc WebApp/BusinessLayer.
- `Program.cs` là composition root, được tham chiếu implementation để đăng ký DI.
- Ngoại lệ hiện hữu: `Views/Category/_Form.cshtml` inject `CategoryService` để lấy
  danh sách danh mục cha. Ghi nhận hiện trạng, không tự mở rộng cách làm này.
- Models/schema có nhiều thực thể hơn các tính năng web đã triển khai. Có model
  hoặc view không đồng nghĩa với đã có luồng nghiệp vụ hoàn chỉnh.

## 2. Phân tầng và luồng xử lý

Mũi tên thể hiện phụ thuộc/gọi; đường nét đứt là đăng ký hoặc ánh xạ implementation.

```mermaid
flowchart TD
    Browser["Trình duyệt"] --> Controllers["WebApp / Controllers"]
    Controllers --> Services["BusinessLayer / Services"]
    Controllers --> Views["WebApp / Razor Views"]
    Views --> Shared["Shared partials + CSS/JS nội bộ"]
    Views -. "Category/_Form hiện inject trực tiếp" .-> Services
    Services --> Interfaces["DataLayer.Interfaces"]
    Repositories["DataLayer.Postgresql / Repositories"] -. "implements" .-> Interfaces
    Repositories --> Helper["DbHelper / Npgsql connection"]
    Helper --> Database["PostgreSQL / LibraryManagementDB"]
    Repositories --> Dapper["Dapper / SQL có tham số"]
    Controllers --> Models["Models / Entities + Constants"]
    Services --> Models
    Interfaces --> Models
    Repositories --> Models
    Startup["WebApp / Program.cs"] -. "Scoped DI" .-> Services
    Startup -. "Interface → implementation + DbHelper" .-> Repositories
    Schema["Database / SQL khởi tạo"] -. "Khởi tạo thủ công, không chạy khi build" .-> Database
```

Khi repository được resolve qua interface: request → controller → service →
repository → database; kết quả quay về controller → Razor → HTML.
WebApp tham chiếu cả BusinessLayer, Models và hai DataLayer; BusinessLayer và
DataLayer.Postgresql cùng tham chiếu Interfaces và Models. Không có phụ thuộc vòng.

## 3. Đặc tả module và hợp đồng

| Module | Trách nhiệm / giao diện chính | Ranh giới |
|---|---|---|
| WebApp / Controllers | `Index`, `Details`, `Create`, `Edit`, `Delete`, `DeleteConfirmed` ở 5 danh mục hoàn thiện | ModelState, binding, antiforgery, log và trả view/redirect; Author có Index/Create/Edit/Delete nhưng chưa có Details |
| WebApp / Views | Razor typed model, form, danh sách, chi tiết, xác nhận xóa; partial dùng chung | Không tự thêm SQL; layout/thư viện ngoài không thuộc mọi tác vụ giao diện |
| BusinessLayer | 7 service danh mục/nghiệp vụ; Member dùng các method riêng cho tìm kiếm phân trang, hồ sơ và vòng đời thẻ | Kiểm tra thực thể/dữ liệu/điều kiện xóa; Category ngăn chu trình cha; Member giữ riêng luật khóa, gia hạn và trạng thái |
| DataLayer.Interfaces | `ICommonRepository<TEntity>`, 6 interface danh mục kế thừa và `IMemberRepository` riêng | Member không kế thừa common contract; truy vấn riêng hỗ trợ lọc/phân trang và chỉ cập nhật field được phép |
| DataLayer.Postgresql | 6 repository danh mục dùng common contract và `MemberRepository` riêng; `DbHelper.GetConnection()` trả `IDbConnection` | SQL có tham số qua Dapper, kết nối được giải phóng trong repository |
| Models / Entities | Author, Book, BookAuthor, BookCategory, BookCopy, Category, Employee, Language, Loan, LoanItem, Location, Member, MemberType, Publisher | Thực thể dùng chung, không phụ thuộc WebApp/service/repository |
| Models / Constants | `DatabaseConstants` cho trạng thái và điều kiện dữ liệu | Đối chiếu CHECK constraint khi đổi giá trị; không tự đổi schema |
| Database | SQL khởi tạo schema có lệnh riêng của psql; không có dữ liệu mẫu | Không phải migration; không chạy lại trên DB đã có bảng |
| Công cụ kiến trúc | Python standard library kiểm tra ma trận/kích thước; unittest bảo vệ chính linter | Không kiểm tra hành vi nghiệp vụ, phân quyền hoặc sự đúng đắn của SQL |

### Trạng thái tính năng theo mã nguồn

- **Có luồng CRUD:** thể loại, ngôn ngữ, vị trí, loại thành viên, nhà xuất bản.
  Đây là đối chiếu mã, **không phải kết quả kiểm thử runtime/database**.
- **Tác giả — một phần:** service/repository có CRUD; controller có `Index`,
  `Create`, `Edit`, `Delete` (chưa có action Details); view Index render danh sách
  kèm tìm kiếm theo tên/tiểu sử và lọc trạng thái. Create trả view Edit với model mới;
  Edit và Delete tải model theo id qua service;
  SaveData xử lý POST thêm mới khi AuthorId = 0, cập nhật khi AuthorId > 0;
  DeleteConfirmed xử lý POST xóa qua service, có antiforgery; chưa có action Details.
  Không mô tả tác giả là CRUD web hoàn chỉnh.
- **Độc giả:** có tìm kiếm/lọc/phân trang, CRUD hồ sơ, khóa/mở khóa, xóa có kiểm tra lịch sử mượn và gia hạn thẻ; MemberDTO kế thừa Member và bổ sung tên loại.
- **Sách, mượn, trả, nhân viên:** controller `Index` và view khung;
  chưa có service/repository tương ứng.
- `UseAuthorization()` chưa chứng minh đăng nhập/phân quyền hoàn chỉnh;
  `Program.cs` chưa đăng ký authentication scheme/`UseAuthentication()`.
- Chưa có project test .NET. Python unittest chỉ kiểm thử công cụ kiến trúc.

## 4. Feature-to-File Matrix

### Cách dùng phạm vi

1. Chọn **một dòng tính năng**, đọc/sửa đúng các đường dẫn cần thiết trong dòng đó.
   Các đường dẫn dưới đây tính từ thư mục chứa tài liệu; không dùng tên file rút gọn.
2. `AGENTS.md`, `CLAUDE.md`, tài liệu này và metadata build cần cho việc xác định
   phạm vi được đọc trước; không có nghĩa được tự ý sửa cấu hình/build.
3. Khi cần hợp đồng/kết nối/DI/partial dùng chung, bổ sung **dòng dùng chung phù hợp**
   vào kế hoạch, ưu tiên chỉ đọc. Chỉ sửa dependency khi yêu cầu thật sự cần;
   đánh giá các tính năng bị ảnh hưởng và kiểm tra lại. Không mở cả project.
4. Cột ngoài phạm vi nêu các nhóm điển hình, không phải danh sách đầy đủ: mọi
   file ngoài các dòng đã chọn đều không thuộc tác vụ. Nếu cần mở rộng, nêu lý do
   và cập nhật phạm vi trước; hỏi anh khi làm đổi mục tiêu hoặc có rủi ro dữ liệu.
5. File mới: xác định tính năng và đường dẫn dự kiến trước, thêm vào dòng tương
   ứng cùng thay đổi mã. Không tự tạo backend cho trang khung khi chỉ sửa view.

| Tính năng / nhiệm vụ | Tệp cho phép đọc & sửa khi thuộc phạm vi | Thành phần / lưu ý | Ngoài phạm vi mặc định |
|---|---|---|---|
| **Tác giả — một phần** | `SLib23T1080025.WebApp/Controllers/AuthorController.cs`<br>`SLib23T1080025.BusinessLayer/AuthorService.cs`<br>`SLib23T1080025.DataLayer.Interfaces/IAuthorRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/AuthorRepository.cs`<br>`SLib23T1080025.Models/Entities/Author.cs`<br>`SLib23T1080025.WebApp/Views/Author/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/Author/Create.cshtml`<br>`SLib23T1080025.WebApp/Views/Author/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/Author/Details.cshtml`<br>`SLib23T1080025.WebApp/Views/Author/Delete.cshtml`<br>`SLib23T1080025.WebApp/Views/Author/_Form.cshtml`<br>`SLib23T1080025.WebApp/wwwroot/css/author.css` | Index tìm kiếm theo tên/tiểu sử và lọc trạng thái; SaveData và Delete xử lý ModelState; chưa có action Details. InUsed kiểm tra BookAuthors | Controller/service/view các danh mục khác; schema |
| **Thể loại** | `SLib23T1080025.WebApp/Controllers/CategoryController.cs`<br>`SLib23T1080025.BusinessLayer/CategoryService.cs`<br>`SLib23T1080025.DataLayer.Interfaces/ICategoryRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/CategoryRepository.cs`<br>`SLib23T1080025.Models/Entities/Category.cs`<br>`SLib23T1080025.WebApp/Views/Category/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/Category/Create.cshtml`<br>`SLib23T1080025.WebApp/Views/Category/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/Category/Details.cshtml`<br>`SLib23T1080025.WebApp/Views/Category/Delete.cshtml`<br>`SLib23T1080025.WebApp/Views/Category/_Form.cshtml` | CRUD, tìm kiếm, quan hệ cha; _Form gọi service. InUsed kiểm tra con và BookCategories | Author, Publisher và các danh mục khác; layout, schema |
| **Ngôn ngữ** | `SLib23T1080025.WebApp/Controllers/LanguageController.cs`<br>`SLib23T1080025.BusinessLayer/LanguageService.cs`<br>`SLib23T1080025.DataLayer.Interfaces/ILanguageRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/LanguageRepository.cs`<br>`SLib23T1080025.Models/Entities/Language.cs`<br>`SLib23T1080025.WebApp/Views/Language/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/Language/Create.cshtml`<br>`SLib23T1080025.WebApp/Views/Language/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/Language/Details.cshtml`<br>`SLib23T1080025.WebApp/Views/Language/Delete.cshtml`<br>`SLib23T1080025.WebApp/Views/Language/_Form.cshtml` | CRUD, tìm kiếm; InUsed kiểm tra Books | Các danh mục khác; tính năng sách; schema |
| **Vị trí lưu trữ** | `SLib23T1080025.WebApp/Controllers/LocationController.cs`<br>`SLib23T1080025.BusinessLayer/LocationService.cs`<br>`SLib23T1080025.DataLayer.Interfaces/ILocationRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/LocationRepository.cs`<br>`SLib23T1080025.Models/Entities/Location.cs`<br>`SLib23T1080025.WebApp/Views/Location/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/Location/Create.cshtml`<br>`SLib23T1080025.WebApp/Views/Location/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/Location/Details.cshtml`<br>`SLib23T1080025.WebApp/Views/Location/Delete.cshtml`<br>`SLib23T1080025.WebApp/Views/Location/_Form.cshtml` | CRUD, tìm kiếm; InUsed kiểm tra BookCopies | Mượn/trả, sách, các danh mục khác; schema |
| **Loại thành viên** | `SLib23T1080025.WebApp/Controllers/MemberTypeController.cs`<br>`SLib23T1080025.BusinessLayer/MemberTypeService.cs`<br>`SLib23T1080025.DataLayer.Interfaces/IMemberTypeRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/MemberTypeRepository.cs`<br>`SLib23T1080025.Models/Entities/MemberType.cs`<br>`SLib23T1080025.WebApp/Views/MemberType/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/MemberType/Create.cshtml`<br>`SLib23T1080025.WebApp/Views/MemberType/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/MemberType/Details.cshtml`<br>`SLib23T1080025.WebApp/Views/MemberType/Delete.cshtml`<br>`SLib23T1080025.WebApp/Views/MemberType/_Form.cshtml` | CRUD, chính sách mượn; InUsed kiểm tra Members | Nghiệp vụ thành viên, mượn/trả, các danh mục khác; schema |
| **Nhà xuất bản** | `SLib23T1080025.WebApp/Controllers/PublisherController.cs`<br>`SLib23T1080025.BusinessLayer/PublisherService.cs`<br>`SLib23T1080025.DataLayer.Interfaces/IPublisherRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/PublisherRepository.cs`<br>`SLib23T1080025.Models/Entities/Publisher.cs`<br>`SLib23T1080025.WebApp/Views/Publisher/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/Publisher/Create.cshtml`<br>`SLib23T1080025.WebApp/Views/Publisher/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/Publisher/Details.cshtml`<br>`SLib23T1080025.WebApp/Views/Publisher/Delete.cshtml`<br>`SLib23T1080025.WebApp/Views/Publisher/_Form.cshtml` | CRUD, tìm kiếm; InUsed kiểm tra Books | Các danh mục khác, sách; schema |
| **Sách / bản sao / liên kết — trang khung + model** | `SLib23T1080025.WebApp/Controllers/BookController.cs`<br>`SLib23T1080025.WebApp/Views/Book/Index.cshtml`<br>`SLib23T1080025.Models/Entities/Book.cs`<br>`SLib23T1080025.Models/Entities/BookCopy.cs`<br>`SLib23T1080025.Models/Entities/BookAuthor.cs`<br>`SLib23T1080025.Models/Entities/BookCategory.cs` | Chưa có BookService/BookRepository; chọn thêm từng danh mục chỉ khi cần hợp đồng liên quan | Backend danh mục, mượn/trả; schema |
| **Mượn sách — trang khung + model** | `SLib23T1080025.WebApp/Controllers/BorrowingController.cs`<br>`SLib23T1080025.WebApp/Views/Borrowing/Index.cshtml`<br>`SLib23T1080025.Models/Entities/Loan.cs`<br>`SLib23T1080025.Models/Entities/LoanItem.cs` | Chưa có service/repository mượn; model dùng chung với trả | ReturnsController/view, danh mục; schema |
| **Trả sách — trang khung + model** | `SLib23T1080025.WebApp/Controllers/ReturnsController.cs`<br>`SLib23T1080025.WebApp/Views/Returns/Index.cshtml`<br>`SLib23T1080025.Models/Entities/Loan.cs`<br>`SLib23T1080025.Models/Entities/LoanItem.cs` | Chưa có service/repository trả; thay model phải đánh giá cả mượn | BorrowingController/view, danh mục; schema |
| **Nhân viên — trang khung + model** | `SLib23T1080025.WebApp/Controllers/EmployeeController.cs`<br>`SLib23T1080025.WebApp/Views/Employee/Index.cshtml`<br>`SLib23T1080025.Models/Entities/Employee.cs` | Chưa có service/repository nhân viên | Danh mục, mượn/trả; cấu hình xác thực, schema |
| **Độc giả / thành viên** | `SLib23T1080025.Models/Entities/Member.cs`<br>`SLib23T1080025.Models/DTOs/MemberDTO.cs`<br>`SLib23T1080025.Models/DTOs/MemberSearchResult.cs`<br>`SLib23T1080025.DataLayer.Interfaces/IMemberRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/MemberRepository.cs`<br>`SLib23T1080025.BusinessLayer/MemberService.cs`<br>`SLib23T1080025.WebApp/Controllers/MemberController.cs`<br>`SLib23T1080025.WebApp/Views/Member/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/Member/Create.cshtml`<br>`SLib23T1080025.WebApp/Views/Member/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/Member/Delete.cshtml`<br>`SLib23T1080025.WebApp/Views/Member/_Form.cshtml`<br>`SLib23T1080025.WebApp/wwwroot/css/member.css`<br>`SLib23T1080025.WebApp/Program.cs`<br>`SLib23T1080025.WebApp/Views/Shared/_PartialSidebar.cshtml` | Tìm/lọc theo tên, loại, trạng thái có phân trang; DTO kế thừa Member và thêm tên loại. Update hồ sơ không đổi trạng thái/hạn thẻ; khóa/mở khóa, gia hạn 12 tháng, xóa bị chặn khi có Loans. Repository riêng, không kế thừa ICommonRepository | MemberType CRUD; Borrowing/Returns; schema và dữ liệu DB |
| **HTML tĩnh** | `SLib23T1080025.WebApp/wwwroot/Layout.html` | Tệp HTML tĩnh hiện có, không phải Razor layout của MVC | Layout Razor, controller/service/repository; thư viện bên thứ ba |
| **Trang chủ / lỗi** | `SLib23T1080025.WebApp/Controllers/HomeController.cs`<br>`SLib23T1080025.WebApp/Models/ErrorViewModel.cs`<br>`SLib23T1080025.WebApp/Views/Home/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/Home/Privacy.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/Error.cshtml` | Index, Privacy, Error; không truy vấn nghiệp vụ thư viện | Controller/service danh mục, mượn/trả |
| **Layout / điều hướng / UI dùng chung** | `SLib23T1080025.WebApp/Views/_ViewImports.cshtml`<br>`SLib23T1080025.WebApp/Views/_ViewStart.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/_Layout.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/_Layout.cshtml.css`<br>`SLib23T1080025.WebApp/Views/Shared/_PartialHeader.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/_PartialSidebar.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/_PartialFooter.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/_PartialStyles.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/_PartialScripts.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/_PartialCatalogToolbar.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/_ValidationScriptsPartial.cshtml`<br>`SLib23T1080025.WebApp/wwwroot/css/site.css`<br>`SLib23T1080025.WebApp/wwwroot/js/site.js` | Thay partial/CSS chung ảnh hưởng nhiều màn hình; selector phải cô lập theo container. Thêm dòng tính năng cho view cần đổi riêng | BusinessLayer, repository, schema; thư viện wwwroot/lib |
| **Hợp đồng / kết nối / hằng số dùng chung** | `SLib23T1080025.DataLayer.Interfaces/ICommonRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/DbHelper.cs`<br>`SLib23T1080025.Models/Constants/DatabaseConstants.cs` | Ưu tiên chỉ đọc cho tác vụ CRUD. Đổi hợp đồng ảnh hưởng 6 repository/service; đổi trạng thái cần đối chiếu schema | Mọi controller/view không liên quan; appsettings chứa bí mật |
| **Khởi động / DI / cấu hình / build** | `SLib23T1080025.WebApp/Program.cs`<br>`SLib23T1080025.WebApp/SLib23T1080025.WebApp.csproj`<br>`SLib23T1080025.BusinessLayer/SLib23T1080025.BusinessLayer.csproj`<br>`SLib23T1080025.DataLayer.Interfaces/SLib23T1080025.DataLayer.Interfaces.csproj`<br>`SLib23T1080025.DataLayer.Postgresql/SLib23T1080025.DataLayer.Postgresql.csproj`<br>`SLib23T1080025.Models/SLib23T1080025.Models.csproj`<br>`SLib23T1080025.sln`<br>`global.json`<br>`.editorconfig`<br>`SLib23T1080025.WebApp/Properties/launchSettings.json`<br>`SLib23T1080025.WebApp/appsettings.json`<br>`SLib23T1080025.WebApp/appsettings.Development.json` | Chỉ thêm khi cần DI/package/routing/config. Không đưa giá trị connection string vào output/log; dùng khóa cấu hình hoặc placeholder | Mã nghiệp vụ, schema; không tự nâng phiên bản thư viện |
| **Schema / đối chiếu dữ liệu** | `Database/LibraryManagementDB.Postgresql.sql`<br>`SLib23T1080025.Models/Constants/DatabaseConstants.cs` | Bổ sung đúng từng entity/repository cần đối chiếu qua dòng liên quan; sửa SQL không cho phép chạy SQL | Mọi DB thật, dữ liệu/bí mật; không tự drop/reset/import |
| **Quản trị kiến trúc / tài liệu / kiểm tra** | `ARCHITECTURE.md`<br>`AGENTS.md`<br>`CLAUDE.md`<br>`README.md`<br>`TECH_STACK.md`<br>`.arch_config.json`<br>`Makefile`<br>`scripts/check_architecture.py`<br>`scripts/tests/test_check_architecture.py` | Cập nhật độ phủ/ranh giới và test linter; chỉ đọc thêm mã liên quan để xác minh nhận định | Không sửa nghiệp vụ hoặc thư viện bên thứ ba chỉ để linter xanh |

## 5. Definition of Done và kiểm chứng

- Xác định dòng tính năng/phụ thuộc; không đọc toàn bộ repository vào context.
- Mỗi file nguồn tối đa **450 dòng vật lý**, kể cả dòng trắng/comment; tách theo
  trách nhiệm, không nén mã. Không tăng giới hạn hoặc loại file để che vi phạm.
- Thêm/đổi tên/xóa file phải cập nhật **đường dẫn đầy đủ** trong ma trận.
  Đổi luồng/module/hợp đồng phải cập nhật cả sơ đồ và đặc tả.
- Nếu thêm service/repository, cập nhật DI/project reference cần thiết;
  không tự thêm tầng hoặc thay công nghệ ngoài yêu cầu.
- Chạy kiểm tra dưới đây; báo rõ lỗi/giới hạn, không tuyên bố test nghiệp vụ
  xanh chỉ vì build hoặc linter thành công.

Tại thư mục dự án, môi trường cần Python **3.9+**, .NET SDK theo `global.json`
và GNU Make nếu dùng lệnh gộp. Sau khi đã restore NuGet:

```sh
make check
```

Các bước tương đương, không cần Make:

```sh
python3 -m unittest discover -s scripts/tests -p 'test_*.py' -v
python3 scripts/check_architecture.py
dotnet build SLib23T1080025.sln --no-restore
```

Khi chưa có assets/package cục bộ, restore theo README trước khi build.
Chưa có project test .NET; khi bổ sung, đăng ký file test trong ma trận và chạy
`dotnet test SLib23T1080025.sln --no-restore`. Phải báo số test thực sự chạy;
exit code 0 với solution không có test không phải bằng chứng kiểm thử nghiệp vụ.
Thay đổi chức năng web còn cần kiểm tra các màn hình bị ảnh hưởng với DB thử nghiệm
được cho phép; thay đổi tài liệu/linter không cần kết nối DB.

### Phạm vi và giới hạn của linter

`.arch_config.json` quét từ gốc dự án để không bỏ sót module mới, gồm C#, Razor, HTML,
CSS/JS nội bộ, SQL và Python. Bỏ qua `bin/`, `obj/`, cache/công cụ và **chỉ cây
thư viện** `SLib23T1080025.WebApp/wwwroot/lib`; không bỏ qua CSS/JS nội bộ.
Không có ngoại lệ kích thước ban đầu. Mọi ngoại lệ tương lai cần lý do và sự đồng ý
của người dùng, đồng bộ cấu hình và tài liệu; không tự hợp thức hóa God File.

Linter yêu cầu config hợp lệ, sơ đồ Mermaid, bảng ở mục 4, ít nhất một source file,
độ phủ bằng đường dẫn chính xác trong bảng và giới hạn dòng. Nó **không** phân tích
dependency graph, kiểm tra semantics của Mermaid, tính đúng đắn của nội dung ma trận,
quyền đọc/sửa runtime, SQL hoặc hành vi ứng dụng. Agent vẫn phải tự tuân thủ phạm vi.
