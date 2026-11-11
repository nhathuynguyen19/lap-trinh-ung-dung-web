                                                  3-Layer Architecture & Clean Architecture — ASP.NET Core MVC




                       TÀI LIỆU HƯỚNG DẪN THỰC HÀNH

TRIỂN KHAI ỨNG DỤNG ASP.NET CORE MVC
 THEO 3-LAYER ARCHITECTURE VÀ CLEAN
            ARCHITECTURE


             Bài toán minh họa: Quản lý Phòng ban – Nhân viên
    Ngôn ngữ C# · Cơ sở dữ liệu SQL Server · Truy xuất dữ liệu bằng ADO.NET thuần




                   Tài liệu dành cho sinh viên tự học và thực hành




                                          1


---

                                                              3-Layer Architecture & Clean Architecture — ASP.NET Core MVC




Mục lục
Mục lục                                                                                                                 2
1. Giới thiệu bài toán minh họa                                                                                         3
  1.1. Mô tả chức năng                                                                                                  3
  1.2. Thiết kế cơ sở dữ liệu                                                                                           3
  1.3. Kiến thức chuẩn bị                                                                                               4
2. Sơ lược về hai kiến trúc 3-Layer và Clean Architecture                                                               4
  2.1. 3-Layer Architecture                                                                                             4
  2.2. Clean Architecture (Presentation – Application – Domain – Infrastructure)                                        4
3. Phần A — Triển khai theo 3-Layer Architecture                                                                        6
  3.1. Cấu trúc thư mục dự án                                                                                           6
  3.2. Models                                                                                                           6
  3.3. Data Access Layer (DAL)                                                                                          7
  3.4. Business Logic Layer (BLL)                                                                                     11
  3.5. Presentation Layer — Controller và View                                                                        12
  3.6. Đăng ký Dependency Injection và chuỗi kết nối                                                                  15
  3.7. Luồng xử lý minh họa                                                                                           16
4. Phần B — Triển khai theo Clean Architecture                                                                        17
  4.1. Cấu trúc Solution                                                                                              17
  4.2. Domain Layer — Entities                                                                                        17
  4.3. Application Layer — Interface, DTO, Service                                                                    18
  4.4. Infrastructure Layer — Cài đặt bằng ADO.NET                                                                    22
  4.5. Presentation Layer — Web project                                                                               24
  4.6. Đăng ký Dependency Injection                                                                                   26
  4.7. Luồng xử lý minh họa                                                                                           27
5. So sánh triển khai thực tế                                                                                         28
6. Bài tập tự thực hành đề xuất                                                                                       28
7. Phụ lục                                                                                                            29
  Phụ lục A — Script SQL đầy đủ                                                                                       29
  Phụ lục B — Danh sách NuGet Package cần thiết                                                                       29
  Phụ lục C — Checklist triển khai từng bước                                                                          29
     Với 3-Layer Architecture (Phần A)                                                                                29
     Với Clean Architecture (Phần B)                                                                                  30




                                                       2


---

                                                                3-Layer Architecture & Clean Architecture — ASP.NET Core MVC




