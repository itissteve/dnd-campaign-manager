// Steven Shryock
// COP4813 Web Application Programming - MyApp Prototype: DnD Campaign Manager
// December 2026

using Microsoft.AspNetCore.Mvc;
using DndCampaignManager.Models;
using DndCampaignManager.Models.Data;
using DndCampaignManager.Models.ViewModels;

namespace DndCampaignManager.Controllers
{
    public class CampaignController : Controller
    {
        public IActionResult Details(int id = 1)
        {
            var campaign = CampaignData.Campaigns.FirstOrDefault(c => c.CampaignId == id);
            if (campaign == null) return NotFound();

            var sessions = CampaignData.Sessions
                .Where(s => s.CampaignId == id)
                .OrderByDescending(s => s.Number)
                .ToList();
            var npcs = CampaignData.VisibleNpcs(HttpContext.Session.IsDm());

            var model = new DashboardViewModel
            {
                Campaign = campaign,
                SessionCount = sessions.Count,
                LastSession = sessions.FirstOrDefault(),
                Party = CampaignData.Characters.Where(c => c.CampaignId == id).ToList(),
                RecentNpcs = npcs
                    .Select(n => (n, sessions.Where(s => s.NpcIds.Contains(n.NpcId)).Select(s => s.Number).DefaultIfEmpty(0).Max()))
                    .OrderByDescending(x => x.Item2)
                    .Take(5)
                    .ToList()
            };
            return View(model);
        }

        public IActionResult Party(int id = 1)
        {
            ViewBag.CampaignName = CampaignData.Campaigns.First(c => c.CampaignId == id).Name;
            var party = CampaignData.Characters.Where(c => c.CampaignId == id).ToList();
            return View(party);
        }
    }
}
