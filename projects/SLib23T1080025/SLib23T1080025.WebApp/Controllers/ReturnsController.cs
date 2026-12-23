using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Dapper;
using SLib23T1080025.DataLayer.Postgresql;
namespace SLib23T1080025.WebApp.Controllers;
[Authorize(Roles = WebUserRoles.Admin + "," + WebUserRoles.Employee)]
public class ReturnsController : Controller
{
    private readonly DbHelper _db;
    public ReturnsController(DbHelper db) => _db = db;
    public IActionResult Index() => View();
    [HttpPost][ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(string loanCode)
    {
        try { using var c=_db.GetConnection(); await c.ExecuteAsync(@"UPDATE ""Loans"" SET ""LoanStatus""='Completed' WHERE ""LoanCode""=@loanCode", new { loanCode }); TempData["Success"]="Đã ghi nhận trả sách."; }
        catch(Exception ex){ TempData["Error"]=ex.Message; }
        return RedirectToAction(nameof(Index));
    }
}
