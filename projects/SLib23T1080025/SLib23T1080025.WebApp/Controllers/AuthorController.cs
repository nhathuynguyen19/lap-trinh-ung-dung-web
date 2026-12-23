using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080025.BusinessLayer;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.WebApp.Controllers;

[Authorize(Roles = WebUserRoles.Admin)]
public class AuthorController : Controller
{
    private readonly AuthorService _authorService;
    private readonly ILogger<AuthorController> logger;

    public AuthorController(AuthorService authorService, ILogger<AuthorController> logger)
    {
        _authorService = authorService;
        this.logger = logger;
    }

    /// <summary>
    /// Hiển thị giao diện bổ sung tác giả, chưa xử lý lưu dữ liệu.
    /// </summary>
    /// <returns>View Edit dùng chung với tiêu đề bổ sung tác giả.</returns>

    public async Task<IActionResult> Details(int id)
    {
        if (id <= 0) return NotFound();
        try { var model = await _authorService.GetAsync(id); ViewData["UsageCount"] = await _authorService.UsageCountAsync(id); ViewData["SecondaryUsageCount"] = await _authorService.SecondaryUsageCountAsync(id); return model is null ? NotFound() : View(model); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    public IActionResult Create()
    {
        ViewData["Title"] = "Bổ sung tác giả";
        return View("Edit", new Author { AuthorId = 0 });
    }

    /// <summary>
    /// Lấy dữ liệu tác giả theo ID và hiển thị trên form sửa, chưa xử lý lưu.
    /// </summary>
    /// <param name="id">ID tác giả cần tải để sửa.</param>
    /// <returns>
    /// Tác vụ trả về view chứa tác giả, HTTP 404 nếu ID không hợp lệ hoặc không tồn tại,
    /// hoặc HTTP 500 nếu không thể tải dữ liệu.
    /// </returns>
    public async Task<IActionResult> Edit(int id)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        ViewData["Title"] = "Sửa tác giả";
        try
        {
            var model = await _authorService.GetAsync(id);
            if (model is null)
            {
                return NotFound();
            }

            return View(model);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể tải tác giả {AuthorId} để sửa", id);
            return StatusCode(StatusCodes.Status500InternalServerError,
                "Không thể tải thông tin tác giả.");
        }
    }

    /// <summary>
    /// Lưu tác giả mới hoặc cập nhật tác giả hiện có theo AuthorId.
    /// </summary>
    /// <param name="data">Dữ liệu form; AuthorId bằng 0 để thêm mới, lớn hơn 0 để cập nhật.</param>
    /// <returns>
    /// Tác vụ chuyển về danh sách khi lưu thành công, trả form kèm lỗi khi dữ liệu
    /// không hợp lệ hoặc lưu thất bại, HTTP 404 nếu tác giả cần sửa không tồn tại.
    /// </returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveData(Author data)
    {
        ViewData["Title"] = data.AuthorId == 0 ? "Bổ sung tác giả" : "Sửa tác giả";

        if (data.AuthorId < 0)
        {
            ModelState.AddModelError(nameof(Author.AuthorId), "ID tác giả không hợp lệ.");
        }

        if (string.IsNullOrWhiteSpace(data.AuthorName))
        {
            ModelState.Remove(nameof(Author.AuthorName));
            ModelState.AddModelError(nameof(data.AuthorName), "Tên tác giả không được để trống");
        }

        if (data.BirthDate.HasValue && data.DeathDate.HasValue
            && data.DeathDate.Value < data.BirthDate.Value)
        {
            ModelState.AddModelError(nameof(Author.DeathDate), "Ngày mất phải từ ngày sinh trở đi.");
        }

        if (!ModelState.IsValid)
        {
            return View("Edit", data);
        }

        try
        {
            if (data.AuthorId == 0)
            {
                await _authorService.AddAsync(data);
                TempData["Success"] = $"Đã thêm tác giả '{data.AuthorName}'.";
            }
            else
            {
                await _authorService.UpdateAsync(data);
                TempData["Success"] = $"Đã cập nhật tác giả '{data.AuthorName}'.";
            }

            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (CatalogValidationException ex)
        {
            ModelState.AddModelError(ex.FieldName, ex.Message);
            return View("Edit", data);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể lưu tác giả {AuthorId}", data.AuthorId);
            ModelState.AddModelError("", "Không thể lưu thông tin tác giả do lỗi hệ thống. Dữ liệu đã nhập được giữ nguyên.");
            return View("Edit", data);
        }
    }

    /// <summary>
    /// Tải thông tin tác giả để hiển thị giao diện xác nhận xóa.
    /// </summary>
    /// <param name="id">ID tác giả cần xóa.</param>
    /// <returns>View xác nhận, HTTP 404 nếu không tìm thấy hoặc HTTP 500 nếu tải thất bại.</returns>
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        try
        {
            var model = await _authorService.GetAsync(id);
            if (model is null)
            {
                return NotFound();
            }
            ViewData["UsageCount"] = await _authorService.UsageCountAsync(id);
            ViewData["SecondaryUsageCount"] = await _authorService.SecondaryUsageCountAsync(id);
            return View(model);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể tải tác giả {AuthorId} để xóa", id);
            return StatusCode(StatusCodes.Status500InternalServerError,
                "Không thể tải thông tin tác giả.");
        }
    }

    /// <summary>
    /// Xóa tác giả sau khi người dùng gửi form xác nhận.
    /// </summary>
    /// <param name="id">ID tác giả đã xác nhận xóa.</param>
    /// <returns>Chuyển về Index khi thành công; trả form kèm lỗi hoặc HTTP 404/500 khi thất bại.</returns>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        Author? model = null;
        try
        {
            model = await _authorService.GetAsync(id);
            if (model is null)
            {
                return NotFound();
            }

            await _authorService.DeleteAsync(id);
            TempData["Success"] = $"Đã xóa tác giả '{model.AuthorName}'.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể xóa tác giả {AuthorId}", id);
            if (model is null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Không thể tải thông tin tác giả.");
            }

            ModelState.AddModelError("", ex is CatalogValidationException ? ex.Message : "Không thể xóa tác giả do lỗi hệ thống.");
            ViewData["UsageCount"] = await _authorService.UsageCountAsync(id);
            ViewData["SecondaryUsageCount"] = await _authorService.SecondaryUsageCountAsync(id);
            return View("Delete", model);
        }
    }

    /// <summary>
    /// Lấy danh sách tác giả từ service và hiển thị giao diện danh sách.
    /// </summary>
    /// <param name="search">Từ khóa được chuẩn hóa, lọc theo tên hoặc tiểu sử và giữ lại trên giao diện.</param>
    /// <returns>
    /// Tác vụ trả về view chứa danh sách tác giả; nếu có lỗi, trả danh sách rỗng kèm lỗi ModelState.
    /// </returns>
    public async Task<IActionResult> Index(string? search, string? sort)
    {
        try {
            search = search?.Trim();
            sort = CatalogText.NormalizeSort(sort);
            ViewData["Search"] = search;
            ViewData["Sort"] = sort;
            return View(await _authorService.SearchAsync(search, sort));
        } catch (Exception ex)
        {
            logger.LogError(ex, "Thao tác danh mục thất bại");
            ModelState.AddModelError("", "Không thể tải danh sách tác giả.");
            return View(new List<SLib23T1080025.Models.DTOs.AuthorDTO>());
        }
    }
}
