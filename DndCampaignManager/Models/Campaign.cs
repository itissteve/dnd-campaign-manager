// Steven Shryock
// COP4813 Web Application Programming - MyApp Prototype: DnD Campaign Manager
// December 2026

namespace DndCampaignManager.Models
{
    public class Campaign
    {
        public int CampaignId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime? NextGame { get; set; }
    }
}