1. Giới thiệu bài toán minh họa
Tài liệu này hướng dẫn triển khai một ứng dụng ASP.NET Core MVC (C#) đơn giản để quản lý Phòng ban và
Nhân viên, theo hai cách tổ chức kiến trúc khác nhau: 3-Layer Architecture và Clean Architecture. Toàn bộ
thao tác với cơ sở dữ liệu SQL Server được thực hiện bằng ADO.NET thuần (SqlConnection, SqlCommand,
SqlDataReader) — không sử dụng Entity Framework, Dapper hay bất kỳ thư viện ORM nào — để sinh viên
thấy rõ luồng dữ liệu đi qua từng tầng/lớp một cách tường minh.
Cùng một bài toán, cùng một cơ sở dữ liệu, nhưng được tổ chức code theo hai kiến trúc khác nhau — đây là
cách tốt nhất để so sánh trực quan sự khác biệt giữa 3-Layer Architecture và Clean Architecture trong thực
tế, thay vì chỉ dừng lại ở lý thuyết.

1.1. Mô tả chức năng
Ứng dụng quản lý hai đối tượng có quan hệ 1–n với nhau:
 • Department (Phòng ban): DeptId, DeptName
 • Employee (Nhân viên): EmpId, FirstName, LastName, Gender, Birthday, Address, DeptId (khóa ngoại
   tham chiếu Department)
Với mỗi đối tượng, ứng dụng cung cấp 4 chức năng CRUD cơ bản:
 • Xem danh sách (Index) — với Employee, danh sách hiển thị kèm tên phòng ban.
 • Thêm mới (Create)
 • Sửa (Edit)
 • Xóa (Delete) — có trang xác nhận trước khi xóa.

1.2. Thiết kế cơ sở dữ liệu
Cơ sở dữ liệu SQL Server tên QuanLyNhanSu gồm 2 bảng như sau:

Cột                   Kiểu dữ liệu                 Ghi chú

Bảng Department

DeptId                INT, IDENTITY                Khóa chính

DeptName              NVARCHAR(100)                Tên phòng ban

Bảng Employee

EmpId                 INT, IDENTITY                Khóa chính

FirstName             NVARCHAR(50)                 Tên

LastName              NVARCHAR(50)                 Họ

Gender                NVARCHAR(10)                 Giới tính (có thể NULL)

Birthday              DATE                         Ngày sinh (có thể NULL)

Address               NVARCHAR(200)                Địa chỉ (có thể NULL)

DeptId                INT                          Khóa ngoại , tham chiếu đến Department.DeptId


Script tạo cơ sở dữ liệu đầy đủ (bao gồm dữ liệu mẫu) được trình bày tại Phụ lục A. Tại đây là script tạo bảng
cốt lõi để tiện tham chiếu khi đọc các phần sau:

                                                        3


---

                                                              3-Layer Architecture & Clean Architecture — ASP.NET Core MVC


-- SQL — Tạo bảng Department và Employee
CREATE TABLE Department (
    DeptId    INT IDENTITY(1,1) PRIMARY KEY,
    DeptName NVARCHAR(100) NOT NULL
);

CREATE TABLE Employee (
    EmpId      INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName   NVARCHAR(50) NOT NULL,
    Gender     NVARCHAR(10) NULL,
    Birthday   DATE          NULL,
    Address    NVARCHAR(200) NULL,
    DeptId     INT           NOT NULL,
    CONSTRAINT FK_Employee_Department
        FOREIGN KEY (DeptId) REFERENCES Department(DeptId)
);



1.3. Kiến thức chuẩn bị
Trước khi đọc tiếp, sinh viên nên nắm được:
 • C# cơ bản: class, interface, property, constructor, using statement.
 • ASP.NET Core MVC cơ bản: Controller, Action, View (Razor), routing, mô hình MVC.
 • ADO.NET cơ bản: SqlConnection (kết nối), SqlCommand (thực thi câu lệnh SQL), SqlDataReader (đọc dữ
   liệu trả về), SqlParameter (tham số hóa câu lệnh để chống SQL Injection).
 • Dependency Injection (DI) trong ASP.NET Core: builder.Services.AddScoped<T>() và cách constructor
   injection hoạt động.

Lưu ý: từ .NET 6 trở đi, thư viện kết nối SQL Server khuyến nghị là gói NuGet Microsoft.Data.SqlClient
(namespace vẫn là Microsoft.Data.SqlClient), thay cho System.Data.SqlClient đã cũ. Toàn bộ ví dụ trong
tài liệu này dùng Microsoft.Data.SqlClient.




2. Sơ lược về hai kiến trúc 3-Layer và Clean Architecture
2.1. 3-Layer Architecture
Chia ứng dụng thành 3 tầng (layer) xếp chồng lên nhau, mỗi tầng chỉ gọi xuống tầng liền kề bên dưới:
 • Presentation Layer: giao diện, nhận yêu cầu người dùng (trong ASP.NET Core MVC là Controller + View).
 • Business Logic Layer (BLL): xử lý nghiệp vụ, kiểm tra hợp lệ dữ liệu.
 • Data Access Layer (DAL): thao tác trực tiếp với cơ sở dữ liệu bằng ADO.NET.
Đặc điểm quan trọng: BLL phụ thuộc trực tiếp vào một DAL cụ thể (không thông qua interface), và cả 3 tầng
thường nằm chung trong một project ASP.NET Core MVC, chỉ khác nhau ở thư mục/namespace.

2.2. Clean Architecture (Presentation – Application – Domain – Infrastructure)
Thay vì xếp tầng tuần tự, Clean Architecture đặt Domain ở vị trí lõi, các phần còn lại bao quanh và phụ thuộc
vào lõi theo một chiều duy nhất (Dependency Rule):
 • Domain: Entity thuần túy (Department, Employee), không phụ thuộc bất kỳ thư viện hay tầng nào khác.
 • Application: chứa interface (IEmployeeRepository, IDepartmentRepository), Service/Use Case xử lý
   nghiệp vụ, và DTO khi cần định dạng dữ liệu riêng cho hiển thị.

                                                     4


---

                                                            3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

 • Infrastructure: cài đặt cụ thể các interface của Application bằng ADO.NET (EmployeeRepository,
   DepartmentRepository).
 • Presentation: Controller/View của ASP.NET Core MVC, chỉ làm việc với interface của Application, không
   biết Infrastructure dùng ADO.NET hay công nghệ gì khác.

Nguyên tắc cốt lõi: Presentation và Infrastructure đều phụ thuộc vào Application/Domain (Core), nhưng
không phụ thuộc lẫn nhau. Đây là khác biệt lớn nhất so với 3-Layer Architecture.




                                                    5


---

                                                            3-Layer Architecture & Clean Architecture — ASP.NET Core MVC




3. Phần A — Triển khai theo 3-Layer Architecture
Ở phần này, toàn bộ ứng dụng nằm trong một project ASP.NET Core MVC duy nhất, tổ chức thành các thư
mục tương ứng với 3 tầng. Đây là cách làm phổ biến khi mới học kiến trúc phần mềm vì đơn giản, dễ hình
dung.
Lưu ý: Đối với các ứng dụng thực tế - tùy thuộc vào qui mô và nhu cầu - Models, DAL (DataLayer) và BLL
(BusinessLayer) có thể được tách thành các project dạng Class Library riêng biệt.

3.1. Cấu trúc thư mục dự án
QuanLyNhanSu.Web/                  (ASP.NET Core MVC project)
 ├─ Models/
 │   ├─ Department.cs
 │   └─ Employee.cs
 ├─ DAL/                             <-- Data Access Layer
 │   ├─ DbHelper.cs
 │   ├─ DepartmentDAL.cs
 │   └─ EmployeeDAL.cs
 ├─ BLL/                             <-- Business Logic Layer
 │   ├─ DepartmentBLL.cs
 │   └─ EmployeeBLL.cs
 ├─ Controllers/                     <-- Presentation Layer
 │   ├─ DepartmentController.cs
 │   └─ EmployeeController.cs
 ├─ Views/
 │   ├─ Department/ (Index, Create, Edit, Delete)
 │   └─ Employee/    (Index, Create, Edit, Delete)
 ├─ appsettings.json
 └─ Program.cs

Gói NuGet cần cài cho project này: Microsoft.Data.SqlClient (chạy lệnh dotnet add package
Microsoft.Data.SqlClient trong thư mục project).

3.2. Models
Model ở đây là các lớp POCO thuần túy, dùng chung cho cả 3 tầng.

Models/Department.cs
namespace QuanLyNhanSu.Web.Models
{
    public class Department
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; } = string.Empty;
    }
}




Models/Employee.cs
namespace QuanLyNhanSu.Web.Models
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



                                                   6


---

                                                            3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

        // Không có trong b ng Employee, ch dùng đ hi n th tên phòng ban
        // sau khi JOIN v i b ng Department — ti n cho vi c hi n th View.
        public string? DeptName { get; set; }
    }
}




Ghi chú: thuộc tính DeptName trong Employee không tương ứng cột nào trong bảng Employee. Đây là
cách làm đơn giản, dễ chấp nhận trong 3-Layer Architecture. Ở Phần B (Clean Architecture), ta sẽ tách
việc này ra một DTO riêng để giữ Domain Entity thuần túy.


3.3. Data Access Layer (DAL)
DbHelper chịu trách nhiệm tạo kết nối tới SQL Server, đọc chuỗi kết nối từ appsettings.json thông qua
IConfiguration:

DAL/DbHelper.cs
using Microsoft.Data.SqlClient;

namespace QuanLyNhanSu.Web.DAL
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

DepartmentDAL thực hiện 4 thao tác CRUD trực tiếp bằng ADO.NET:

