using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080025.BusinessLayer;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.WebApp.Controllers;

[Authorize(Roles = WebUserRoles.Admin + "," + WebUserRoles.Employee)]
public class MemberController(
    MemberService memberService,
    MemberTypeService memberTypeService,
    ILogger<MemberController> logger) : Controller
{
    private const int PageSize = 20;

    public async Task<IActionResult> Index(string? name, int? memberTypeId, string? status, int page = 1)
    {
        try
        {
            var result = await memberService.SearchAsync(name, memberTypeId, status, page, PageSize);
            ViewData["Name"] = name?.Trim();
            ViewData["MemberTypeId"] = memberTypeId;
            ViewData["Status"] = status;
            ViewData["MemberTypes"] = await memberTypeService.ListAsync();
            return View(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể tải danh sách độc giả");
            ModelState.AddModelError(string.Empty, "Không thể tải danh sách độc giả.");
            ViewData["Name"] = name;
            ViewData["MemberTypeId"] = memberTypeId;
            ViewData["Status"] = status;
            ViewData["MemberTypes"] = Enumerable.Empty<MemberType>();
            return View(new SLib23T1080025.Models.DTOs.MemberSearchResult
            {
                Items = Array.Empty<SLib23T1080025.Models.DTOs.MemberDTO>(),
                TotalCount = 0,
                Page = 1,
                PageSize = PageSize
            });
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        try
        {
            return View(await memberService.GetDetailsAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể tải chi tiết độc giả {MemberId}", id);
            TempData["Error"] = "Không thể tải chi tiết độc giả.";
            return RedirectToAction(nameof(Index));
        }
    }

    public async Task<IActionResult> Create()
    {
        await PopulateMemberTypesAsync();
        return View(new Member());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("MemberCode,MemberTypeId,FullName,DateOfBirth,Gender,Email,Phone,Address,Organization,Notes")] Member data)
    {
        if (!ModelState.IsValid)
        {
            await PopulateMemberTypesAsync();
            return View(data);
        }

        try
        {
            await memberService.AddAsync(data);
            TempData["Success"] = "Đã bổ sung độc giả.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể bổ sung độc giả");
            ModelState.AddModelError(string.Empty, "Không thể lưu thông tin độc giả. Kiểm tra mã thẻ và dữ liệu nhập.");
        }

        await PopulateMemberTypesAsync();
        return View(data);
    }

    public async Task<IActionResult> Edit(int id)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        try
        {
            var member = await memberService.GetAsync(id);
            await PopulateMemberTypesAsync();
            return View(member);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("MemberId,MemberCode,MemberTypeId,FullName,DateOfBirth,Gender,Email,Phone,Address,Organization,Notes")] Member data)
    {
        if (id != data.MemberId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await PopulateMemberTypesAsync();
            return View(data);
        }

        try
        {
            await memberService.UpdateProfileAsync(data);
            TempData["Success"] = "Đã cập nhật thông tin độc giả.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể cập nhật độc giả {MemberId}", id);
            ModelState.AddModelError(string.Empty, "Không thể cập nhật thông tin độc giả.");
        }

        await PopulateMemberTypesAsync();
        return View(data);
    }

    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        try
        {
            return View(await memberService.GetAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        try
        {
            await memberService.DeleteAsync(id);
            TempData["Success"] = "Đã xóa độc giả.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            try
            {
                return View("Delete", await memberService.GetAsync(id));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể xóa độc giả {MemberId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "Không thể xóa độc giả.");
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Lock(int id) => await RunMemberActionAsync(id,
        () => memberService.LockAsync(id), "Đã khóa thẻ độc giả.");

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Unlock(int id) => await RunMemberActionAsync(id,
        () => memberService.UnlockAsync(id), "Đã mở khóa thẻ độc giả.");

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RenewCard(int id)
    {
        try
        {
            var member = await memberService.RenewCardAsync(id);
            TempData["Success"] = $"Đã gia hạn thẻ đến {member.ExpiredAt:dd/MM/yyyy}.";
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể gia hạn thẻ độc giả {MemberId}", id);
            TempData["Error"] = "Không thể gia hạn thẻ độc giả.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> RunMemberActionAsync(int id, Func<Task> action, string successMessage)
    {
        try
        {
            await action();
            TempData["Success"] = successMessage;
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể cập nhật trạng thái độc giả {MemberId}", id);
            TempData["Error"] = "Không thể cập nhật trạng thái độc giả.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateMemberTypesAsync() =>
        ViewData["MemberTypes"] = await memberTypeService.ListAsync();
}
