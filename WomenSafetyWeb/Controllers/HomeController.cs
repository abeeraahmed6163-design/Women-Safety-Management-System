using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WomenSafetyWeb.Models;

namespace WomenSafetyWeb.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Helper()
    {
        return View();
    }

    public IActionResult SeekerRating()
    {
        return View();
    }

    public IActionResult HelperFeedback()
    {
        return View();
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
