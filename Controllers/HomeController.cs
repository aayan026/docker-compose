using Microsoft.AspNetCore.Mvc;

namespace TodoApp.Mvc.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Tasks");
    }

    public IActionResult Error()
    {
        return View();
    }
}
