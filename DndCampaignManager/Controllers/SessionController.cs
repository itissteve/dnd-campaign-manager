// Steven Shryock
// COP4813 Web Application Programming - MyApp Prototype: DnD Campaign Manager
// December 2026

using Microsoft.AspNetCore.Mvc;
using DndCampaignManager.Models;
using DndCampaignManager.Models.Data;
using DndCampaignManager.Models.ViewModels;

namespace DndCampaignManager.Controllers
{
    public class SessionController : Controller
    {
        private const int CampaignId = 1;

        public IActionResult Index()
        {
            var sessions = CampaignData.Sessions
                .Where(s => s.CampaignId == CampaignId)
                .OrderByDescending(s => s.Number)
                .ToList();
            return View(sessions);
        }

        public IActionResult Details(int id)
        {
            var session = CampaignData.Sessions.FirstOrDefault(s => s.GameSessionId == id);
            if (session == null) return NotFound();

            ViewBag.Npcs = CampaignData.VisibleNpcs(HttpContext.Session.IsDm())
                .Where(n => session.NpcIds.Contains(n.NpcId)).ToList();
            ViewBag.Characters = CampaignData.Characters
                .Where(c => session.CharacterIds.Contains(c.CharacterId)).ToList();
            return View(session);
        }

        [HttpGet]
        public IActionResult Add()
        {
            if (!HttpContext.Session.IsDm()) return RedirectToAction("Index");

            var model = new LogSessionViewModel
            {
                Number = CampaignData.Sessions.Max(s => s.Number) + 1,
                DatePlayed = DateTime.Today
            };
            return View(FillLists(model));
        }

        [HttpPost]
        public IActionResult Add(LogSessionViewModel model)
        {
            if (!HttpContext.Session.IsDm()) return RedirectToAction("Index");

            if (CampaignData.Sessions.Any(s => s.CampaignId == CampaignId && s.Number == model.Number))
            {
                ModelState.AddModelError(nameof(model.Number), $"Session {model.Number} is already logged.");
            }

            if (!ModelState.IsValid)
            {
                return View(FillLists(model));
            }

            var session = new GameSession
            {
                GameSessionId = CampaignData.NextSessionId(),
                CampaignId = CampaignId,
                Number = model.Number!.Value,
                DatePlayed = model.DatePlayed!.Value,
                Title = model.Title!,
                Summary = model.Summary!,
                DmNotes = model.DmNotes,
                DmNotesRevealed = model.DmNotesRevealed,
                NpcIds = model.NpcIds,
                CharacterIds = model.CharacterIds
            };
            CampaignData.Sessions.Add(session);

            TempData["message"] = $"Session {session.Number} was logged.";
            return RedirectToAction("Details", new { id = session.GameSessionId });
        }

        [HttpPost]
        public IActionResult Reveal(int id)
        {
            var session = CampaignData.Sessions.FirstOrDefault(s => s.GameSessionId == id);
            if (session != null && HttpContext.Session.IsDm())
            {
                session.DmNotesRevealed = !session.DmNotesRevealed;
            }
            return RedirectToAction("Details", new { id });
        }

        // lists aren't posted back
        private static LogSessionViewModel FillLists(LogSessionViewModel model)
        {
            model.CampaignName = CampaignData.Campaigns.First(c => c.CampaignId == CampaignId).Name;
            model.AllNpcs = CampaignData.Npcs.Where(n => n.CampaignId == CampaignId).OrderBy(n => n.Name).ToList();
            model.AllCharacters = CampaignData.Characters.Where(c => c.CampaignId == CampaignId).ToList();
            return model;
        }
    }
}
