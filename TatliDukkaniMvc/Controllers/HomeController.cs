using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TatliDukkaniMvc.Models;

namespace TatliDukkaniMvc.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction("SiparisYonetimi", "Yonetici");

            return RedirectToAction("Index", "AnaSayfa");
        }

        return View("~/Views/Karsilama/Index.cshtml");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Hata()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
    