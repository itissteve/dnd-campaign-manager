// Steven Shryock
// COP4813 Web Application Programming - MyApp Prototype: DnD Campaign Manager
// December 2026

namespace DndCampaignManager.Models
{
    public class Character
    {
        public int CharacterId { get; set; }
        public int CampaignId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Player { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;
        public int Level { get; set; }
    }
}
