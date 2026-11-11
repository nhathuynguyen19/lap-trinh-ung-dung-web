### lập trình ứng dụng  theo kiến trúc 3 lớp
- Mở sql server
- Tạo mới csdl
- vào visual studio > blank solution
- Đặt tên theo quy tắc viết hoa đầu chữ vd QuanLyNhanSu và lưu đúng vị trí, không dùng ký tự đặc biệt
- add new projects trong solution mới tạo là ASP.NET Core MVC (C# đa nền tảng) đặt tên là QuanLyNhanSu.Web (tên theo quy tắc Pascal case). Framework nên chọn .NET chẵn (8.0 Long Term Support)
- Add thêm 1 project "Class Library" (C#, .NET, or .NET Standard) vào solution tên là "QuanLyNhanSu.Models", dùng .NET trùng với bên trên hoặc xịn hơn. sau đó delete file Class1.cs trong đó.
- Add thêm 1 project thứ 3 "Class Library" (C#, .NET, or .NET Standard) vào solution tên là "QuanLyNhanSu.DAL", dùng .NET trùng với bên trên hoặc xịn hơn. sau đó delete file Class1.cs trong đó.
- Add thêm 1 project thứ 4 "Class Library" (C#, .NET, or .NET Standard) vào solution tên là "QuanLyNhanSu.BLL", dùng .NET trùng với bên trên hoặc xịn hơn. sau đó delete file Class1.cs trong đó.
Sơ đồ mô hình:

![[Lập trình ứng dụng web 2026-09-23 14.54.14.excalidraw]]


- Add project reference cho từng cái theo sơ đồ, hình vuông nào chỉ tới cái nào theo mũi tên nét liền thì add cái đó (trong dependencies), lưu ý web sẽ có thể add toàn bộ 
- Cài pakage cho DAL Microsoft.Data.SqlClient -> chuột phải -> Manage NuGet Packages > Browse > search "Microsoft.Data.SqlClient" (có chữ DEPRECATED là không nên dùng), 1.61B downloads (tuỳ db sẽ dùng các thư viện khác nhau)
- add > class > Department trong Models, rồi dán phần này vào:
```csharp
namespace QuanLyNhanSu.Models
{
    public class Department
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; } = string.Empty;
    }
}
```

- Dùng lệnh Remove Sort using để xoá các class không dùng.
- add > class > Employee trong Models, rồi dán phần này vào:
```csharp
namespace QuanLyNhanSu.Models
{
    public class Employee
    {
        public int EmpId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Gender { get; set; }
        public DateTime? Birthday { get; set; }
        public string? Address { get; set; }
        public int DeptId { get; set; }

        // Không có trong bảng Employee, chỉ dùng để hiển thị tên phòng ban
        // sau khi JOIN với bảng Department — tiện cho việc hiển thị ở View.
        public string? DeptName { get; set; }
    }
}
```

- Lưu ý trong clean architecure layer sẽ không `public string? DeptName { get; set; }`, sẽ dùng DTO và nhiều class hơn (cụ thể hơn trong tài liệu thầy gửi)
- Tương tự DAL tạo DBHelper, nếu IConfiguration không có gợi ý cài thì tự vào add package Microsoft.Extensions.Configuration:
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace QuanLyNhanSu.DAL
{
    public class DbHelper
    {
        private readonly string _connectionString;

        public DbHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public SqlConnection GetConnection() => new SqlConnection(_connectionString);
    }
}
```

- Tương tự class DepartmentDAL trong DAL:
```csharp
using Microsoft.Data.SqlClient;
using QuanLyNhanSu.Models;

namespace QuanLyNhanSu.DAL
{
    public class DepartmentDAL
    {
        private readonly DbHelper _dbHelper;

        public DepartmentDAL(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public List<Department> GetAll()
        {
            var list = new List<Department>();
            using var conn = _dbHelper.GetConnection();
            using var cmd = new SqlCommand(
                "SELECT DeptId, DeptName FROM Department ORDER BY DeptName", conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Department
                {
                    DeptId = reader.GetInt32(0),
                    DeptName = reader.GetString(1)
                });
            }
            return list;
        }

        public Department? GetById(int id)
        {
            using var conn = _dbHelper.GetConnection();
            using var cmd = new SqlCommand(
                "SELECT DeptId, DeptName FROM Department WHERE DeptId = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Department
                {
                    DeptId = reader.GetInt32(0),
                    DeptName = reader.GetString(1)
                };
            }
            return null;
        }

        public void Insert(Department dept)
        {
            using var conn = _dbHelper.GetConnection();
            using var cmd = new SqlCommand(
                "INSERT INTO Department (DeptName) VALUES (@DeptName)", conn);
            cmd.Parameters.AddWithValue("@DeptName", dept.DeptName);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Update(Department dept)
        {
            using var conn = _dbHelper.GetConnection();
            var sql = "UPDATE Department SET DeptName = @DeptName WHERE DeptId = @DeptId";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@DeptName", dept.DeptName);
            cmd.Parameters.AddWithValue("@DeptId", dept.DeptId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = _dbHelper.GetConnection();
            var sql = "DELETE FROM Department WHERE DeptId = @Id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
```

- Tương tự EmployeeDAL:
```csharp
using Microsoft.Data.SqlClient;
using QuanLyNhanSu.Models;

namespace QuanLyNhanSu.DAL
{
    public class EmployeeDAL
    {
        private readonly DbHelper _dbHelper;

        public EmployeeDAL(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        private const string SelectColumns = @"
            SELECT e.EmpId, e.FirstName, e.LastName, e.Gender,
                   e.Birthday, e.Address, e.DeptId, d.DeptName
            FROM Employee e
            JOIN Department d ON e.DeptId = d.DeptId";

        public List<Employee> GetAll()
        {
            var list = new List<Employee>();
            using var conn = _dbHelper.GetConnection();
            using var cmd = new SqlCommand(SelectColumns + " ORDER BY e.EmpId", conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(Map(reader));
            return list;
        }

        public Employee? GetById(int id)
        {
            using var conn = _dbHelper.GetConnection();
            var sql = SelectColumns + " WHERE e.EmpId = @Id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Map(reader) : null;
        }

        public void Insert(Employee emp)
        {
            using var conn = _dbHelper.GetConnection();
            var sql = @"INSERT INTO Employee
                            (FirstName, LastName, Gender,
                             Birthday, Address, DeptId)
                        VALUES
                            (@FirstName, @LastName, @Gender,
                             @Birthday, @Address, @DeptId)";
            using var cmd = new SqlCommand(sql, conn);
            AddParameters(cmd, emp);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Update(Employee emp)
        {
            using var conn = _dbHelper.GetConnection();
            var sql = @"UPDATE Employee SET
                            FirstName = @FirstName,
                            LastName = @LastName,
                            Gender = @Gender,
                            Birthday = @Birthday,
                            Address = @Address,
                            DeptId = @DeptId
                        WHERE EmpId = @EmpId";
            using var cmd = new SqlCommand(sql, conn);
            AddParameters(cmd, emp);
            cmd.Parameters.AddWithValue("@EmpId", emp.EmpId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = _dbHelper.GetConnection();
            var sql = "DELETE FROM Employee WHERE EmpId = @Id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        private static void AddParameters(SqlCommand cmd, Employee emp)
        {
            cmd.Parameters.AddWithValue("@FirstName", emp.FirstName);
            cmd.Parameters.AddWithValue("@LastName", emp.LastName);
            cmd.Parameters.AddWithValue("@Gender", (object?)emp.Gender ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Birthday", (object?)emp.Birthday ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Address", (object?)emp.Address ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DeptId", emp.DeptId);
        }

        private static Employee Map(SqlDataReader reader) => new Employee
        {
            EmpId = reader.GetInt32(0),
            FirstName = reader.GetString(1),
            LastName = reader.GetString(2),
            Gender = reader.IsDBNull(3) ? null : reader.GetString(3),
            Birthday = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
            Address = reader.IsDBNull(5) ? null : reader.GetString(5),
            DeptId = reader.GetInt32(6),
            DeptName = reader.GetString(7)
        };
    }
}
```
> Lưu ý copy class đừng copy namespace
> Lưu ý SQL lệnh phải sử dụng SqlParameter để tránh Sql Injection
> Lưu ý DAL phải using Models


Business Layer:
gọi thẳng database (đối với clean architechture sẽ sử dụng interface)

- DepartmentBLL:
```csharp
using QuanLyNhanSu.DAL;
using QuanLyNhanSu.Models;

namespace QuanLyNhanSu.BLL
{
    public class DepartmentBLL
    {
        private readonly DepartmentDAL _departmentDAL;

        public DepartmentBLL(DepartmentDAL departmentDAL)
        {
            _departmentDAL = departmentDAL;
        }

        public List<Department> GetAll() => _departmentDAL.GetAll();

        public Department? GetById(int id) => _departmentDAL.GetById(id);

        public (bool Success, string? Error) Create(Department dept)
        {
            if (string.IsNullOrWhiteSpace(dept.DeptName))
                return (false, "Tên phòng ban không được để trống.");

            _departmentDAL.Insert(dept);
            return (true, null);
        }

        public (bool Success, string? Error) Update(Department dept)
        {
            if (string.IsNullOrWhiteSpace(dept.DeptName))
                return (false, "Tên phòng ban không được để trống.");

            _departmentDAL.Update(dept);
            return (true, null);
        }

        public void Delete(int id) => _departmentDAL.Delete(id);
    }
}
```

- EmployeeBLL:
```csharp
using QuanLyNhanSu.DAL;
using QuanLyNhanSu.Models;

namespace QuanLyNhanSu.BLL
{
    public class EmployeeBLL
    {
        private readonly EmployeeDAL _employeeDAL;

        public EmployeeBLL(EmployeeDAL employeeDAL)
        {
            _employeeDAL = employeeDAL;
        }

        public List<Employee> GetAll() => _employeeDAL.GetAll();

        public Employee? GetById(int id) => _employeeDAL.GetById(id);

        public (bool Success, string? Error) Create(Employee emp)
        {
            bool noName = string.IsNullOrWhiteSpace(emp.FirstName)
                       || string.IsNullOrWhiteSpace(emp.LastName);
            if (noName)
                return (false, "Họ và tên không được để trống.");
            if (emp.DeptId <= 0)
                return (false, "Vui lòng chọn phòng ban.");

            _employeeDAL.Insert(emp);
            return (true, null);
        }

        public (bool Success, string? Error) Update(Employee emp)
        {
            bool noName = string.IsNullOrWhiteSpace(emp.FirstName)
                       || string.IsNullOrWhiteSpace(emp.LastName);
            if (noName)
                return (false, "Họ và tên không được để trống.");

            _employeeDAL.Update(emp);
            return (true, null);
        }

        public void Delete(int id) => _employeeDAL.Delete(id);
    }
}
```

Tầng Presentation:
vào appsetting.json
copy connection string dán thêm vào:
```json
"ConnectionStrings": {
	"DefaultConnection": "Server=.;Database=QuanLyNhanSu;Trusted_Connection=True;"},
	"Logging": {
		"LogLevel": { 
			"Default": "Information" 
		}
}
```

- Mở file program.cs (hàm main của app), copy đăng ký DAL và BLL chèn vào trước Builder.build:
```csharp
// Đăng ký DAL
builder.Services.AddScoped<DbHelper>();
builder.Services.AddScoped<DepartmentDAL>();
builder.Services.AddScoped<EmployeeDAL>();

// Đăng ký BLL
builder.Services.AddScoped<DepartmentBLL>();
builder.Services.AddScoped<EmployeeBLL>();
```

- add controller `EmployeeController` vào thư mục Controllers trong Web > Controllers > chuột phải > add controller > MVC Controller - Empty, Hậu tố phải là Controller:
```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyNhanSu.BLL;
using QuanLyNhanSu.Models;

namespace QuanLyNhanSu.Web.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeBLL _employeeBLL;
        private readonly DepartmentBLL _departmentBLL;

        public EmployeeController(EmployeeBLL employeeBLL, DepartmentBLL departmentBLL)
        {
            _employeeBLL = employeeBLL;
            _departmentBLL = departmentBLL;
        }

        public IActionResult Index()
        {
            var list = _employeeBLL.GetAll();
            return View(list);
        }

        // Trả về danh sách phòng ban để đổ vào thẻ <select>, có thể chọn sẵn 1 mục.
        private SelectList DepartmentOptions(int? selectedId = null)
        {
            var departments = _departmentBLL.GetAll();
            return new SelectList(departments, "DeptId", "DeptName", selectedId);
        }

        public IActionResult Create()
        {
            ViewBag.Departments = DepartmentOptions();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            var (success, error) = _employeeBLL.Create(emp);
            if (!success)
            {
                ModelState.AddModelError("", error!);
                ViewBag.Departments = DepartmentOptions(emp.DeptId);
                return View(emp);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var emp = _employeeBLL.GetById(id);
            if (emp == null) return NotFound();

            ViewBag.Departments = DepartmentOptions(emp.DeptId);
            return View(emp);
        }

        [HttpPost]
        public IActionResult Edit(Employee emp)
        {
            var (success, error) = _employeeBLL.Update(emp);
            if (!success)
            {
                ModelState.AddModelError("", error!);
                ViewBag.Departments = DepartmentOptions(emp.DeptId);
                return View(emp);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var emp = _employeeBLL.GetById(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _employeeBLL.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
```

- Cách tạo view > click phải vào vị trí trong index > Add view > Razor View - Empty (lưu ý tên view phải trùng với tên hàm). copy code view dán vào, xoá chữ Web trong @model đi:
```html
@model List<QuanLyNhanSu.Models.Employee>
@{
    ViewData["Title"] = "Danh sách nhân viên";
}
<h2>Danh sách nhân viên</h2>
<a asp-action="Create" class="btn btn-primary mb-3">+ Thêm nhân viên</a>

<table class="table table-bordered table-striped">
    <thead>
        <tr>
            <th>Họ</th>
            <th>Tên</th>
            <th>Giới tính</th>
            <th>Ngày sinh</th>
            <th>Địa chỉ</th>
            <th>Phòng ban</th>
            <th></th>
        </tr>
    </thead>
    <tbody>
        @foreach (var emp in Model)
        {
            <tr>
                <td>@emp.LastName</td>
                <td>@emp.FirstName</td>
                <td>@emp.Gender</td>
                <td>@emp.Birthday?.ToString("dd/MM/yyyy")</td>
                <td>@emp.Address</td>
                <td>@emp.DeptName</td>
                <td>
                    <a asp-action="Edit" asp-route-id="@emp.EmpId">Sửa</a> |
                    <a asp-action="Delete" asp-route-id="@emp.EmpId">Xóa</a>
                </td>
            </tr>
        }
    </tbody>
</table>
```

- Lưu ý chạy ở chế độ Release không chạy debug khi build, dùng http/https/IIS Express không nên dùng WSL, khi chạy không nhấn nút xanh lá đậm (chạy debug), Build solution rồi chạy nút xanh lá nhạt
- Tạo view Create trong EmployeeController.cs ở hàm Create:
```html
@model QuanLyNhanSu.Models.Employee
@{
    ViewData["Title"] = "Thêm nhân viên";
}
<h2>Thêm nhân viên</h2>

<form asp-action="Create" method="post">
    <div asp-validation-summary="All" class="text-danger"></div>

    <div class="mb-2">
        <label>Họ</label>
        <input asp-for="LastName" class="form-control" />
    </div>
    <div class="mb-2">
        <label>Tên</label>
        <input asp-for="FirstName" class="form-control" />
    </div>
    <div class="mb-2">
        <label>Giới tính</label>
        <select asp-for="Gender" class="form-control">
            <option value="Nam">Nam</option>
            <option value="Nữ">Nữ</option>
        </select>
    </div>
    <div class="mb-2">
        <label>Ngày sinh</label>
        <input asp-for="Birthday" type="date" class="form-control" />
    </div>
    <div class="mb-2">
        <label>Địa chỉ</label>
        <input asp-for="Address" class="form-control" />
    </div>
    <div class="mb-2">
        <label>Phòng ban</label>
        <select asp-for="DeptId" asp-items="ViewBag.Departments" class="form-control"></select>
    </div>

    <button type="submit" class="btn btn-success">Lưu</button>
    <a asp-action="Index" class="btn btn-secondary">Hủy</a>
</form>
```

- trong Views/Shared/_Layout.cshtml, copy li, đổi tên thành Employee thì có thể bấm nhanh:
```html
<li class="nav-item">
    <a class="nav-link text-dark" asp-area="" asp-controller="Employee" asp-action="Index">Nhân viên</a>
</li>
```