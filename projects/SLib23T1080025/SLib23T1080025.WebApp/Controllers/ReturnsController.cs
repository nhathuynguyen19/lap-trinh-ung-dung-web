using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080025.BusinessLayer;
using SLib23T1080025.Models.DTOs;
namespace SLib23T1080025.WebApp.Controllers;

[Authorize(Roles = WebUserRoles.Admin + "," + WebUserRoles.Employee)]
public class ReturnsController(LoanService loans) : Controller
{
    public async Task<IActionResult> Index(string? keyword)
    {
        var vm = new ReturnsViewModel { Keyword = keyword };
        try { vm.Loans = await loans.FindActiveLoansAsync(keyword); }
        catch (Exception ex) { vm.Error = FriendlyError.Message(ex); }
        return View(vm);
    }

    [HttpPost][ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int loanId, int[]? itemIds, string? condition, string? keyword)
    {
        try
        {
            var r = await loans.ReturnAsync(loanId, itemIds, condition);
            var fine = r.TotalFine > 0 ? $" Phí quá hạn: {r.TotalFine:N0}đ." : " Không có phí quá hạn.";
            var rest = r.LoanCompleted ? " Phiếu đã hoàn tất." : $" Còn {r.RemainingCount} cuốn chưa trả.";
            TempData["Success"] = $"Đã ghi nhận trả {r.ReturnedCount} cuốn của phiếu {r.LoanCode}.{fine}{rest}";
        }
        catch (Exception ex) { TempData["Error"] = FriendlyError.Message(ex); }
        return RedirectToAction(nameof(Index), new { keyword });
    }
}

public class ReturnsViewModel
{
    public string? Keyword { get; set; }
    public List<ActiveLoanDTO> Loans { get; set; } = new();
    public string? Error { get; set; }
}