// File DAL/DepartmentDAL.cs
using Microsoft.Data.SqlClient;
using QuanLyNhanSu.Web.Models;

namespace QuanLyNhanSu.Web.DAL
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

                                                    7


---

                                                        3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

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
            var sql = "UPDATE Department SET DeptName = @DeptName " +
                      "WHERE DeptId = @DeptId";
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

EmployeeDAL tương tự, nhưng câu SELECT có JOIN sang Department để lấy tên phòng ban hiển thị ở danh
sách:

// File DAL/EmployeeDAL.cs

                                                 8


---

                                                         3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

using Microsoft.Data.SqlClient;
using QuanLyNhanSu.Web.Models;

namespace QuanLyNhanSu.Web.DAL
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

                                                9


---

                                                           3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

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
            cmd.Parameters.AddWithValue("@Birthday",
                (object?)emp.Birthday ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Address",
                (object?)emp.Address ?? DBNull.Value);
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




Lưu ý bảo mật: mọi câu lệnh SQL đều dùng SqlParameter (@Id, @FirstName...) thay vì nối chuỗi trực
tiếp giá trị người dùng nhập vào câu SQL — đây là cách chống SQL Injection cơ bản và bắt buộc phải
làm khi dùng ADO.NET thuần.




                                                  10


---

                                                             3-Layer Architecture & Clean Architecture — ASP.NET Core MVC



3.4. Business Logic Layer (BLL)
BLL nhận yêu cầu từ Controller, kiểm tra tính hợp lệ của dữ liệu trước khi gọi xuống DAL. Ở đây BLL phụ
thuộc trực tiếp vào lớp DAL cụ thể (không qua interface) — đây chính là đặc điểm của 3-Layer Architecture.

//File BLL/DepartmentBLL.cs
using QuanLyNhanSu.Web.DAL;
using QuanLyNhanSu.Web.Models;

namespace QuanLyNhanSu.Web.BLL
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
                return (false, "Tên phòng ban không đ c đ tr ng.");

             _departmentDAL.Insert(dept);
             return (true, null);
        }

        public (bool Success, string? Error) Update(Department dept)
        {
            if (string.IsNullOrWhiteSpace(dept.DeptName))
                return (false, "Tên phòng ban không đ c đ tr ng.");

             _departmentDAL.Update(dept);
             return (true, null);
        }

        public void Delete(int id) => _departmentDAL.Delete(id);
    }
}




//File BLL/EmployeeBLL.cs
using QuanLyNhanSu.Web.DAL;
using QuanLyNhanSu.Web.Models;

namespace QuanLyNhanSu.Web.BLL
{
    public class EmployeeBLL
    {
        private readonly EmployeeDAL _employeeDAL;

        public EmployeeBLL(EmployeeDAL employeeDAL)
        {
            _employeeDAL = employeeDAL;
        }

        public List<Employee> GetAll() => _employeeDAL.GetAll();

                                                    11


---

                                                         3-Layer Architecture & Clean Architecture — ASP.NET Core MVC


        public Employee? GetById(int id) => _employeeDAL.GetById(id);

        public (bool Success, string? Error) Create(Employee emp)
        {
            bool noName = string.IsNullOrWhiteSpace(emp.FirstName)
                        || string.IsNullOrWhiteSpace(emp.LastName);
            if (noName)
                return (false, "H và tên không đ c đ tr ng.");
            if (emp.DeptId <= 0)
                return (false, "Vui lòng ch n phòng ban.");

            _employeeDAL.Insert(emp);
            return (true, null);
        }

        public (bool Success, string? Error) Update(Employee emp)
        {
            bool noName = string.IsNullOrWhiteSpace(emp.FirstName)
                        || string.IsNullOrWhiteSpace(emp.LastName);
            if (noName)
                return (false, "H và tên không đ c đ tr ng.");

            _employeeDAL.Update(emp);
            return (true, null);
        }

        public void Delete(int id) => _employeeDAL.Delete(id);
    }
}



3.5. Presentation Layer — Controller và View
EmployeeController gọi xuống EmployeeBLL và DepartmentBLL (để lấy danh sách phòng ban đổ vào
dropdown):

//File Controllers/EmployeeController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyNhanSu.Web.BLL;
using QuanLyNhanSu.Web.Models;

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

        // Tr v danh sách phòng ban đ đ vào th <select>, có th ch n s n 1 m c.
        private SelectList DepartmentOptions(int? selectedId = null)
        {
            var departments = _departmentBLL.GetAll();
            return new SelectList(departments, "DeptId", "DeptName", selectedId);

                                                12


---

                                                          3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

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

View danh sách nhân viên (Views/Employee/Index.cshtml):

@model List<QuanLyNhanSu.Web.Models.Employee>
@{
    ViewData["Title"] = "Danh sách nhân viên";
}
<h2>Danh sách nhân viên</h2>
<a asp-action="Create" class="btn btn-primary mb-3">+ Thêm nhân viên</a>

<table class="table table-bordered table-striped">

                                                 13


---

                                                         3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

    <thead>
        <tr>
             <th>H </th><th>Tên</th><th>Gi i tính</th>
             <th>Ngày sinh</th><th>Đ a ch </th><th>Phòng ban</th><th></th>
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
                       <a asp-action="Edit" asp-route-id="@emp.EmpId">S a</a> |
                       <a asp-action="Delete" asp-route-id="@emp.EmpId">Xóa</a>
                  </td>
             </tr>
        }
    </tbody>
</table>

View thêm mới nhân viên (Views/Employee/Create.cshtml) — Edit.cshtml có cấu trúc tương tự, chỉ thêm
một input ẩn cho EmpId:

@model QuanLyNhanSu.Web.Models.Employee
@{
    ViewData["Title"] = "Thêm nhân viên";
}
<h2>Thêm nhân viên</h2>

