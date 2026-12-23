using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Dapper;
using SLib23T1080025.DataLayer.Postgresql;
namespace SLib23T1080025.WebApp.Controllers;
[Authorize(Roles = WebUserRoles.Admin + "," + WebUserRoles.Employee)]
public class BorrowingController : Controller
{
    private readonly DbHelper _db;
    public BorrowingController(DbHelper db) => _db = db;
    public IActionResult Index() => View();
    [HttpPost][ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string loanCode, int memberId)
    {
        try { using var c=_db.GetConnection(); await c.ExecuteAsync(@"INSERT INTO ""Loans"" (""LoanCode"",""MemberId"") VALUES (@loanCode,@memberId)", new { loanCode, memberId }); TempData["Success"]="Đã tạo phiếu mượn."; }
        catch(Exception ex){ TempData["Error"]=ex.Message; }
        return RedirectToAction(nameof(Index));
    }
}
