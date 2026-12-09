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
    public async Task<IActionResult> Index(string? search)
    {
        search = search?.Trim();
        ViewData["Search"] = search;

        var publishers = await service.ListAsync();

        if (!string.IsNullOrWhiteSpace(search))
        {
            publishers = publishers.Where(item => string.Join(" ",
                item.PublisherId,
                item.PublisherName,
                item.Address,
                item.Phone,
                item.Email,
                item.Website,
                item.IsActive ? "Hoạt động" : "Ngừng hoạt động",
                item.CreatedAt.ToString("dd/MM/yyyy HH:mm"))
                .Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        return View(publishers.ToList());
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