<form asp-action="Create" method="post">
    <div asp-validation-summary="All" class="text-danger"></div>

    <div class="mb-2">
        <label>H </label>
        <input asp-for="LastName" class="form-control" />
    </div>
    <div class="mb-2">
        <label>Tên</label>
        <input asp-for="FirstName" class="form-control" />
    </div>
    <div class="mb-2">
        <label>Gi i tính</label>
        <select asp-for="Gender" class="form-control">
            <option value="Nam">Nam</option>
            <option value="N ">N </option>
        </select>
    </div>
    <div class="mb-2">
        <label>Ngày sinh</label>
        <input asp-for="Birthday" type="date" class="form-control" />
    </div>
    <div class="mb-2">
        <label>Đ a ch </label>
        <input asp-for="Address" class="form-control" />
    </div>
    <div class="mb-2">
        <label>Phòng ban</label>
        <select asp-for="DeptId" asp-items="ViewBag.Departments"
                class="form-control"></select>
    </div>

    <button type="submit" class="btn btn-success">L u</button>
    <a asp-action="Index" class="btn btn-secondary">H y</a>
</form>



                                                14


---

                                                           3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

View xác nhận xóa (Views/Employee/Delete.cshtml):

@model QuanLyNhanSu.Web.Models.Employee
<h2>Xác nh n xóa</h2>
<p>
     B n có ch c mu n xóa nhân viên
     <strong>@Model.LastName @Model.FirstName</strong> không?
</p>

<form asp-action="Delete" method="post">
    <input type="hidden" asp-for="EmpId" />
    <button type="submit" class="btn btn-danger">Xóa</button>
    <a asp-action="Index" class="btn btn-secondary">H y</a>
</form>




DepartmentController và các View của Department (Index, Create, Edit, Delete) được viết hoàn toàn
tương tự EmployeeController — chỉ khác là Department không có dropdown chọn phòng ban (vì không
có khóa ngoại). Sinh viên nên tự viết lại phần này để luyện tập.


3.6. Đăng ký Dependency Injection và chuỗi kết nối
Khai báo chuỗi kết nối trong appsettings.json:

{
    "ConnectionStrings": {
       "DefaultConnection": "Server=.;Database=QuanLyNhanSu;Trusted_Connection=True;"
    },
    "Logging": {
       "LogLevel": { "Default": "Information" }
    }
}

Đăng ký các lớp DAL và BLL vào DI Container trong Program.cs. Vì DAL/BLL không giữ trạng thái dùng chung
giữa các request, dùng vòng đời Scoped là phù hợp:

//File Program.cs
using QuanLyNhanSu.Web.BLL;
using QuanLyNhanSu.Web.DAL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Đăng ký DAL
builder.Services.AddScoped<DbHelper>();
builder.Services.AddScoped<DepartmentDAL>();
builder.Services.AddScoped<EmployeeDAL>();

// Đăng ký BLL
builder.Services.AddScoped<DepartmentBLL>();
builder.Services.AddScoped<EmployeeBLL>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Employee}/{action=Index}/{id?}");


                                                    15


---

                                                              3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

app.Run();




Nhận xét: Controller khai báo phụ thuộc trực tiếp vào EmployeeBLL và DepartmentBLL — là các lớp cụ
thể (concrete class), không phải interface. Muốn thay ADO.NET bằng công nghệ khác, ta phải sửa trực
tiếp bên trong DAL, và mọi nơi dùng DAL đó đều bị ảnh hưởng gián tiếp nếu chữ ký phương thức thay
đổi.


3.7. Luồng xử lý minh họa
Khi người dùng truy cập /Employee/Index để xem danh sách nhân viên, luồng xử lý đi qua các bước:
 1. Trình duyệt gửi HTTP GET /Employee/Index.
 2. ASP.NET Core Routing xác định EmployeeController.Index() sẽ xử lý request.
 3. EmployeeController.Index() gọi _employeeBLL.GetAll().
 4. EmployeeBLL.GetAll() gọi thẳng _employeeDAL.GetAll() (không có logic nghiệp vụ gì thêm ở bước này).
 5. EmployeeDAL.GetAll() mở SqlConnection, thực thi câu lệnh SELECT ... JOIN Department, đọc dữ liệu qua
    SqlDataReader và trả về List<Employee>.
 6. Kết quả được trả ngược lên Controller, Controller gọi return View(list).
 7. View Index.cshtml render danh sách ra HTML trả về trình duyệt.
Điểm cần chú ý: dữ liệu đi theo một chiều tuần tự Controller → BLL → DAL → SQL Server, và đi ngược lại
theo đúng chiều đó. Đây chính là bản chất "3 tầng xếp chồng" của 3-Layer Architecture.




                                                     16


---

                                                              3-Layer Architecture & Clean Architecture — ASP.NET Core MVC




4. Phần B — Triển khai theo Clean Architecture
Ở phần này, ứng dụng được tách thành 4 project riêng biệt trong cùng một Solution, thể hiện đúng nguyên
tắc Dependency Rule: các phụ thuộc chỉ được trỏ vào trong (về phía Domain), Presentation và Infrastructure
không phụ thuộc lẫn nhau.

4.1. Cấu trúc Solution
QuanLyNhanSu.sln
 ├─ QuanLyNhanSu.Domain          (Class Library)
 │   └─ Entities/
 │       ├─ Department.cs
 │       └─ Employee.cs
 │
 ├─ QuanLyNhanSu.Application     (Class Library) --> tham chi u Domain
 │   ├─ Interfaces/
 │   │   ├─ IDepartmentRepository.cs
 │   │   └─ IEmployeeRepository.cs
 │   ├─ DTOs/
 │   │   └─ EmployeeListItemDto.cs
 │   └─ Services/
 │       ├─ IDepartmentService.cs / DepartmentService.cs
 │       └─ IEmployeeService.cs / EmployeeService.cs
 │
 ├─ QuanLyNhanSu.Infrastructure    (Class Library) --> tham chi u Application, Domain
 │   ├─ SqlConnectionFactory.cs
 │   └─ Repositories/
 │       ├─ DepartmentRepository.cs
 │       └─ EmployeeRepository.cs
 │
 └─ QuanLyNhanSu.Web               (ASP.NET Core MVC)
                                    --> tham chi u Application, Infrastructure
     ├─ Controllers/
     │   ├─ DepartmentController.cs
     │   └─ EmployeeController.cs
     ├─ Views/
     ├─ appsettings.json
     └─ Program.cs

Chiều tham chiếu project (Project Reference) đi từ ngoài vào trong: Web → Application, Infrastructure →
Application → Domain. Domain không tham chiếu bất kỳ project nào khác — đây chính là Dependency Rule
thể hiện ở cấp độ project, không chỉ ở cấp độ class.

Gói NuGet Microsoft.Data.SqlClient chỉ cần cài vào project Infrastructure — nơi duy nhất chạm tới
ADO.NET. Domain, Application và Web hoàn toàn không biết đến ADO.NET.


