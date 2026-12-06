// Steven Shryock
// COP4813 Web Application Programming - MyApp Prototype: DnD Campaign Manager
// December 2026

using System.ComponentModel.DataAnnotations;

namespace DndCampaignManager.Models
{
    public class Npc
    {
        public int NpcId { get; set; }
        public int CampaignId { get; set; }

        [Required(ErrorMessage = "Please enter a name.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Role { get; set; }
        public string? Location { get; set; }
        public string Status { get; set; } = "Alive";
        public string? Notes { get; set; }
        public string? DmNotes { get; set; }

        // hidden NPCs only show for DM
        public bool IsHidden { get; set; }
        public bool DmNotesRevealed { get; set; }
    }
}
