using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080025.BusinessLayer;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.WebApp.Controllers;

[Authorize(Roles = WebUserRoles.Admin)]
public class MemberTypeController(
    MemberTypeService service,
    ILogger<MemberTypeController> logger) : Controller
{
    public async Task<IActionResult> Index(string? search, string? sort)
    {
        search = search?.Trim();
        sort = CatalogText.NormalizeSort(sort);
        ViewData["Search"] = search;
        ViewData["Sort"] = sort;

        var memberTypes = await service.SearchAsync(search, sort);


        return View(memberTypes.ToList());
    }

    public async Task<IActionResult> Details(int id)
    {
        try
        {
            ViewData["UsageCount"] = await service.UsageCountAsync(id);
            ViewData["SecondaryUsageCount"] = await service.SecondaryUsageCountAsync(id);
            return View(await service.GetAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    public IActionResult Create() => View(new MemberType());

    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            return View(await service.GetAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            ViewData["UsageCount"] = await service.UsageCountAsync(id);
            ViewData["SecondaryUsageCount"] = await service.SecondaryUsageCountAsync(id);
            return View(await service.GetAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("TypeName,MaxActiveLoans,LoanPeriodDays,MaxRenewals,IsActive")] MemberType data)
    {
        if (!ModelState.IsValid)
        {
            return View(data);
        }

        try
        {
            await service.AddAsync(data);
            TempData["Success"] = $"Đã thêm loại độc giả '{data.TypeName}'.";
            return RedirectToAction(nameof(Index));
        }
        catch (CatalogValidationException ex)
        {
            ModelState.AddModelError(ex.FieldName, ex.Message);
            return View(data);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Thao tác danh mục thất bại");
            ModelState.AddModelError("", "Không thể lưu do lỗi hệ thống. Dữ liệu đã nhập được giữ nguyên, hãy thử lại.");
            return View(data);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("MemberTypeId,TypeName,MaxActiveLoans,LoanPeriodDays,MaxRenewals,IsActive")] MemberType data)
    {
        if (id != data.MemberTypeId)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(data);
        }

        try
        {
            await service.UpdateAsync(data);
            TempData["Success"] = $"Đã cập nhật loại độc giả '{data.TypeName}'."; 
            return RedirectToAction(nameof(Index));
        }
        catch (CatalogValidationException ex)
        {
            ModelState.AddModelError(ex.FieldName, ex.Message);
            return View(data);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Thao tác danh mục thất bại");
            ModelState.AddModelError("", "Không thể cập nhật do lỗi hệ thống. Dữ liệu đã nhập được giữ nguyên, hãy thử lại.");
            return View(data);
        }
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var item = await service.GetAsync(id);
            await service.DeleteAsync(id);
            TempData["Success"] = $"Đã xóa loại độc giả '{item.TypeName}'."; 
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Thao tác danh mục thất bại");
            ModelState.AddModelError("", ex is CatalogValidationException ? ex.Message : "Không thể xóa do lỗi hệ thống hoặc dữ liệu không còn tồn tại.");
            try
            {
                ViewData["UsageCount"] = await service.UsageCountAsync(id);
                ViewData["SecondaryUsageCount"] = await service.SecondaryUsageCountAsync(id);
                return View("Delete", await service.GetAsync(id));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
