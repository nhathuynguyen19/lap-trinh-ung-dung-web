using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080025.BusinessLayer;

namespace SLib23T1080025.WebApp.Controllers;

/// <summary>
/// Controller chỉ đọc hiển thị danh sách bản sao sách thuộc một đầu sách.
/// Phân quyền cùng BookController: Admin hoặc Employee.
/// </summary>
[Authorize(Roles = WebUserRoles.Admin + "," + WebUserRoles.Employee)]
public class BookCopyController : Controller
{
    private readonly BookCopyService _bookCopyService;

    public BookCopyController(BookCopyService bookCopyService)
    {
        _bookCopyService = bookCopyService
            ?? throw new Exception("Dịch vụ bản sao sách không được null.");
    }

    /// <summary>
    /// Hiển thị danh sách bản sao của đầu sách có mã <paramref name="bookId"/>.
    /// Trả 404 khi mã đầu sách không hợp lệ hoặc đầu sách không tồn tại.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(int bookId)
    {
        try
        {
            var data = await _bookCopyService.GetListByBookAsync(bookId);
            ViewData["BookTitle"] = data.BookTitle;
            ViewData["BookId"] = data.BookId;
            return View(data);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int bookId, string barcode)
    {
        try { await _bookCopyService.AddAsync(bookId, barcode); TempData["Success"] = "Đã thêm bản sao sách."; }
        catch (Exception ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index), new { bookId });
    }
}
