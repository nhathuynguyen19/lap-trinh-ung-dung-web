using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SLib23T1080025.WebApp.Controllers;

[Authorize(Roles = WebUserRoles.Admin)]
public class EmployeeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
