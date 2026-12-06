// Steven Shryock
// COP4813 Web Application Programming - MyApp Prototype: DnD Campaign Manager
// December 2026

namespace DndCampaignManager.Models.ViewModels
{
    public class DashboardViewModel
    {
        public Campaign Campaign { get; set; } = new();
        public int SessionCount { get; set; }
        public GameSession? LastSession { get; set; }
        public List<Character> Party { get; set; } = new();

        public List<(Npc Npc, int LastSeen)> RecentNpcs { get; set; } = new();
    }
}
