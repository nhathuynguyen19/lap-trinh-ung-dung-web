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
    public async Task<IActionResult> Create(string loanCode, int memberId, string? barcode)
    {
        try { using var c=_db.GetConnection(); await c.ExecuteAsync(@"INSERT INTO ""Loans"" (""LoanCode"",""MemberId"") VALUES (@loanCode,@memberId)", new { loanCode, memberId }); if(!string.IsNullOrWhiteSpace(barcode)){ var loanId=await c.ExecuteScalarAsync<int>(@"SELECT ""LoanId"" FROM ""Loans"" WHERE ""LoanCode""=@loanCode",new{loanCode}); var copyId=await c.ExecuteScalarAsync<int?>(@"SELECT ""BookCopyId"" FROM ""BookCopies"" WHERE ""Barcode""=@barcode AND ""Status""='Available'",new{barcode}); if(copyId==null) throw new Exception("Bản sao không sẵn sàng."); await c.ExecuteAsync(@"INSERT INTO ""LoanItems"" (""LoanId"",""BookCopyId"",""DueAt"") VALUES (@loanId,@copyId,LOCALTIMESTAMP+INTERVAL '14 days')",new{loanId,copyId}); await c.ExecuteAsync(@"UPDATE ""BookCopies"" SET ""Status""='OnLoan' WHERE ""BookCopyId""=@copyId",new{copyId}); } TempData["Success"]="Đã tạo phiếu mượn, hạn 14 ngày."; }
        catch(Exception ex){ TempData["Error"]=ex.Message; }
        return RedirectToAction(nameof(Index));
    }
}
