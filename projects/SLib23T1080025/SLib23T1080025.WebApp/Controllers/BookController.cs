using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080025.BusinessLayer;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;
using SLib23T1080025.WebApp.Services;

namespace SLib23T1080025.WebApp.Controllers;

[Authorize(Roles = WebUserRoles.Admin + "," + WebUserRoles.Employee)]
public class BookController : Controller
{
    private readonly BookService _bookService;
    private readonly BookCoverStorage _coverStorage;

    public BookController(BookService bookService, BookCoverStorage coverStorage)
    {
        _bookService = bookService
            ?? throw new Exception("Dịch vụ đầu sách không được null.");
        _coverStorage = coverStorage
            ?? throw new Exception("Dịch vụ lưu ảnh bìa không được null.");
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? publisher, int? language, int? category, string? search, int page = 1, int pageSize = 10)
    {
        BookSearchResult result = await _bookService.SearchAsync(category, publisher, language, search, page, pageSize);

        ViewBag.Publishers = await _bookService.ListPublishersAsync();
        ViewBag.Languages = await _bookService.ListLanguagesAsync();
        ViewBag.Categories = await _bookService.ListCategoriesAsync();
        ViewBag.SelectedPublisher = publisher;
        ViewBag.SelectedLanguage = language;
        ViewBag.SelectedCategory = category;
        ViewBag.SearchKeyword = search;

        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await SetCreateViewBagAsync(Array.Empty<int>(), Array.Empty<int>(), null);
        return View(new Book());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        Book data,
        int[]? assignedAuthors,
        int[]? assignedCategories,
        string? newAuthorName,
        string saveAction,
        IFormFile? coverFile,
        bool removeCover = false)
    {
        assignedAuthors ??= Array.Empty<int>();
        assignedCategories ??= Array.Empty<int>();

        var coverError = await _coverStorage.ValidateAsync(coverFile);
        if (coverError is not null)
            ModelState.AddModelError(nameof(Book.CoverImagePath), coverError);

        if (!ModelState.IsValid)
        {
            await SetCreateViewBagAsync(assignedAuthors, assignedCategories, newAuthorName);
            return View(data);
        }

        string? uploadedCover = null;
        try
        {
            if (coverFile is { Length: > 0 })
            {
                uploadedCover = await _coverStorage.SaveAsync(coverFile);
                data.CoverImagePath = uploadedCover;
            }
            else if (removeCover)
            {
                data.CoverImagePath = null;
            }

            int id = await _bookService.AddWithAssignmentsAsync(
                data, assignedAuthors, assignedCategories, newAuthorName);
            TempData["Success"] = $"Đã thêm đầu sách '{data.Title}' cùng tác giả/phân loại đã chọn.";

            if (saveAction == "continue")
                return RedirectToAction(nameof(Edit), new { id });
            if (saveAction == "new")
                return RedirectToAction(nameof(Create));

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (ex is ArgumentException or KeyNotFoundException)
        {
            _coverStorage.DeleteLocal(uploadedCover);
            ModelState.AddModelError(string.Empty, ex.Message);
            await SetCreateViewBagAsync(assignedAuthors, assignedCategories, newAuthorName);
            return View(data);
        }
        catch (Exception)
        {
            _coverStorage.DeleteLocal(uploadedCover);
            ModelState.AddModelError(string.Empty, "Không thể lưu đầu sách. Vui lòng kiểm tra lại thông tin đã nhập.");
            await SetCreateViewBagAsync(assignedAuthors, assignedCategories, newAuthorName);
            return View(data);
        }
    }

    private async Task SetCreateViewBagAsync(
        IEnumerable<int> selectedAuthorIds,
        IEnumerable<int> selectedCategoryIds,
        string? newAuthorName)
    {
        ViewBag.Publishers = await _bookService.ListPublishersAsync();
        ViewBag.Languages = await _bookService.ListLanguagesAsync();
        ViewBag.Authors = await _bookService.ListAuthorsAsync();
        ViewBag.Categories = await _bookService.ListCategoriesAsync();
        ViewBag.SelectedAuthorIds = selectedAuthorIds.Distinct().ToHashSet();
        ViewBag.SelectedCategoryIds = selectedCategoryIds.Distinct().ToHashSet();
        ViewBag.NewAuthorName = newAuthorName;
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            BookEditData editData = await _bookService.GetEditDataAsync(id);
            SetEditViewBag(editData);
            return View(editData.Book);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Book data, int[] assignedAuthors, int[] assignedCategories, string action, string? newAuthorName, IFormFile? coverFile, bool removeCover = false)
    {
        // Nút "Thêm tác giả": chỉ tạo tác giả mới bằng tên rồi hiển thị lại
        // màn hình cập nhật (tác giả mới nằm ở danh sách chưa gán), không lưu sách.
        if (action == "quickAdd")
        {
            try
            {
                await _bookService.QuickAddAuthorAsync(newAuthorName ?? string.Empty);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Không thể thêm tác giả. Vui lòng kiểm tra lại tên đã nhập.");
            }

            return await RedisplayEdit(data.BookId, assignedAuthors, assignedCategories, data, newAuthorName);
        }

        var coverError = await _coverStorage.ValidateAsync(coverFile);
        if (coverError is not null)
            ModelState.AddModelError(nameof(Book.CoverImagePath), coverError);

        if (!ModelState.IsValid)
        {
            return await RedisplayEdit(data.BookId, assignedAuthors, assignedCategories, data, newAuthorName);
        }

        string? uploadedCover = null;
        string? previousCover = null;
        try
        {
            previousCover = (await _bookService.GetDetailAsync(data.BookId)).CoverImagePath;
            if (coverFile is { Length: > 0 })
            {
                uploadedCover = await _coverStorage.SaveAsync(coverFile);
                data.CoverImagePath = uploadedCover;
            }
            else if (removeCover)
            {
                data.CoverImagePath = null;
            }

            await _bookService.UpdateAsync(data, assignedAuthors ?? Array.Empty<int>(), assignedCategories ?? Array.Empty<int>());

            // Chỉ xóa file cục bộ cũ sau khi CSDL đã trỏ sang ảnh mới/không còn ảnh.
            if ((uploadedCover is not null || removeCover)
                && !string.Equals(previousCover, data.CoverImagePath, StringComparison.OrdinalIgnoreCase))
            {
                _coverStorage.DeleteLocal(previousCover);
            }
            TempData["Success"] = $"Đã cập nhật đầu sách '{data.Title}'.";
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            _coverStorage.DeleteLocal(uploadedCover);
            return NotFound();
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return await RedisplayEdit(data.BookId, assignedAuthors, assignedCategories, data, newAuthorName);
        }
        catch (Exception)
        {
            _coverStorage.DeleteLocal(uploadedCover);
            ModelState.AddModelError(string.Empty, "Không thể cập nhật đầu sách. Vui lòng kiểm tra lại thông tin đã nhập.");
            return await RedisplayEdit(data.BookId, assignedAuthors, assignedCategories, data, newAuthorName);
        }
    }

    /// <summary>
    /// Hiển thị lại trang cập nhật, giữ nguyên các lựa chọn tác giả/phân loại vừa gửi
    /// và tên tác giả mới (nếu có) thay vì nạp lại toàn bộ từ CSDL.
    /// </summary>
    private async Task<IActionResult> RedisplayEdit(int bookId, int[] postedAuthorIds, int[] postedCategoryIds, Book data, string? newAuthorName)
    {
        BookEditData editData;
        try
        {
            editData = await _bookService.GetEditDataAsync(bookId);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        var wantedAuthors = (postedAuthorIds ?? Array.Empty<int>()).Distinct().ToList();
        var wantedCategories = (postedCategoryIds ?? Array.Empty<int>()).Distinct().ToList();

        // Tất cả tác giả/phân loại có trong 2 danh sách trả về, phân bổ theo id đã gửi
        // để các lựa chọn chưa lưu không bị mất khi hiển thị lại form.
        var allAuthors = editData.AssignedAuthors
            .Concat(editData.AvailableAuthors)
            .DistinctBy(a => a.AuthorId)
            .ToList();
        var allCategories = editData.AssignedCategories
            .Concat(editData.AvailableCategories)
            .DistinctBy(c => c.CategoryId)
            .ToList();

        editData.AssignedAuthors = allAuthors.Where(a => wantedAuthors.Contains(a.AuthorId)).ToList();
        editData.AvailableAuthors = allAuthors.Where(a => !wantedAuthors.Contains(a.AuthorId)).ToList();
        editData.AssignedCategories = allCategories.Where(c => wantedCategories.Contains(c.CategoryId)).ToList();
        editData.AvailableCategories = allCategories.Where(c => !wantedCategories.Contains(c.CategoryId)).ToList();

        SetEditViewBag(editData);
        ViewBag.NewAuthorName = newAuthorName;
        return View(data);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            BookDTO detail = await _bookService.GetDetailAsync(id);
            return View(detail);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _bookService.SoftDeleteBookAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception)
        {
            ModelState.AddModelError(string.Empty, "Không thể xóa đầu sách. Vui lòng thử lại.");
            try
            {
                BookDTO detail = await _bookService.GetDetailAsync(id);
                return View(detail);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }

    private void SetEditViewBag(BookEditData editData)
    {
        ViewBag.Publishers = editData.Publishers;
        ViewBag.Languages = editData.Languages;
        ViewBag.AssignedAuthors = editData.AssignedAuthors;
        ViewBag.AvailableAuthors = editData.AvailableAuthors;
        ViewBag.AssignedCategories = editData.AssignedCategories;
        ViewBag.AvailableCategories = editData.AvailableCategories;
    }
}
