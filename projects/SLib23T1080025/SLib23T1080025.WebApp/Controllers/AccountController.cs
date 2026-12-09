using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SLib23T1080025.WebApp.Controllers;

[Authorize]
public class AccountController : Controller
{
    /// <summary>
    /// Hiển thị trang đăng nhập.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login()
    {
        return View();
    }

    /// <summary>
    /// Đăng nhập giả lập bằng tài khoản quản trị.
    /// Mật khẩu chưa được xác minh; không dùng luồng này trong production.
    /// </summary>
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string? userName, string? password)
    {
        if (!string.Equals(userName?.Trim(), "admin", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(string.Empty, "Đăng nhập thất bại");
            ViewData["UserName"] = userName;
            return View();
        }

        // Demo theo yêu cầu: nhận password nhưng chưa xác minh.
        _ = password;

        var userData = new WebUserData
        {
            UserId = "1",
            UserName = "admin",
            DisplayName = "Quản trị viên",
            Email = "admin@example.com",
            Roles = new List<string> { WebUserRoles.Admin }
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            userData.CreatePrincipal());

        return RedirectToAction("Index", "Home");
    }

    /// <summary>
    /// Kết thúc phiên đăng nhập hiện tại.
    /// </summary>
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction(nameof(Login));
    }

    /// <summary>
    /// Hiển thị khi người dùng đã đăng nhập nhưng không đủ quyền.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