4.2. Domain Layer — Entities
Entity trong Domain là các lớp thuần túy, không có logic hiển thị, không phụ thuộc ASP.NET Core hay
ADO.NET:

//File Domain/Entities/Department.cs
namespace QuanLyNhanSu.Domain.Entities
{
    public class Department
    {
        public int DeptId { get; set; }
        public string DeptName { get; set; } = string.Empty;
    }
}



                                                     17


---

                                                             3-Layer Architecture & Clean Architecture — ASP.NET Core MVC




//File Domain/Entities/Employee.cs
namespace QuanLyNhanSu.Domain.Entities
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

        // Không có DeptName  đây — Domain Entity ch ph n ánh đúng c u trúc
        // nghi p v c a m t nhân viên, không quan tâm d li u s hi n th ra sao.
    }
}



4.3. Application Layer — Interface, DTO, Service
Interface định nghĩa "hợp đồng" mà Infrastructure phải cài đặt, nhưng Application không biết (và không cần
biết) cách cài đặt cụ thể:

//File Application/Interfaces/IDepartmentRepository.cs
using QuanLyNhanSu.Domain.Entities;

namespace QuanLyNhanSu.Application.Interfaces
{
    public interface IDepartmentRepository
    {
        List<Department> GetAll();
        Department? GetById(int id);
        void Insert(Department department);
        void Update(Department department);
        void Delete(int id);
    }
}




//File Application/Interfaces/IEmployeeRepository.cs
using QuanLyNhanSu.Domain.Entities;

namespace QuanLyNhanSu.Application.Interfaces
{
    public interface IEmployeeRepository
    {
        List<Employee> GetAll();
        Employee? GetById(int id);
        void Insert(Employee employee);
        void Update(Employee employee);
        void Delete(int id);
    }
}

DTO (Data Transfer Object) dùng để đưa thêm DeptName vào danh sách nhân viên hiển thị ở View, mà
không làm "bẩn" Domain Entity:

//File Application/DTOs/EmployeeListItemDto.cs
namespace QuanLyNhanSu.Application.DTOs
{
    public class EmployeeListItemDto
    {
        public int EmpId { get; set; }

                                                    18


---

                                                           3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Gender { get; set; }
        public DateTime? Birthday { get; set; }
        public string? Address { get; set; }
        public int DeptId { get; set; }
        public string DeptName { get; set; } = string.Empty;
    }
}

Service chứa nghiệp vụ (tương đương vai trò của BLL ở 3-Layer), nhưng chỉ phụ thuộc vào interface, không
phụ thuộc lớp cài đặt cụ thể:

//File Application/Services/IDepartmentService.cs
using QuanLyNhanSu.Domain.Entities;

namespace QuanLyNhanSu.Application.Services
{
    public interface IDepartmentService
    {
        List<Department> GetAll();
        Department? GetById(int id);
        (bool Success, string? Error) Create(Department department);
        (bool Success, string? Error) Update(Department department);
        void Delete(int id);
    }
}




//File Application/Services/DepartmentService.cs
using QuanLyNhanSu.Application.Interfaces;
using QuanLyNhanSu.Domain.Entities;

namespace QuanLyNhanSu.Application.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public List<Department> GetAll() => _departmentRepository.GetAll();

        public Department? GetById(int id) => _departmentRepository.GetById(id);

        public (bool Success, string? Error) Create(Department department)
        {
            if (string.IsNullOrWhiteSpace(department.DeptName))
                return (false, "Tên phòng ban không đ c đ tr ng.");

             _departmentRepository.Insert(department);
             return (true, null);
        }

        public (bool Success, string? Error) Update(Department department)
        {
            if (string.IsNullOrWhiteSpace(department.DeptName))
                return (false, "Tên phòng ban không đ c đ tr ng.");

             _departmentRepository.Update(department);
             return (true, null);
        }



                                                   19


---

                                                      3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

        public void Delete(int id) => _departmentRepository.Delete(id);
    }
}




//File Application/Services/IEmployeeService.cs
using QuanLyNhanSu.Application.DTOs;
using QuanLyNhanSu.Domain.Entities;

namespace QuanLyNhanSu.Application.Services
{
    public interface IEmployeeService
    {
        List<EmployeeListItemDto> GetAll();
        Employee? GetById(int id);
        (bool Success, string? Error) Create(Employee employee);
        (bool Success, string? Error) Update(Employee employee);
        void Delete(int id);
    }
}




//File Application/Services/EmployeeService.cs
using QuanLyNhanSu.Application.DTOs;
using QuanLyNhanSu.Application.Interfaces;
using QuanLyNhanSu.Domain.Entities;

namespace QuanLyNhanSu.Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IDepartmentRepository _departmentRepository;

        public EmployeeService(IEmployeeRepository employeeRepository,
                                IDepartmentRepository departmentRepository)
        {
            _employeeRepository = employeeRepository;
            _departmentRepository = departmentRepository;
        }

        public List<EmployeeListItemDto> GetAll()
        {
            var employees = _employeeRepository.GetAll();
            var allDepartments = _departmentRepository.GetAll();
            var departments = allDepartments
                .ToDictionary(d => d.DeptId, d => d.DeptName);

            return employees.Select(e => new EmployeeListItemDto
            {
                EmpId = e.EmpId,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Gender = e.Gender,
                Birthday = e.Birthday,
                Address = e.Address,
                DeptId = e.DeptId,
                DeptName = departments.TryGetValue(e.DeptId, out var name) ? name : ""
            }).ToList();
        }

        public Employee? GetById(int id) => _employeeRepository.GetById(id);

        public (bool Success, string? Error) Create(Employee employee)
        {
            bool noName = string.IsNullOrWhiteSpace(employee.FirstName)
                       || string.IsNullOrWhiteSpace(employee.LastName);

                                                 20


---

                                                       3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

            if (noName)
                return (false, "H và tên không đ c đ tr ng.");
            if (employee.DeptId <= 0)
                return (false, "Vui lòng ch n phòng ban.");

            _employeeRepository.Insert(employee);
            return (true, null);
        }

        public (bool Success, string? Error) Update(Employee employee)
        {
            bool noName = string.IsNullOrWhiteSpace(employee.FirstName)
                        || string.IsNullOrWhiteSpace(employee.LastName);
            if (noName)
                return (false, "H và tên không đ c đ tr ng.");

            _employeeRepository.Update(employee);
            return (true, null);
        }

        public void Delete(int id) => _employeeRepository.Delete(id);
    }
}




                                               21


