// Steven Shryock
// COP4813 Web Application Programming - MyApp Prototype: DnD Campaign Manager
// December 2026

namespace DndCampaignManager.Models.ViewModels
{
    public class NpcDetailsViewModel
    {
        public Npc Npc { get; set; } = new();
        public List<GameSession> Appearances { get; set; } = new();
        public List<Character> MetBy { get; set; } = new();
        public List<Character> NotMetYet { get; set; } = new();
    }
}
