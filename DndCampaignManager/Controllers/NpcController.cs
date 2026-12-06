// Steven Shryock
// COP4813 Web Application Programming - MyApp Prototype: DnD Campaign Manager
// December 2026

using Microsoft.AspNetCore.Mvc;
using DndCampaignManager.Models;
using DndCampaignManager.Models.Data;
using DndCampaignManager.Models.ViewModels;

namespace DndCampaignManager.Controllers
{
    public class NpcController : Controller
    {
        private const int CampaignId = 1;

        public IActionResult Index()
        {
            var npcs = CampaignData.VisibleNpcs(HttpContext.Session.IsDm())
                .Where(n => n.CampaignId == CampaignId)
                .OrderBy(n => n.Name)
                .ToList();
            return View(npcs);
        }

        public IActionResult Details(int id)
        {
            var npc = CampaignData.VisibleNpcs(HttpContext.Session.IsDm()).FirstOrDefault(n => n.NpcId == id);
            if (npc == null) return NotFound();

            // built from the session logs
            var appearances = CampaignData.Sessions
                .Where(s => s.NpcIds.Contains(id))
                .OrderBy(s => s.Number)
                .ToList();
            var metIds = appearances.SelectMany(s => s.CharacterIds).Distinct().ToList();
            var party = CampaignData.Characters.Where(c => c.CampaignId == npc.CampaignId).ToList();

            var model = new NpcDetailsViewModel
            {
                Npc = npc,
                Appearances = appearances,
                MetBy = party.Where(c => metIds.Contains(c.CharacterId)).ToList(),
                NotMetYet = party.Where(c => !metIds.Contains(c.CharacterId)).ToList()
            };
            return View(model);
        }

        [HttpGet]
        public IActionResult Add()
        {
            if (!HttpContext.Session.IsDm()) return RedirectToAction("Index");
            ViewBag.Action = "Add";
            return View("Edit", new Npc { CampaignId = CampaignId });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var npc = CampaignData.Npcs.FirstOrDefault(n => n.NpcId == id);
            if (npc == null) return NotFound();
            if (!HttpContext.Session.IsDm()) return RedirectToAction("Details", new { id });
            ViewBag.Action = "Edit";
            return View(npc);
        }

        [HttpPost]
        public IActionResult Edit(Npc npc)
        {
            if (!HttpContext.Session.IsDm()) return RedirectToAction("Index");

            if (!ModelState.IsValid)
            {
                ViewBag.Action = npc.NpcId == 0 ? "Add" : "Edit";
                return View(npc);
            }

            // NpcId 0 = new NPC
            if (npc.NpcId == 0)
            {
                npc.NpcId = CampaignData.NextNpcId();
                CampaignData.Npcs.Add(npc);
            }
            else
            {
                var index = CampaignData.Npcs.FindIndex(n => n.NpcId == npc.NpcId);
                if (index < 0) return NotFound();
                CampaignData.Npcs[index] = npc;
            }

            TempData["message"] = $"{npc.Name} was saved.";
            return RedirectToAction("Details", new { id = npc.NpcId });
        }

        [HttpPost]
        public IActionResult Reveal(int id, string what)
        {
            var npc = CampaignData.Npcs.FirstOrDefault(n => n.NpcId == id);
            if (npc != null && HttpContext.Session.IsDm())
            {
                if (what == "notes")
                    npc.DmNotesRevealed = !npc.DmNotesRevealed;
                else
                    npc.IsHidden = !npc.IsHidden;
            }
            return RedirectToAction("Details", new { id });
        }
    }
}
