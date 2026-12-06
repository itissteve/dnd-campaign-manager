// Steven Shryock
// COP4813 Web Application Programming - MyApp Prototype: DnD Campaign Manager
// December 2026

using System.ComponentModel.DataAnnotations;
using DndCampaignManager.Models.Validation;

namespace DndCampaignManager.Models.ViewModels
{
    public class LogSessionViewModel
    {
        [Required(ErrorMessage = "Please enter a session number.")]
        [Range(1, 999, ErrorMessage = "Session # must be between 1 and 999.")]
        [Display(Name = "Session #")]
        public int? Number { get; set; }

        [Required(ErrorMessage = "Please enter the date played.")]
        [DataType(DataType.Date)]
        [NotFutureDate(ErrorMessage = "Date played can't be a future date.")]
        [Display(Name = "Date played")]
        public DateTime? DatePlayed { get; set; }

        [Required(ErrorMessage = "Please enter a title.")]
        [StringLength(100, ErrorMessage = "Title can't be over 100 characters.")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Please enter a summary.")]
        public string? Summary { get; set; }

        [Display(Name = "DM notes")]
        public string? DmNotes { get; set; }

        [Display(Name = "Reveal to players")]
        public bool DmNotesRevealed { get; set; }

        [Display(Name = "NPCs met")]
        public List<int> NpcIds { get; set; } = new();
        public List<int> CharacterIds { get; set; } = new();

        public string CampaignName { get; set; } = string.Empty;
        public List<Npc> AllNpcs { get; set; } = new();
        public List<Character> AllCharacters { get; set; } = new();
    }
}
