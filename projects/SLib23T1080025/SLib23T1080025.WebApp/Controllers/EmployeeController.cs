using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Dapper;
using SLib23T1080025.DataLayer.Postgresql;
namespace SLib23T1080025.WebApp.Controllers;
[Authorize(Roles = WebUserRoles.Admin)]
public class EmployeeController : Controller
{
    private readonly DbHelper _db;
    public EmployeeController(DbHelper db) => _db = db;
    public IActionResult Index() => View();
    [HttpPost][ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string firstName, string lastName, string email)
    {
        try { using var c=_db.GetConnection(); await c.ExecuteAsync(@"INSERT INTO ""Employees"" (""FirstName"",""LastName"",""Email"",""IsWorking"") VALUES (@firstName,@lastName,@email,true)", new { firstName, lastName, email }); TempData["Success"]="Đã thêm nhân viên."; }
        catch(Exception ex){ TempData["Error"]=ex.Message; }
        return RedirectToAction(nameof(Index));
    }
    [HttpPost][ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int employeeId)
    {
        try { using var c=_db.GetConnection(); var n=await c.ExecuteAsync(@"UPDATE ""Employees"" SET ""IsWorking""=false WHERE ""EmployeeId""=@employeeId", new { employeeId }); if(n==0) throw new Exception("Không tìm thấy nhân viên."); TempData["Success"]="Đã ngừng làm việc nhân viên."; }
        catch(Exception ex){ TempData["Error"]=ex.Message; }
        return RedirectToAction(nameof(Index));
    }
}
