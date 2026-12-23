using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080025.BusinessLayer;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.WebApp.Controllers;

[Authorize(Roles = WebUserRoles.Admin)]
public class PublisherController(
    PublisherService service,
    ILogger<PublisherController> logger) : Controller
{
    public async Task<IActionResult> Index(string? search, string? sort)
    {
        search = search?.Trim();
        sort = CatalogText.NormalizeSort(sort);
        ViewData["Search"] = search;
        ViewData["Sort"] = sort;

        var publishers = await service.SearchAsync(search, sort);


        return View(publishers.ToList());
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

    public IActionResult Create() => View(new Publisher());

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
        [Bind("PublisherName,Address,Phone,Email,Website,IsActive")] Publisher data)
    {
        if (!ModelState.IsValid)
        {
            return View(data);
        }

        try
        {
            await service.AddAsync(data);
            TempData["Success"] = $"Đã thêm nhà xuất bản '{data.PublisherName}'.";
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
        [Bind("PublisherId,PublisherName,Address,Phone,Email,Website,IsActive")] Publisher data)
    {
        if (id != data.PublisherId)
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
            TempData["Success"] = $"Đã cập nhật nhà xuất bản '{data.PublisherName}'."; 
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
            TempData["Success"] = $"Đã xóa nhà xuất bản '{item.PublisherName}'."; 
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
