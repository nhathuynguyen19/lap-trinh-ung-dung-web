using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080025.BusinessLayer;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;
namespace SLib23T1080025.WebApp.Controllers;
[Authorize(Roles = WebUserRoles.Admin)]
public class EmployeeController(EmployeeService employeeService, ILogger<EmployeeController> logger) : Controller
{
    private const int PageSize = 20;
    public async Task<IActionResult> Index(string? keyword, bool? isWorking, int page = 1)
    {
        ViewData["Keyword"] = keyword?.Trim(); ViewData["IsWorking"] = isWorking;
        try { return View(await employeeService.SearchAsync(keyword, isWorking, page, PageSize)); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể tải danh sách nhân viên");
            ModelState.AddModelError(string.Empty, "Không thể tải danh sách nhân viên. Kiểm tra kết nối cơ sở dữ liệu rồi thử lại.");
            return View(new EmployeeSearchResult { Page = 1, PageSize = PageSize });
        }
    }
    public IActionResult Create() => View(new Employee { IsWorking = true });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FirstName,LastName,DateOfBirth,Email,Phone,Address,Password,IsWorking")] Employee data) =>
        await SaveAsync(data, () => employeeService.AddAsync(data), "Đã thêm nhân viên.");
    public async Task<IActionResult> Details(int id) => await ViewEmployeeAsync(id, "Details");
    public async Task<IActionResult> Edit(int id) => await ViewEmployeeAsync(id, "Edit");
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("EmployeeId,FirstName,LastName,DateOfBirth,Email,Phone,Address,Password,IsWorking")] Employee data)
    {
        if (id != data.EmployeeId) return NotFound();
        return await SaveAsync(data, async () => await employeeService.UpdateAsync(data), "Đã cập nhật nhân viên.");
    }
    public async Task<IActionResult> Delete(int id) => await ViewEmployeeAsync(id, "Delete");
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id) =>
        await RunActionAsync(id, () => employeeService.DeleteAsync(id), "Đã xóa nhân viên.", true);
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id) =>
        await RunActionAsync(id, () => employeeService.SetWorkingAsync(id, false), "Đã chuyển nhân viên sang trạng thái ngừng làm việc.");
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reactivate(int id) =>
        await RunActionAsync(id, () => employeeService.SetWorkingAsync(id, true), "Đã kích hoạt lại nhân viên.");
    private async Task<IActionResult> ViewEmployeeAsync(int id, string view)
    {
        if (id <= 0) return NotFound();
        try
        {
            var employee = await employeeService.GetAsync(id);
            employee.Password = null;
            return View(view, employee);
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }
    private async Task<IActionResult> SaveAsync(Employee data, Func<Task> save, string success)
    {
        if (!ModelState.IsValid) return View(data);
        try { await save(); TempData["Success"] = success; return RedirectToAction(nameof(Index)); }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (ArgumentException ex) { ModelState.AddModelError(string.Empty, ex.Message); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể lưu nhân viên");
            ModelState.AddModelError(string.Empty, "Không thể lưu nhân viên. Kiểm tra email và dữ liệu nhập rồi thử lại.");
        }
        data.Password = null;
        return View(data);
    }
    private async Task<IActionResult> RunActionAsync(int id, Func<Task> action, string success, bool returnDeleteView = false)
    {
        try { await action(); TempData["Success"] = success; }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (InvalidOperationException ex)
        {
            if (returnDeleteView)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return await ViewEmployeeAsync(id, "Delete");
            }
            TempData["Error"] = ex.Message;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không thể cập nhật nhân viên {EmployeeId}", id);
            TempData["Error"] = "Không thể cập nhật nhân viên. Thử lại sau.";
        }
        return RedirectToAction(nameof(Index));
    }
}