---

                                                           3-Layer Architecture & Clean Architecture — ASP.NET Core MVC



4.4. Infrastructure Layer — Cài đặt bằng ADO.NET
SqlConnectionFactory đọc chuỗi kết nối và tạo SqlConnection — tương đương vai trò DbHelper ở Phần A:

Infrastructure/SqlConnectionFactory.cs
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace QuanLyNhanSu.Infrastructure
{
    public class SqlConnectionFactory
    {
        private readonly string _connectionString;

        public SqlConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public SqlConnection CreateConnection() => new SqlConnection(_connectionString);
    }
}

EmployeeRepository cài đặt IEmployeeRepository bằng ADO.NET — về mặt câu lệnh SQL, giống hệt
EmployeeDAL ở Phần A, chỉ khác là lớp này implement một interface của Application:

//File Infrastructure/Repositories/EmployeeRepository.cs
using Microsoft.Data.SqlClient;
using QuanLyNhanSu.Application.Interfaces;
using QuanLyNhanSu.Domain.Entities;

namespace QuanLyNhanSu.Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly SqlConnectionFactory _factory;

        public EmployeeRepository(SqlConnectionFactory factory)
        {
            _factory = factory;
        }

        public List<Employee> GetAll()
        {
            var list = new List<Employee>();
            using var conn = _factory.CreateConnection();
            var sql = "SELECT EmpId, FirstName, LastName, Gender, " +
                      "Birthday, Address, DeptId " +
                      "FROM Employee ORDER BY EmpId";
            using var cmd = new SqlCommand(sql, conn);

             conn.Open();
             using var reader = cmd.ExecuteReader();
             while (reader.Read()) list.Add(Map(reader));
             return list;
        }

        public Employee? GetById(int id)
        {
            using var conn = _factory.CreateConnection();
            var sql = "SELECT EmpId, FirstName, LastName, Gender, " +
                      "Birthday, Address, DeptId " +
                      "FROM Employee WHERE EmpId = @Id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);


                                                  22


---

                                                 3-Layer Architecture & Clean Architecture — ASP.NET Core MVC


    conn.Open();
    using var reader = cmd.ExecuteReader();
    return reader.Read() ? Map(reader) : null;
}

public void Insert(Employee employee)
{
    using var conn = _factory.CreateConnection();
    var sql = @"INSERT INTO Employee
                    (FirstName, LastName, Gender,
                     Birthday, Address, DeptId)
                VALUES
                    (@FirstName, @LastName, @Gender,
                     @Birthday, @Address, @DeptId)";
    using var cmd = new SqlCommand(sql, conn);
    AddParameters(cmd, employee);

    conn.Open();
    cmd.ExecuteNonQuery();
}

public void Update(Employee employee)
{
    using var conn = _factory.CreateConnection();
    var sql = @"UPDATE Employee SET
                    FirstName = @FirstName,
                    LastName = @LastName,
                    Gender = @Gender,
                    Birthday = @Birthday,
                    Address = @Address,
                    DeptId = @DeptId
                WHERE EmpId = @EmpId";
    using var cmd = new SqlCommand(sql, conn);
    AddParameters(cmd, employee);
    cmd.Parameters.AddWithValue("@EmpId", employee.EmpId);

    conn.Open();
    cmd.ExecuteNonQuery();
}

public void Delete(int id)
{
    using var conn = _factory.CreateConnection();
    var sql = "DELETE FROM Employee WHERE EmpId = @Id";
    using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("@Id", id);

    conn.Open();
    cmd.ExecuteNonQuery();
}

private static void AddParameters(SqlCommand cmd, Employee e)
{
    cmd.Parameters.AddWithValue("@FirstName", e.FirstName);
    cmd.Parameters.AddWithValue("@LastName", e.LastName);
    cmd.Parameters.AddWithValue("@Gender", (object?)e.Gender ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Birthday",
        (object?)e.Birthday ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Address",
        (object?)e.Address ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@DeptId", e.DeptId);
}

private static Employee Map(SqlDataReader reader) => new Employee
{
    EmpId = reader.GetInt32(0),
    FirstName = reader.GetString(1),
    LastName = reader.GetString(2),
    Gender = reader.IsDBNull(3) ? null : reader.GetString(3),

                                      23


---

                                                           3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

             Birthday = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
             Address = reader.IsDBNull(5) ? null : reader.GetString(5),
             DeptId = reader.GetInt32(6)
        };
    }
}




DepartmentRepository cài đặt IDepartmentRepository theo đúng khuôn mẫu trên (4 phương thức CRUD
với ADO.NET, không có JOIN vì Department không có khóa ngoại). Sinh viên tự viết lại để luyện tập —
cấu trúc hoàn toàn tương tự DepartmentDAL ở Phần A.


4.5. Presentation Layer — Web project
Controller chỉ phụ thuộc vào interface của Application (IEmployeeService, IDepartmentService), hoàn toàn
không biết đến EmployeeRepository hay ADO.NET:

//File Web/Controllers/EmployeeController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyNhanSu.Application.Services;
using QuanLyNhanSu.Domain.Entities;

namespace QuanLyNhanSu.Web.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;

        public EmployeeController(IEmployeeService employeeService,
                                   IDepartmentService departmentService)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
        }

        public IActionResult Index()
        {
            var list = _employeeService.GetAll();       // List<EmployeeListItemDto>
            return View(list);
        }

        // Tr v danh sách phòng ban đ đ vào th <select>, có th ch n s n 1 m c.
        private SelectList DepartmentOptions(int? selectedId = null)
        {
            var departments = _departmentService.GetAll();
            return new SelectList(departments, "DeptId", "DeptName", selectedId);
        }

        public IActionResult Create()
        {
            ViewBag.Departments = DepartmentOptions();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            var (success, error) = _employeeService.Create(employee);
            if (!success)
            {
                ModelState.AddModelError("", error!);
                ViewBag.Departments = DepartmentOptions(employee.DeptId);


                                                   24


---

                                                        3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

                return View(employee);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var employee = _employeeService.GetById(id);
            if (employee == null) return NotFound();

            ViewBag.Departments = DepartmentOptions(employee.DeptId);
            return View(employee);
        }

        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            var (success, error) = _employeeService.Update(employee);
            if (!success)
            {
                ModelState.AddModelError("", error!);
                ViewBag.Departments = DepartmentOptions(employee.DeptId);
                return View(employee);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var employee = _employeeService.GetById(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _employeeService.Delete(id);
            return RedirectToAction("Index");
        }
    }
}

