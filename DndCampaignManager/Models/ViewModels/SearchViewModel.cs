// Steven Shryock
// COP4813 Web Application Programming - MyApp Prototype: DnD Campaign Manager
// December 2026

namespace DndCampaignManager.Models.ViewModels
{
    public class SearchViewModel
    {
        public string Query { get; set; } = string.Empty;
        public List<GameSession> Sessions { get; set; } = new();
        public List<Npc> Npcs { get; set; } = new();
    }
}
