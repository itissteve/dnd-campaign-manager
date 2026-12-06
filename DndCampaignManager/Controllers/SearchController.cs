// Steven Shryock
// COP4813 Web Application Programming - MyApp Prototype: DnD Campaign Manager
// December 2026

using Microsoft.AspNetCore.Mvc;
using DndCampaignManager.Models;
using DndCampaignManager.Models.Data;
using DndCampaignManager.Models.ViewModels;

namespace DndCampaignManager.Controllers
{
    public class SearchController : Controller
    {
        public IActionResult Index(string? q)
        {
            var model = new SearchViewModel { Query = q?.Trim() ?? string.Empty };
            if (model.Query.Length > 0)
            {
                bool isDm = HttpContext.Session.IsDm();
                bool Match(string? text) =>
                    text != null && text.Contains(model.Query, StringComparison.OrdinalIgnoreCase);

                // skip DM notes players can't see
                model.Sessions = CampaignData.Sessions
                    .Where(s => Match(s.Title) || Match(s.Summary) || ((isDm || s.DmNotesRevealed) && Match(s.DmNotes)))
                    .OrderByDescending(s => s.Number)
                    .ToList();
                model.Npcs = CampaignData.VisibleNpcs(isDm)
                    .Where(n => Match(n.Name) || Match(n.Role) || Match(n.Location) || Match(n.Notes)
                             || ((isDm || n.DmNotesRevealed) && Match(n.DmNotes)))
                    .OrderBy(n => n.Name)
                    .ToList();
            }
            return View(model);
        }
    }
}