View danh sách — khác biệt so với Phần A là @model bây giờ trỏ tới DTO của Application, không phải
Domain Entity:
Web/Views/Employee/Index.cshtml

@model List<QuanLyNhanSu.Application.DTOs.EmployeeListItemDto>
@{
    ViewData["Title"] = "Danh sách nhân viên";
}
<h2>Danh sách nhân viên</h2>
<a asp-action="Create" class="btn btn-primary mb-3">+ Thêm nhân viên</a>

<table class="table table-bordered table-striped">
    <thead>
        <tr>
             <th>H </th><th>Tên</th><th>Gi i tính</th>
             <th>Ngày sinh</th><th>Đ a ch </th><th>Phòng ban</th><th></th>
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

                                                25


---

                                                             3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

                   <td>@emp.Address</td>
                   <td>@emp.DeptName</td>
                   <td>
                        <a asp-action="Edit" asp-route-id="@emp.EmpId">S a</a> |
                        <a asp-action="Delete" asp-route-id="@emp.EmpId">Xóa</a>
                   </td>
               </tr>
        }
    </tbody>
</table>

View Create.cshtml, Edit.cshtml, Delete.cshtml có giao diện HTML giống hệt Phần A (vì UI không đổi), chỉ
khác      @model          trỏ       tới      QuanLyNhanSu.Domain.Entities.Employee         thay       vì
QuanLyNhanSu.Web.Models.Employee.

4.6. Đăng ký Dependency Injection
Đây là nơi duy nhất "kết nối" Presentation, Application và Infrastructure lại với nhau — gọi là Composition
Root:

//File Web/Program.cs
using QuanLyNhanSu.Application.Interfaces;
using QuanLyNhanSu.Application.Services;
using QuanLyNhanSu.Infrastructure;
using QuanLyNhanSu.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Infrastructure
builder.Services.AddScoped<SqlConnectionFactory>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();

// Application
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Employee}/{action=Index}/{id?}");

app.Run();




Nhận xét: Web project có tham chiếu tới Infrastructure trong file .csproj (để cài NuGet package của
Infrastructure và đăng ký DI ở Program.cs), nhưng KHÔNG có Controller hay View nào gọi trực tiếp
EmployeeRepository — mọi truy cập đều đi qua interface. Nếu muốn đổi ADO.NET sang Dapper hoặc EF
Core, ta chỉ cần viết lại Infrastructure và sửa dòng đăng ký DI này — Domain, Application và toàn bộ
Controller/View giữ nguyên không đổi.


4.7. Luồng xử lý minh họa
Cùng thao tác xem danh sách nhân viên tại /Employee/Index, nhưng luồng đi qua các interface:

                                                    26


---

                                                              3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

 1. Trình duyệt gửi HTTP GET /Employee/Index.
 2. EmployeeController.Index() gọi _employeeService.GetAll() — biến _employeeService có kiểu
    IEmployeeService (interface).
 3. Tại thời điểm chạy (runtime), DI Container đưa vào một EmployeeService thật sự (đã được đăng ký ở
    Program.cs).
 4. EmployeeService.GetAll() gọi _employeeRepository.GetAll() và _departmentRepository.GetAll() (đều là
    interface).
 5. DI Container đưa vào EmployeeRepository / DepartmentRepository thật (Infrastructure), thực thi
    ADO.NET, trả về danh sách Entity.
 6. EmployeeService kết hợp (join) dữ liệu Employee và Department trong bộ nhớ, tạo ra
    List<EmployeeListItemDto>.
 7. Controller nhận DTO, trả về View(list); View render HTML.
So với Phần A, khác biệt quan trọng nhất là ở bước 2 và 4: Controller và Service không gọi thẳng một class cụ
thể, mà gọi qua interface — lớp cài đặt thật sự được "tiêm" vào từ bên ngoài. Đây là kỹ thuật Dependency
Inversion, nền tảng giúp Clean Architecture đạt được tính độc lập giữa các tầng.




                                                     27


---

                                                                   3-Layer Architecture & Clean Architecture — ASP.NET Core MVC




5. So sánh triển khai thực tế
Bảng dưới đây so sánh trực tiếp những gì đã viết ở Phần A và Phần B, thay vì so sánh lý thuyết chung chung:

Khía cạnh                   3-Layer Architecture (Phần A)                  Clean Architecture (Phần B)

                            Models/ trong cùng project, có cả DeptName     Domain/Entities/ tách riêng, thuần túy
Nơi chứa Entity
                            phục vụ hiển thị                               không lẫn dữ liệu hiển thị

                                                                           Interface (IDepartmentRepository,
BLL/Service phụ thuộc vào   DAL cụ thể (DepartmentDAL, EmployeeDAL)
                                                                           IEmployeeRepository)

Controller phụ thuộc vào    BLL cụ thể (EmployeeBLL)                       Interface Service (IEmployeeService)

                                                                           Chỉ viết lại Infrastructure và dòng đăng ký
Đổi ADO.NET sang            Phải sửa DAL; nếu đổi chữ ký phương thức,
                                                                           DI; Domain, Application, Controller/View
Dapper/EF Core              BLL và Controller có thể bị ảnh hưởng
                                                                           không đổi

                            Khó — muốn test EmployeeBLL mà không
Viết Unit Test cho nghiệp                                                  Dễ — thay IEmployeeRepository bằng bản
                            đụng CSDL thật phải sửa code (thêm
vụ                                                                         giả (mock/fake) khi test EmployeeService
                            interface)

Độ phức tạp khi mới bắt                                                    Cao hơn — phải hiểu tham chiếu project,
                            Thấp — một project, dễ định vị file
đầu                                                                        DI với interface

                            Đồ án môn học, ứng dụng nhỏ, một nhóm          Ứng dụng lớn, nhiều người/nhóm cùng
Phù hợp quy mô
                            phát triển                                     phát triển song song, vòng đời dài



Nhận xét: nếu chỉ nhìn kết quả chạy trên trình duyệt, hai ứng dụng ở Phần A và Phần B giống hệt nhau —
cùng giao diện, cùng chức năng. Sự khác biệt chỉ lộ ra khi cần bảo trì, mở rộng hoặc kiểm thử. Đây chính là
điều cần phải nhận thức được được qua bài thực hành này.


