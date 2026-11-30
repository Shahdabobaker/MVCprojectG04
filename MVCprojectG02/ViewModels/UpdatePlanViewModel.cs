using System.ComponentModel.DataAnnotations;

namespace MVCprojectG02.ViewModels;

public class UpdatePlanViewModel
{
    public string? PlanName { get; set; }

    [Required(ErrorMessage = "Description is required")]
    [StringLength(250, ErrorMessage = "Description can't be longer than 250 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Duration is required")]
    [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
    [Display(Name = "Duration (days)")]
    public int DurationDays { get; set; }

    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, 100000, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }
}