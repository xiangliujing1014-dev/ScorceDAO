using System.Diagnostics;

using Microsoft.AspNetCore.Mvc;
using wsSession.Models;

namespace wsSession.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
    public IActionResult Login(string username)
    {
        ISession sessionObj=HttpContext.Session;
        if(sessionObj.GetString("username")!=null)//已经登录
        {
            return RedirectToAction("Track","Home");
        }
        if (string.IsNullOrEmpty(username)) 
    {
        // 如果输入是空，不存 Session，直接回登录页
        return View();
    }
    sessionObj.SetString("username", username); 
    sessionObj.SetString("clickedBtn", "");//初始化点击历史为空
    return RedirectToAction("Track", "Home");
    }

   
    public IActionResult Track(string clickedBtn)
{  ISession sessionObj=HttpContext.Session;
string? usernameInSession=sessionObj.GetString("username");
        if (string.IsNullOrEmpty(usernameInSession))
        {
            return RedirectToAction("Index", "Home");
        }
        if (!string.IsNullOrEmpty(clickedBtn))
        {
            // 记录点击历史
            string? history=sessionObj.GetString("clickedBtn");//取出之前的历史
            history+=clickedBtn+" ";
            sessionObj.SetString("clickedBtn",history);
        }
         ViewData["username"]=usernameInSession;
         ViewData["history"]=sessionObj.GetString("clickedBtn");
return View();
}
public IActionResult Logout()
    {
        ISession sessionObj=HttpContext.Session;
        sessionObj.Clear();
        return RedirectToAction("Login", "Home");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
