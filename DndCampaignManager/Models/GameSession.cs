// Steven Shryock
// COP4813 Web Application Programming - MyApp Prototype: DnD Campaign Manager
// December 2026

namespace DndCampaignManager.Models
{
    // avoids clash with HttpContext.Session
    public class GameSession
    {
        public int GameSessionId { get; set; }
        public int CampaignId { get; set; }
        public int Number { get; set; }
        public DateTime DatePlayed { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string? DmNotes { get; set; }
        public bool DmNotesRevealed { get; set; }

        // stand-ins for the join tables
        public List<int> NpcIds { get; set; } = new();
        public List<int> CharacterIds { get; set; } = new();
    }
}
