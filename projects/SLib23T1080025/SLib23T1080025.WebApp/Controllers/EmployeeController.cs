using Microsoft.AspNetCore.Mvc;

namespace SLib23T1080025.WebApp.Controllers;

public class EmployeeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
