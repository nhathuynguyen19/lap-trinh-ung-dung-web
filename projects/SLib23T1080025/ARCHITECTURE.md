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
| BusinessLayer | 9 service, gồm `BookCopyService` quản lý bản sao theo đầu sách; Member dùng method riêng cho tìm kiếm phân trang, hồ sơ và vòng đời thẻ; Book kiểm tra đầu sách, đồng bộ tác giả/phân loại, thêm nhanh tác giả và xóa mềm | Category ngăn chu trình cha; Member giữ riêng luật khóa, gia hạn và trạng thái; BookService chỉ phụ thuộc các interface Book/Author/Category/Publisher/Language; BookCopyService chặn đổi trạng thái/xóa bản sao đang mượn và xóa bản sao đã có lịch sử |
| DataLayer.Interfaces | `ICommonRepository<TEntity>`, 6 interface danh mục kế thừa, `IMemberRepository` riêng, hợp đồng `IBookRepository : ICommonRepository<Book>` và `IBookCopyRepository` theo đầu sách | Member không kế thừa common contract; Book mở rộng tìm kiếm/phân trang, chi tiết, gán/gỡ tác giả/phân loại và đếm bản sao; BookCopy mở thêm/sửa/xóa có kiểm tra lịch sử |
| DataLayer.Postgresql | 6 repository danh mục, `MemberRepository`, `BookRepository` và `BookCopyRepository` truy vấn bản sao, LEFT JOIN vị trí; `DbHelper.GetConnection()` trả `IDbConnection` | SQL có tham số qua Dapper, kết nối được giải phóng trong repository; Book lọc/phân trang bằng SQL và đếm BookCopy; repository BookCopy ghi có kiểm tra barcode/lịch sử ở service |
| Models / Entities | Author, Book, BookAuthor, BookCategory, BookCopy, Category, Employee, Language, Loan, LoanItem, Location, Member, MemberType, Publisher | Thực thể dùng chung, không phụ thuộc WebApp/service/repository |
| Models / DTOs — Book | `BookDTO : Book` thêm tên NXB/ngôn ngữ, tác giả/phân loại và `CopyCount`; `BookSearchResult` chứa kết quả phân trang; `BookEditData` gom dữ liệu màn hình sửa | Chỉ chứa dữ liệu, không truy vấn DB hoặc phụ thuộc WebApp |
| Models / DTOs — BookCopy | `BookCopyDTO`, `BookCopyListData` phục vụ danh sách/sửa/xóa bản sao theo đầu sách; `MemberDetailsDTO` phục vụ chi tiết độc giả | Dữ liệu hiển thị mã vạch, vị trí, trạng thái, phiếu đang mượn, lịch sử và tiền phạt |
| Models / Constants | `DatabaseConstants` cho trạng thái và điều kiện dữ liệu | Đối chiếu CHECK constraint khi đổi giá trị; không tự đổi schema |
| Database | SQL khởi tạo schema có lệnh riêng của psql; không có dữ liệu mẫu | Không phải migration; không chạy lại trên DB đã có bảng |
| Database / seed demo | `Database/SeedBookDemo.sql` tách khỏi script khởi tạo; INSERT-only trong transaction, thiết kế idempotent | Chỉ môi trường demo được cho phép; không xóa dữ liệu hiện có; coder báo đã áp dụng DB cục bộ, kiểm chứng seed độc lập đang chờ |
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
- **Độc giả:** có tìm kiếm/lọc/phân trang kèm số cuốn đang mượn/quá hạn, CRUD hồ sơ, khóa/mở khóa, xóa có kiểm tra lịch sử mượn, gia hạn thẻ và trang chi tiết (`Member/Details`) gồm chính sách loại độc giả, sách đang mượn, toàn bộ lịch sử, quá hạn và tiền phạt 2.000đ/ngày/cuốn; MemberDTO kế thừa Member và bổ sung tên loại cùng số cuốn đang mượn/quá hạn, MemberDetailsDTO gom hồ sơ chi tiết.
- **Sách — đã tích hợp mã nguồn:** thay prototype bằng
  controller → BookService → IBookRepository/BookRepository, đăng ký scoped DI
  trong `Program.cs` và nối dữ liệu cho 4 view `Index`, `Create`, `Edit`, `Delete`.
  Hợp đồng gồm tìm theo tiêu đề/phụ đề/tác giả, lọc NXB/ngôn ngữ/phân loại và phân
  trang SQL; thêm/sửa đầu sách, gán/gỡ tác giả/phân loại, thêm nhanh tác giả theo tên.
  POST tạo/sửa/xóa có antiforgery; xóa web gọi `SoftDeleteBookAsync` đặt
  `IsActive = false`, không xóa bản sao hoặc lịch sử mượn. `BookDTO` bổ sung dữ liệu
  hiển thị; BookCopy chỉ được đếm, chưa có CRUD bản sao hay nghiệp vụ mượn/trả.
  Đây là mô tả triển khai theo mã nguồn; **chưa xác minh runtime/database**,
  không phải xác nhận CRUD hoạt động.
