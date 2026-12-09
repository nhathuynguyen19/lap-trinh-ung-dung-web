using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080025.BusinessLayer;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.WebApp.Controllers;

[Authorize(Roles = WebUserRoles.Admin)]
public class CategoryController(
    CategoryService service,
    ILogger<CategoryController> logger) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        search = search?.Trim();
        ViewData["Search"] = search;

        var categories = await service.ListAsync();

        var categoryNames = categories.ToDictionary(item => item.CategoryId, item => item.CategoryName);
        ViewData["CategoryNames"] = categoryNames;

        if (!string.IsNullOrWhiteSpace(search))
        {
            categories = categories.Where(item => string.Join(" ",
                item.CategoryId,
                item.CategoryName,
                item.ParentCategoryId,
                item.ParentCategoryId.HasValue
                    ? categoryNames.GetValueOrDefault(item.ParentCategoryId.Value)
                    : null,
                item.Description,
                item.IsActive ? "Hoạt động" : "Ngừng hoạt động")
                .Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        return View(categories.ToList());
    }

    public async Task<IActionResult> Details(int id)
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

    public IActionResult Create() => View(new Category());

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
            return View(await service.GetAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("CategoryName,ParentCategoryId,Description,IsActive")] Category data)
    {
        if (!ModelState.IsValid)
        {
            return View(data);
        }

        try
        {
            await service.AddAsync(data);
            TempData["Success"] = "Đã thêm dữ liệu.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Thao tác danh mục thất bại");
            ModelState.AddModelError("", "Không thể lưu. Kiểm tra dữ liệu và mã trùng.");
            return View(data);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("CategoryId,CategoryName,ParentCategoryId,Description,IsActive")] Category data)
    {
        if (id != data.CategoryId)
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
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Thao tác danh mục thất bại");
            ModelState.AddModelError("", "Không thể cập nhật. Kiểm tra dữ liệu.");
            return View(data);
        }
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Thao tác danh mục thất bại");
            ModelState.AddModelError("", "Không thể xóa dữ liệu đang được sử dụng hoặc không còn tồn tại.");
            try
            {
                return View("Delete", await service.GetAsync(id));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
