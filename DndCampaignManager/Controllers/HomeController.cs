// Steven Shryock
// COP4813 Web Application Programming - MyApp Prototype: DnD Campaign Manager
// December 2026

using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DndCampaignManager.Models;

namespace DndCampaignManager.Controllers
{
    public class HomeController : Controller
    {
        // only one campaign so far
        public IActionResult Index() =>
            RedirectToAction("Details", "Campaign", new { id = 1 });

        [HttpPost]
        public IActionResult SwitchRole(string? returnUrl)
        {
            HttpContext.Session.ToggleRole();
            if (Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);
            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
