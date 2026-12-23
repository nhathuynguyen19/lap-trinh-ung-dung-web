using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080025.BusinessLayer;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.WebApp.Models;

namespace SLib23T1080025.WebApp.Controllers;

[Authorize(Roles = WebUserRoles.Admin + "," + WebUserRoles.Employee)]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly LoanService _loans;
    public HomeController(ILogger<HomeController> logger, LoanService loans) { _logger = logger; _loans = loans; }
    public async Task<IActionResult> Index()
    {
        try { return View(await _loans.GetDashboardStatsAsync()); }
        catch (Exception ex) { _logger.LogError(ex, "Không tải được thống kê trang chủ"); return View(new DashboardStatsDTO()); }
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
