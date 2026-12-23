using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080025.BusinessLayer;
using SLib23T1080025.Models.DTOs;
namespace SLib23T1080025.WebApp.Controllers;

[Authorize(Roles = WebUserRoles.Admin + "," + WebUserRoles.Employee)]
public class BorrowingController(LoanService loans) : Controller
{
    public async Task<IActionResult> Index(string? memberKeyword, int? memberId, string? barcode, string[]? queue)
    {
        var vm = new BorrowingViewModel { MemberKeyword = memberKeyword };
        try
        {
            vm.Members = await loans.SearchMembersAsync(memberKeyword);
            var codes = (queue ?? []).ToList();
            if (!string.IsNullOrWhiteSpace(barcode) && !codes.Contains(barcode.Trim(), StringComparer.OrdinalIgnoreCase))
                codes.Add(barcode.Trim());
            vm.Queue = await loans.BuildQueueAsync(codes);
            if (memberId is > 0) vm.Member = await loans.GetMemberCardAsync(memberId.Value);
        }
        catch (Exception ex) { vm.Error = FriendlyError.Message(ex); }
        return View(vm);
    }

    [HttpPost][ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int memberId, string[]? queue, string? notes)
    {
        try
        {
            var r = await loans.BorrowAsync(memberId, queue, notes);
            TempData["Success"] = $"Đã tạo phiếu {r.LoanCode} cho {r.MemberName}: {r.ItemCount} cuốn, hạn trả {r.DueAt:dd/MM/yyyy}.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Error"] = FriendlyError.Message(ex);
            return RedirectToAction(nameof(Index), new { memberId, queue });
        }
    }
}

public class BorrowingViewModel
{
    public string? MemberKeyword { get; set; }
    public List<MemberLoanCardDTO> Members { get; set; } = new();
    public MemberLoanCardDTO? Member { get; set; }
    public List<CopyQueueItemDTO> Queue { get; set; } = new();
    public string? Error { get; set; }
    public bool CanConfirm => Member != null && Member.BlockedReason == null && Queue.Count > 0
        && Queue.All(q => q.IsReady) && Queue.Count <= Member.RemainingQuota;
}
