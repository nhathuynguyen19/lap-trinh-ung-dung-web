using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080025.BusinessLayer;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.WebApp.Controllers;

/// <summary>
/// Quản lý bản sao sách theo đầu sách: danh sách, thêm kèm vị trí,
/// sửa barcode/vị trí/trạng thái/tình trạng và xóa có kiểm tra lịch sử.
/// Phân quyền Admin hoặc Employee như BookController.
/// </summary>
[Authorize(Roles = WebUserRoles.Admin + "," + WebUserRoles.Employee)]
public class BookCopyController(
    BookCopyService bookCopyService,
    LocationService locationService,
    ILogger<BookCopyController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int bookId)
    {
        try
        {
            var data = await bookCopyService.GetListByBookAsync(bookId);
            ViewData["BookTitle"] = data.BookTitle;
            ViewData["BookId"] = data.BookId;
            ViewData["Locations"] = await locationService.ListAsync();
            return View(data);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        int bookId, string barcode, int? locationId, string copyCondition = "Good")
    {
        try
        {
            await bookCopyService.AddAsync(new BookCopy
            {
                BookId = bookId,
                Barcode = barcode,
                LocationId = locationId,
                CopyCondition = copyCondition,
                CopyStatus = "Available"
            });
            TempData["Success"] = $"Đã thêm bản sao '{barcode?.Trim()}'.";
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentException ex)
        {
            TempData["Error"] = FriendlyError.Message(ex);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể thêm bản sao cho đầu sách {BookId}", bookId);
            TempData["Error"] = "Không thể thêm bản sao. Kiểm tra mã vạch và dữ liệu nhập.";
        }

        return RedirectToAction(nameof(Index), new { bookId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var copy = await bookCopyService.GetAsync(id);
            ViewData["Locations"] = await locationService.ListAsync();
            return View(copy);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("BookCopyId,Barcode,LocationId,AcquisitionDate,AcquisitionPrice,CopyCondition,CopyStatus,Notes")]
        BookCopy data)
    {
        if (id != data.BookCopyId)
        {
            return NotFound();
        }

        try
        {
            await bookCopyService.UpdateAsync(data);
            TempData["Success"] = $"Đã cập nhật bản sao '{data.Barcode}'.";
            var saved = await bookCopyService.GetAsync(id);
            return RedirectToAction(nameof(Index), new { bookId = saved.BookId });
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            ModelState.AddModelError(string.Empty, FriendlyError.Message(ex));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể cập nhật bản sao {BookCopyId}", id);
            ModelState.AddModelError(string.Empty, "Không thể cập nhật bản sao sách.");
        }

        try
        {
            var current = await bookCopyService.GetAsync(id);
            data.BookId = current.BookId;
            ViewData["Locations"] = await locationService.ListAsync();
            return View(SLib23T1080025.Models.DTOs.BookCopyDTO.From(current, data));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            return View(await bookCopyService.GetAsync(id));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var bookId = await bookCopyService.DeleteAsync(id);
            TempData["Success"] = "Đã xóa bản sao sách.";
            return RedirectToAction(nameof(Index), new { bookId });
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = FriendlyError.Message(ex);
            return RedirectToAction(nameof(Delete), new { id });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể xóa bản sao {BookCopyId}", id);
            TempData["Error"] = "Không thể xóa bản sao sách.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }
}