- **Bản sao — quản lý theo đầu sách:** từ liên kết ở Book/Index →
  BookCopyController → BookCopyService → IBookCopyRepository → BookCopyRepository;
  truy vấn có tham số, LEFT JOIN vị trí/đầu sách/phiếu đang mượn, trả DTO cho
  BookCopy/Index. Thêm bản sao kèm vị trí/tình trạng, sửa barcode (duy nhất),
  vị trí, ngày/giá nhập, tình trạng, trạng thái và ghi chú; bản sao đang mượn
  không đổi trạng thái thủ công, không đặt OnLoan thủ công, xóa cứng chỉ khi
  chưa có lịch sử mượn (đã có lịch sử thì chuyển Withdrawn/Lost). Giữ quyền
  Admin/Employee.
- **Mượn, trả, nhân viên:** controller `Index` và view khung;
  chưa có service/repository tương ứng.
- `WebApp/WebSecurityModels.cs` có helper tạo/đọc `ClaimsPrincipal`, role claims,
  cùng các trường `IP` và `SessionId`.
  `Program.cs` đăng ký cookie authentication, fallback policy yêu cầu đăng nhập,
  hai role policy và gọi `UseAuthentication()` trước `UseAuthorization()`.
  Mọi controller có `[Authorize]` ở cấp lớp; GET/POST `Login` và GET
  `AccessDenied` cho phép anonymous bằng `[AllowAnonymous]`. `AccountController`
  có POST `Logout`; trang Login độc lập đặt `Layout = null`. Đăng nhập chỉ là demo
  username `admin`, chưa xác minh password; không dùng trong production. `IP` và
  `SessionId` hiện chỉ được lưu/đọc như claims, chưa được đối chiếu để phát hiện
  cookie replay nên không tự ngăn việc cookie bị đánh cắp. Các role policy có thể
  gắn bằng `[Authorize(Policy = "...")]`. Author, Category, Language, Location,
  MemberType, Publisher và Employee chỉ cho Admin; Home, Book, Member, Borrowing
  và Returns cho Admin hoặc Employee. `Account` chỉ yêu cầu đăng nhập ngoài các
  action anonymous.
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
| **Tác giả — một phần** | `SLib23T1080025.WebApp/Controllers/AuthorController.cs`<br>`SLib23T1080025.BusinessLayer/AuthorService.cs`<br>`SLib23T1080025.DataLayer.Interfaces/IAuthorRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/AuthorRepository.cs`<br>`SLib23T1080025.Models/Entities/Author.cs`<br>`SLib23T1080025.Models/DTOs/CatalogDTOs.cs`<br>`SLib23T1080025.BusinessLayer/CatalogValidationException.cs`<br>`SLib23T1080025.WebApp/Views/Author/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/Author/Create.cshtml`<br>`SLib23T1080025.WebApp/Views/Author/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/Author/Details.cshtml`<br>`SLib23T1080025.WebApp/Views/Author/Delete.cshtml`<br>`SLib23T1080025.WebApp/Views/Author/_Form.cshtml`<br>`SLib23T1080025.WebApp/wwwroot/css/author.css` | Index tìm/sắp xếp server theo tên/tiểu sử, đếm đầu sách; trùng tên+ngày sinh lỗi đúng trường; xóa chặn kèm số đầu sách; Details có usage | Controller/service/view các danh mục khác; schema |
| **Thể loại** | `SLib23T1080025.WebApp/Controllers/CategoryController.cs`<br>`SLib23T1080025.BusinessLayer/CategoryService.cs`<br>`SLib23T1080025.DataLayer.Interfaces/ICategoryRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/CategoryRepository.cs`<br>`SLib23T1080025.Models/Entities/Category.cs`<br>`SLib23T1080025.Models/DTOs/CatalogDTOs.cs`<br>`SLib23T1080025.BusinessLayer/CatalogValidationException.cs`<br>`SLib23T1080025.WebApp/Views/Category/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/Category/Create.cshtml`<br>`SLib23T1080025.WebApp/Views/Category/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/Category/Details.cshtml`<br>`SLib23T1080025.WebApp/Views/Category/Delete.cshtml`<br>`SLib23T1080025.WebApp/Views/Category/_Form.cshtml` | CRUD, tìm/sắp xếp server, đếm đầu sách/thể loại con, trùng tên cùng cha lỗi đúng trường, xóa chặn kèm số lượng; _Form gọi service | Author, Publisher và các danh mục khác; layout, schema |
| **Ngôn ngữ** | `SLib23T1080025.WebApp/Controllers/LanguageController.cs`<br>`SLib23T1080025.BusinessLayer/LanguageService.cs`<br>`SLib23T1080025.DataLayer.Interfaces/ILanguageRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/LanguageRepository.cs`<br>`SLib23T1080025.Models/Entities/Language.cs`<br>`SLib23T1080025.Models/DTOs/CatalogDTOs.cs`<br>`SLib23T1080025.BusinessLayer/CatalogValidationException.cs`<br>`SLib23T1080025.WebApp/Views/Language/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/Language/Create.cshtml`<br>`SLib23T1080025.WebApp/Views/Language/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/Language/Details.cshtml`<br>`SLib23T1080025.WebApp/Views/Language/Delete.cshtml`<br>`SLib23T1080025.WebApp/Views/Language/_Form.cshtml` | CRUD, tìm/sắp xếp server, đếm đầu sách, trùng mã/tên lỗi đúng trường, xóa chặn kèm số lượng | Các danh mục khác; tính năng sách; schema |
| **Vị trí lưu trữ** | `SLib23T1080025.WebApp/Controllers/LocationController.cs`<br>`SLib23T1080025.BusinessLayer/LocationService.cs`<br>`SLib23T1080025.DataLayer.Interfaces/ILocationRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/LocationRepository.cs`<br>`SLib23T1080025.Models/Entities/Location.cs`<br>`SLib23T1080025.Models/DTOs/CatalogDTOs.cs`<br>`SLib23T1080025.BusinessLayer/CatalogValidationException.cs`<br>`SLib23T1080025.WebApp/Views/Location/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/Location/Create.cshtml`<br>`SLib23T1080025.WebApp/Views/Location/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/Location/Details.cshtml`<br>`SLib23T1080025.WebApp/Views/Location/Delete.cshtml`<br>`SLib23T1080025.WebApp/Views/Location/_Form.cshtml` | CRUD, tìm/sắp xếp server, đếm bản sao/sẵn sàng, trùng mã/tên lỗi đúng trường, xóa chặn kèm số lượng | Mượn/trả, sách, các danh mục khác; schema |
| **Loại thành viên** | `SLib23T1080025.WebApp/Controllers/MemberTypeController.cs`<br>`SLib23T1080025.BusinessLayer/MemberTypeService.cs`<br>`SLib23T1080025.DataLayer.Interfaces/IMemberTypeRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/MemberTypeRepository.cs`<br>`SLib23T1080025.Models/Entities/MemberType.cs`<br>`SLib23T1080025.Models/DTOs/CatalogDTOs.cs`<br>`SLib23T1080025.BusinessLayer/CatalogValidationException.cs`<br>`SLib23T1080025.WebApp/Views/MemberType/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/MemberType/Create.cshtml`<br>`SLib23T1080025.WebApp/Views/MemberType/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/MemberType/Details.cshtml`<br>`SLib23T1080025.WebApp/Views/MemberType/Delete.cshtml`<br>`SLib23T1080025.WebApp/Views/MemberType/_Form.cshtml` | CRUD, tìm/sắp xếp server, đếm độc giả/đang hoạt động, trùng tên và chính sách lỗi đúng trường, xóa chặn kèm số lượng | Nghiệp vụ thành viên, mượn/trả, các danh mục khác; schema |
| **Nhà xuất bản** | `SLib23T1080025.WebApp/Controllers/PublisherController.cs`<br>`SLib23T1080025.BusinessLayer/PublisherService.cs`<br>`SLib23T1080025.DataLayer.Interfaces/IPublisherRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/PublisherRepository.cs`<br>`SLib23T1080025.Models/Entities/Publisher.cs`<br>`SLib23T1080025.Models/DTOs/CatalogDTOs.cs`<br>`SLib23T1080025.BusinessLayer/CatalogValidationException.cs`<br>`SLib23T1080025.WebApp/Views/Publisher/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/Publisher/Create.cshtml`<br>`SLib23T1080025.WebApp/Views/Publisher/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/Publisher/Details.cshtml`<br>`SLib23T1080025.WebApp/Views/Publisher/Delete.cshtml`<br>`SLib23T1080025.WebApp/Views/Publisher/_Form.cshtml` | CRUD, tìm/sắp xếp server, đếm đầu sách, trùng tên/email lỗi đúng trường, xóa chặn kèm số lượng | Các danh mục khác, sách; schema |
| **Sách / liên kết — đã tích hợp mã nguồn; bản sao chỉ đếm** | `SLib23T1080025.WebApp/Controllers/BookController.cs`<br>`SLib23T1080025.WebApp/Views/Book/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/Book/Create.cshtml`<br>`SLib23T1080025.WebApp/Views/Book/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/Book/Delete.cshtml`<br>`SLib23T1080025.WebApp/Views/Book/_CoverUpload.cshtml`<br>`SLib23T1080025.WebApp/Services/BookCoverStorage.cs`<br>`SLib23T1080025.WebApp/wwwroot/css/book-cover.css`<br>`SLib23T1080025.WebApp/wwwroot/js/book-cover.js`<br>`SLib23T1080025.Models/Entities/Book.cs`<br>`SLib23T1080025.Models/Entities/BookCopy.cs`<br>`SLib23T1080025.Models/Entities/BookAuthor.cs`<br>`SLib23T1080025.Models/Entities/BookCategory.cs`<br>`SLib23T1080025.Models/DTOs/BookDTO.cs`<br>`SLib23T1080025.Models/DTOs/BookSearchResult.cs`<br>`SLib23T1080025.Models/DTOs/BookEditData.cs`<br>`SLib23T1080025.DataLayer.Interfaces/IBookRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/BookRepository.cs`<br>`SLib23T1080025.BusinessLayer/BookService.cs`<br>`SLib23T1080025.WebApp/Program.cs` | Tìm/lọc/phân trang SQL; 4 view typed model và form GET/POST; thêm/sửa, đồng bộ tác giả/phân loại, thêm nhanh tác giả; ảnh bìa kéo-thả/chọn file xem trước, thay/gỡ, URL từ xa giữ nguyên, file cục bộ GUID trong wwwroot/uploads/covers kiểm magic bytes/tối đa 5 MB; xóa mềm qua service. Repository mở rộng common contract; DI scoped. BookCopy chỉ đếm. Mô tả theo mã nguồn; chưa xác minh runtime/DB | CRUD bản sao, mượn/trả; CRUD danh mục độc lập; schema và dữ liệu DB |
| **Bản sao — quản lý theo đầu sách** | `SLib23T1080025.Models/DTOs/BookCopyDTO.cs`<br>`SLib23T1080025.Models/DTOs/BookCopyListData.cs`<br>`SLib23T1080025.DataLayer.Interfaces/IBookCopyRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/BookCopyRepository.cs`<br>`SLib23T1080025.BusinessLayer/BookCopyService.cs`<br>`SLib23T1080025.WebApp/Controllers/BookCopyController.cs`<br>`SLib23T1080025.WebApp/Views/BookCopy/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/BookCopy/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/BookCopy/Delete.cshtml`<br>`SLib23T1080025.Models/Entities/BookCopy.cs`<br>`SLib23T1080025.Models/Entities/Location.cs`<br>`SLib23T1080025.Models/Entities/Book.cs`<br>`SLib23T1080025.WebApp/Program.cs`<br>`SLib23T1080025.WebApp/Views/Book/Index.cshtml` | Controller → service → interface/repository, LEFT JOIN vị trí, SQL có tham số; mã vạch, vị trí, trạng thái theo đầu sách, thông báo rỗng và chi tiết native; Admin/Employee. Entity dùng chung chỉ đọc; Program đăng ký DI, Book/Index thêm liên kết. Mô tả theo mã nguồn đã review; chưa xác minh runtime/DB | Mọi thao tác ghi bản sao; CRUD đầu sách/vị trí; Loans/LoanItems, mượn/trả; schema, dữ liệu DB |
| **Mượn sách — trang khung + model** | `SLib23T1080025.WebApp/Controllers/BorrowingController.cs`<br>`SLib23T1080025.WebApp/Views/Borrowing/Index.cshtml`<br>`SLib23T1080025.Models/Entities/Loan.cs`<br>`SLib23T1080025.Models/Entities/LoanItem.cs` | Chưa có service/repository mượn; model dùng chung với trả | ReturnsController/view, danh mục; schema |
| **Trả sách — trang khung + model** | `SLib23T1080025.WebApp/Controllers/ReturnsController.cs`<br>`SLib23T1080025.WebApp/Views/Returns/Index.cshtml`<br>`SLib23T1080025.Models/Entities/Loan.cs`<br>`SLib23T1080025.Models/Entities/LoanItem.cs` | Chưa có service/repository trả; thay model phải đánh giá cả mượn | BorrowingController/view, danh mục; schema |
| **Web security / identity models** | `SLib23T1080025.WebApp/WebSecurityModels.cs`<br>`SLib23T1080025.WebApp/Program.cs`<br>`SLib23T1080025.WebApp/Controllers/AccountController.cs`<br>`SLib23T1080025.WebApp/Controllers/HomeController.cs`<br>`SLib23T1080025.WebApp/Controllers/AuthorController.cs`<br>`SLib23T1080025.WebApp/Controllers/BookController.cs`<br>`SLib23T1080025.WebApp/Controllers/EmployeeController.cs`<br>`SLib23T1080025.WebApp/Controllers/BorrowingController.cs`<br>`SLib23T1080025.WebApp/Controllers/CategoryController.cs`<br>`SLib23T1080025.WebApp/Controllers/LanguageController.cs`<br>`SLib23T1080025.WebApp/Controllers/LocationController.cs`<br>`SLib23T1080025.WebApp/Controllers/MemberController.cs`<br>`SLib23T1080025.WebApp/Controllers/MemberTypeController.cs`<br>`SLib23T1080025.WebApp/Controllers/PublisherController.cs`<br>`SLib23T1080025.WebApp/Controllers/ReturnsController.cs`<br>`SLib23T1080025.WebApp/Views/Account/Login.cshtml`<br>`SLib23T1080025.WebApp/Views/Account/AccessDenied.cshtml`<br>`SLib23T1080025.WebApp/Views/Account/ChangePassword.cshtml` | Cookie authentication, fallback policy, role policies (`AdministratorOnly`, `EmployeeOnly`); Admin-only: Author, Category, Language, Location, MemberType, Publisher, Employee; Admin/Employee: Home, Book, Member, Borrowing, Returns; `Account` chỉ yêu cầu đăng nhập, Login GET/POST và AccessDenied anonymous. `WebUserData` map `IP`/`SessionId` sang claims. Login demo quản trị cấu hình `DemoAccount` có kiểm tra mật khẩu; nhân viên đăng nhập email + mật khẩu PBKDF2, đổi mật khẩu, SignInAsync tạo cookie; Logout sign out. Claims IP/SessionId chưa được validate để ngăn cookie replay | Server-side session validation |
| **Nhân viên — CRUD phân lớp** | `SLib23T1080025.WebApp/Controllers/EmployeeController.cs`<br>`SLib23T1080025.BusinessLayer/EmployeeService.cs`<br>`SLib23T1080025.DataLayer.Interfaces/IEmployeeRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/EmployeeRepository.cs`<br>`SLib23T1080025.Models/Entities/Employee.cs`<br>`SLib23T1080025.Models/DTOs/EmployeeDTO.cs`<br>`SLib23T1080025.Models/DTOs/EmployeeSearchResult.cs`<br>`SLib23T1080025.WebApp/Views/Employee/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/Employee/Create.cshtml`<br>`SLib23T1080025.WebApp/Views/Employee/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/Employee/Details.cshtml`<br>`SLib23T1080025.WebApp/Views/Employee/Delete.cshtml`<br>`SLib23T1080025.WebApp/Views/Employee/_Form.cshtml`<br>`SLib23T1080025.WebApp/Program.cs` | Tìm tên/email/điện thoại, lọc trạng thái, phân trang, đếm phiếu mượn; thêm/sửa/chi tiết, ngừng/kích hoạt lại, xóa chặn khi có Loans; email duy nhất không phân biệt hoa thường; mật khẩu PBKDF2 | Danh mục, mượn/trả |
| **Độc giả / thành viên** | `SLib23T1080025.Models/Entities/Member.cs`<br>`SLib23T1080025.Models/DTOs/MemberDTO.cs`<br>`SLib23T1080025.Models/DTOs/MemberSearchResult.cs`<br>`SLib23T1080025.Models/DTOs/MemberDetailsDTO.cs`<br>`SLib23T1080025.DataLayer.Interfaces/IMemberRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/MemberRepository.cs`<br>`SLib23T1080025.BusinessLayer/MemberService.cs`<br>`SLib23T1080025.WebApp/Controllers/MemberController.cs`<br>`SLib23T1080025.WebApp/Views/Member/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/Member/Details.cshtml`<br>`SLib23T1080025.WebApp/Views/Member/Create.cshtml`<br>`SLib23T1080025.WebApp/Views/Member/Edit.cshtml`<br>`SLib23T1080025.WebApp/Views/Member/Delete.cshtml`<br>`SLib23T1080025.WebApp/Views/Member/_Form.cshtml`<br>`SLib23T1080025.WebApp/wwwroot/css/member.css`<br>`SLib23T1080025.WebApp/Program.cs`<br>`SLib23T1080025.WebApp/Views/Shared/_PartialSidebar.cshtml` | Tìm/lọc theo tên, loại, trạng thái có phân trang; DTO kế thừa Member và thêm tên loại. Update hồ sơ không đổi trạng thái/hạn thẻ; khóa/mở khóa, gia hạn 12 tháng, xóa bị chặn khi có Loans. Repository riêng, không kế thừa ICommonRepository | MemberType CRUD; Borrowing/Returns; schema và dữ liệu DB |
| **HTML tĩnh** | `SLib23T1080025.WebApp/wwwroot/Layout.html` | Tệp HTML tĩnh hiện có, không phải Razor layout của MVC | Layout Razor, controller/service/repository; thư viện bên thứ ba |
| **Trang chủ / lỗi** | `SLib23T1080025.WebApp/Controllers/HomeController.cs`<br>`SLib23T1080025.WebApp/Models/ErrorViewModel.cs`<br>`SLib23T1080025.WebApp/Views/Home/Index.cshtml`<br>`SLib23T1080025.WebApp/Views/Home/Privacy.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/Error.cshtml` | Index, Privacy, Error; không truy vấn nghiệp vụ thư viện | Controller/service danh mục, mượn/trả |
| **Layout / điều hướng / UI dùng chung** | `SLib23T1080025.WebApp/Views/_ViewImports.cshtml`<br>`SLib23T1080025.WebApp/Views/_ViewStart.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/_Layout.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/_Layout.cshtml.css`<br>`SLib23T1080025.WebApp/Views/Shared/_PartialHeader.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/_PartialSidebar.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/_PartialFooter.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/_PartialStyles.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/_PartialScripts.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/_PartialCatalogToolbar.cshtml`<br>`SLib23T1080025.WebApp/Views/Shared/_ValidationScriptsPartial.cshtml`<br>`SLib23T1080025.WebApp/wwwroot/css/site.css`<br>`SLib23T1080025.WebApp/wwwroot/js/site.js` | Thay partial/CSS chung ảnh hưởng nhiều màn hình; selector phải cô lập theo container. Thêm dòng tính năng cho view cần đổi riêng | BusinessLayer, repository, schema; thư viện wwwroot/lib |
| **Hợp đồng / kết nối / hằng số dùng chung** | `SLib23T1080025.DataLayer.Interfaces/ICommonRepository.cs`<br>`SLib23T1080025.DataLayer.Postgresql/DbHelper.cs`<br>`SLib23T1080025.Models/Constants/DatabaseConstants.cs` | Ưu tiên chỉ đọc cho tác vụ CRUD. Đổi hợp đồng ảnh hưởng 6 repository/service; đổi trạng thái cần đối chiếu schema | Mọi controller/view không liên quan; appsettings chứa bí mật |
| **Khởi động / DI / cấu hình / build** | `SLib23T1080025.WebApp/Program.cs`<br>`SLib23T1080025.WebApp/SLib23T1080025.WebApp.csproj`<br>`SLib23T1080025.BusinessLayer/SLib23T1080025.BusinessLayer.csproj`<br>`SLib23T1080025.DataLayer.Interfaces/SLib23T1080025.DataLayer.Interfaces.csproj`<br>`SLib23T1080025.DataLayer.Postgresql/SLib23T1080025.DataLayer.Postgresql.csproj`<br>`SLib23T1080025.Models/SLib23T1080025.Models.csproj`<br>`SLib23T1080025.sln`<br>`global.json`<br>`.editorconfig`<br>`SLib23T1080025.WebApp/Properties/launchSettings.json`<br>`SLib23T1080025.WebApp/appsettings.json`<br>`SLib23T1080025.WebApp/appsettings.Development.json` | Chỉ thêm khi cần DI/package/routing/config. Không đưa giá trị connection string vào output/log; dùng khóa cấu hình hoặc placeholder | Mã nghiệp vụ, schema; không tự nâng phiên bản thư viện |
| **Schema / đối chiếu dữ liệu** | `Database/LibraryManagementDB.Postgresql.sql`<br>`SLib23T1080025.Models/Constants/DatabaseConstants.cs` | Bổ sung đúng từng entity/repository cần đối chiếu qua dòng liên quan; sửa SQL không cho phép chạy SQL | Mọi DB thật, dữ liệu/bí mật; không tự drop/reset/import |
| **Seed demo sách** | `Database/SeedBookDemo.sql` | Script đã review: INSERT-only trong transaction, idempotent, không xóa dữ liệu hiện có. Theo bằng chứng coder: COMMIT DB cục bộ thêm 7 sách demo, 14 bản sao, 9 BookAuthors, 7 BookCategories; chạy lại thêm 0, giữ nguyên 5 sách cũ. Kiểm chứng seed độc lập đang chờ; quyền sửa script không tự cấp quyền chạy DB | DB ngoài môi trường demo được duyệt; DELETE/TRUNCATE/DROP, reset/import; schema và dữ liệu hiện có |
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
