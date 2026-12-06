// Steven Shryock
// COP4813 Web Application Programming - MyApp Prototype: DnD Campaign Manager
// December 2026

using System.ComponentModel.DataAnnotations;

namespace DndCampaignManager.Models.Validation
{
    public class NotFutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext ctx)
        {
            if (value is DateTime date && date.Date > DateTime.Today)
            {
                return new ValidationResult(ErrorMessage ?? $"{ctx.DisplayName} can't be a future date.");
            }
            return ValidationResult.Success;
        }
    }
}
