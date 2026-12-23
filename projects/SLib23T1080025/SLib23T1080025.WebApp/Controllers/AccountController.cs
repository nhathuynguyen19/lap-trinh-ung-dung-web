using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080025.BusinessLayer;
namespace SLib23T1080025.WebApp.Controllers;
[Authorize]
public class AccountController(EmployeeService employeeService, IConfiguration configuration, ILogger<AccountController> logger) : Controller
{
    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }
    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string? userName, string? password, string? returnUrl = null)
    {
        ViewData["UserName"] = userName; ViewData["ReturnUrl"] = returnUrl;
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrEmpty(password))
        {
            ModelState.AddModelError(string.Empty, "Nhập tên đăng nhập/email và mật khẩu.");
            return View();
        }
        var demo = configuration.GetSection("DemoAccount");
        if (demo.GetValue("Enabled", false)
            && FixedEquals(userName.Trim(), demo["UserName"])
            && FixedEquals(password, demo["Password"]))
        {
            await SignInAsync(new WebUserData
            {
                UserId = "demo-admin", UserName = demo["UserName"], DisplayName = demo["DisplayName"] ?? "Quản trị viên",
                Email = demo["Email"] ?? "admin@example.com", Roles = [WebUserRoles.Admin]
            });
            return RedirectLocal(returnUrl);
        }
        try
        {
            var employee = await employeeService.AuthenticateAsync(userName.Trim(), password);
            if (employee is not null)
            {
                await SignInAsync(new WebUserData
                {
                    UserId = employee.EmployeeId.ToString(), UserName = employee.Email,
                    DisplayName = employee.FullName, Email = employee.Email, Roles = [WebUserRoles.Employee]
                });
                return RedirectLocal(returnUrl);
            }
        }
        catch (Exception ex) { logger.LogError(ex, "Không thể xác minh tài khoản nhân viên"); }
        ModelState.AddModelError(string.Empty, "Tên đăng nhập/email hoặc mật khẩu không đúng, hoặc tài khoản đã ngừng làm việc.");
        return View();
    }
    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
    [HttpGet, Authorize]
    public IActionResult ChangePassword() => View();
    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(string? currentPassword, string? newPassword, string? confirmPassword)
    {
        if (!int.TryParse(User.GetUserData()?.UserId, out var employeeId))
        {
            ModelState.AddModelError(string.Empty, "Tài khoản demo quản trị được cấu hình trong appsettings/.env, không đổi mật khẩu tại đây.");
            return View();
        }
        if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword))
            ModelState.AddModelError(string.Empty, "Nhập mật khẩu hiện tại và mật khẩu mới.");
        else if (newPassword != confirmPassword)
            ModelState.AddModelError(string.Empty, "Mật khẩu mới và xác nhận mật khẩu chưa khớp.");
        else
        {
            try
            {
                await employeeService.ChangePasswordAsync(employeeId, currentPassword, newPassword);
                TempData["Success"] = "Đã đổi mật khẩu.";
                return RedirectToAction("Index", "Home");
            }
            catch (ArgumentException ex) { ModelState.AddModelError(string.Empty, ex.Message); }
            catch (Exception ex)
            {
                logger.LogError(ex, "Không thể đổi mật khẩu nhân viên {EmployeeId}", employeeId);
                ModelState.AddModelError(string.Empty, "Không thể đổi mật khẩu. Thử lại sau.");
            }
        }
        return View();
    }
    [HttpGet, AllowAnonymous]
    public IActionResult AccessDenied() => View();
    private Task SignInAsync(WebUserData user) => HttpContext.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme, user.CreatePrincipal(),
        new AuthenticationProperties { IsPersistent = false, AllowRefresh = true });
    private IActionResult RedirectLocal(string? returnUrl) =>
        !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? Redirect(returnUrl) : RedirectToAction("Index", "Home");
    private static bool FixedEquals(string actual, string? expected)
    {
        if (string.IsNullOrEmpty(expected)) return false;
        var a = Encoding.UTF8.GetBytes(actual); var b = Encoding.UTF8.GetBytes(expected);
        return a.Length == b.Length && CryptographicOperations.FixedTimeEquals(a, b);
    }
}
