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
        try { using var c=_db.GetConnection(); var n=await c.ExecuteAsync(@"UPDATE ""Loans"" SET ""LoanStatus""='Completed' WHERE ""LoanCode""=@loanCode AND ""LoanStatus""='Active'", new { loanCode }); if(n==0) throw new Exception("Không tìm thấy phiếu mượn đang hoạt động."); await c.ExecuteAsync(@"UPDATE ""LoanItems"" SET ""ItemStatus""='Returned',""ReturnedAt""=LOCALTIMESTAMP WHERE ""LoanId"" IN (SELECT ""LoanId"" FROM ""Loans"" WHERE ""LoanCode""=@loanCode) AND ""ReturnedAt"" IS NULL",new{loanCode}); await c.ExecuteAsync(@"UPDATE ""BookCopies"" SET ""Status""='Available' WHERE ""BookCopyId"" IN (SELECT ""BookCopyId"" FROM ""LoanItems"" WHERE ""LoanId"" IN (SELECT ""LoanId"" FROM ""Loans"" WHERE ""LoanCode""=@loanCode))",new{loanCode}); TempData["Success"]="Đã ghi nhận trả sách."; }
        catch(Exception ex){ TempData["Error"]=ex.Message; }
        return RedirectToAction(nameof(Index));
    }
}