6. Bài tập tự thực hành đề xuất
Sau khi triển khai xong cả hai phiên bản, sinh viên nên tự làm thêm các bài tập sau để hiểu sâu hơn:
  • Bài 1: Thêm chức năng tìm kiếm nhân viên theo tên hoặc theo phòng ban trên trang Index (thêm ô input
    + nút Tìm kiếm, viết thêm phương thức Search ở DAL/Repository).
  • Bài 2: Thêm phân trang (paging) cho danh sách nhân viên khi số lượng bản ghi lớn.
  • Bài 3: Thêm ràng buộc không cho xóa một Department nếu vẫn còn Employee thuộc phòng ban đó
    (kiểm tra ở BLL/Service trước khi gọi Delete).
  • Bài 4 (nâng cao): Ở phiên bản Clean Architecture, thử thay EmployeeRepository dùng ADO.NET bằng
    một bản cài đặt khác dùng Dapper, chỉ sửa trong project Infrastructure và dòng đăng ký DI ở
    Program.cs. Quan sát xem Domain, Application và Web có phải sửa dòng nào không.
  • Bài 5: Thêm validate dữ liệu chặt chẽ hơn (ví dụ: Birthday không được lớn hơn ngày hiện tại, Gender chỉ
    nhận "Nam" hoặc "Nữ") ở tầng BLL/Service — không kiểm tra ở Controller hay View.




                                                           28


---

                                                                  3-Layer Architecture & Clean Architecture — ASP.NET Core MVC




7. Phụ lục
Phụ lục A — Script SQL đầy đủ
Phụ lục A — QuanLyNhanSu_CreateDB.sql
CREATE DATABASE QuanLyNhanSu;
GO
USE QuanLyNhanSu;
GO

CREATE TABLE Department (
    DeptId    INT IDENTITY(1,1) PRIMARY KEY,
    DeptName NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Employee (
    EmpId      INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName   NVARCHAR(50) NOT NULL,
    Gender     NVARCHAR(10) NULL,
    Birthday   DATE          NULL,
    Address    NVARCHAR(200) NULL,
    DeptId     INT           NOT NULL,
    CONSTRAINT FK_Employee_Department
        FOREIGN KEY (DeptId) REFERENCES Department(DeptId)
);
GO

-- D li u m u
INSERT INTO Department (DeptName) VALUES
    (N'Phòng K thu t'),
    (N'Phòng Kinh doanh'),
    (N'Phòng Nhân s ');
GO

INSERT INTO Employee (FirstName, LastName, Gender, Birthday, Address, DeptId) VALUES
    (N'An',   N'Nguy n Văn', N'Nam', '1995-03-12', N'12 Lê L i, Hu ',        1),
    (N'Bình', N'Tr n Th ',   N'N ', '1997-07-20', N'45 Hùng V ng, Hu ',      2),
    (N'C ng',N'Lê Văn',      N'Nam', '1993-11-05', N'8 Nguy n Hu , Hu ',     1),
    (N'Dung', N'Ph m Th ',   N'N ', '1998-01-30', N'23 Bà Tri u, Hu ',       3);
GO



Phụ lục B — Danh sách NuGet Package cần thiết

Package                             Project cần cài                              Mục đích

                                                                                 Kết nối và thao tác với SQL Server
                                    Phần A: Web project. Phần B: chỉ project
Microsoft.Data.SqlClient                                                         bằng ADO.NET (SqlConnection,
                                    Infrastructure.
                                                                                 SqlCommand, SqlDataReader).



Lệnh cài đặt (chạy trong thư mục project tương ứng):

dotnet add package Microsoft.Data.SqlClient



Phụ lục C — Checklist triển khai từng bước
Với 3-Layer Architecture (Phần A)

                                                        29


---

                                                              3-Layer Architecture & Clean Architecture — ASP.NET Core MVC

 •    Tạo project ASP.NET Core MVC (dotnet new mvc -n QuanLyNhanSu.Web).
 •    Chạy script SQL tạo cơ sở dữ liệu (Phụ lục A).
 •    Cài NuGet Microsoft.Data.SqlClient.
 •    Khai báo ConnectionStrings trong appsettings.json.
 •    Tạo Models/Department.cs, Models/Employee.cs.
 •    Tạo DAL/DbHelper.cs, DAL/DepartmentDAL.cs, DAL/EmployeeDAL.cs.
 •    Tạo BLL/DepartmentBLL.cs, BLL/EmployeeBLL.cs.
 •    Đăng ký DbHelper, DAL, BLL vào DI Container trong Program.cs.
 •    Tạo DepartmentController, EmployeeController với đủ 4 action Index/Create/Edit/Delete.
 •    Tạo các View tương ứng (Index, Create, Edit, Delete) cho cả 2 Controller.
 •    Chạy thử, kiểm tra đủ 4 chức năng CRUD cho cả Department và Employee.

Với Clean Architecture (Phần B)
 •    Tạo Solution và 4 project: Domain, Application, Infrastructure, Web (Class Library / ASP.NET Core
     MVC).
 •    Thiết lập tham chiếu project: Application → Domain; Infrastructure → Application, Domain; Web →
     Application, Infrastructure.
 •    Chạy script SQL tạo cơ sở dữ liệu (Phụ lục A).
 •    Cài NuGet Microsoft.Data.SqlClient vào project Infrastructure.
 •    Tạo Domain/Entities/Department.cs, Domain/Entities/Employee.cs.
 •    Tạo Application/Interfaces/IDepartmentRepository.cs, IEmployeeRepository.cs.
 •    Tạo Application/DTOs/EmployeeListItemDto.cs.
 •    Tạo Application/Services (interface + class) cho Department và Employee.
 •    Tạo Infrastructure/SqlConnectionFactory.cs.
 •    Tạo Infrastructure/Repositories/DepartmentRepository.cs, EmployeeRepository.cs.
 •    Khai báo ConnectionStrings trong appsettings.json của project Web.
 •    Đăng ký toàn bộ interface ↔ class cụ thể vào DI Container trong Program.cs của Web.
 •    Tạo Controller và View tương tự Phần A (chỉnh lại @model cho đúng namespace).
 •    Chạy thử, kiểm tra đủ 4 chức năng CRUD cho cả Department và Employee.




                                                       30


---

