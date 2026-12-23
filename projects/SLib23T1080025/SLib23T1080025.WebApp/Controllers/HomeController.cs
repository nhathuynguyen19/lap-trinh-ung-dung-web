using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1080025.BusinessLayer;
using SLib23T1080025.WebApp.Models;

namespace SLib23T1080025.WebApp.Controllers;

[Authorize(Roles = WebUserRoles.Admin + "," + WebUserRoles.Employee)]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly HomeDashboardService _dashboardService;

    public HomeController(ILogger<HomeController> logger, HomeDashboardService dashboardService)
    {
        _logger = logger;
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            return View(await _dashboardService.GetDashboardAsync());
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Không đọc được số liệu trang chủ.");
            ViewBag.DashboardError = "Chưa đọc được số liệu vận hành. Kiểm tra kết nối cơ sở dữ liệu rồi tải lại trang.";
            return View(new SLib23T1080025.Models.DTOs.HomeDashboardDTO());
        }
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
