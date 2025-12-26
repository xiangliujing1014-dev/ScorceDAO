using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using wsLINQ.Models;

namespace wsLINQ.Controllers;

public class HomeController : Controller
{
    public IActionResult Sum(int x,int y)
    {
        ViewBag.Result = x + y;
        return Content(ViewBag.Result.ToString());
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
