using System.ComponentModel.DataAnnotations;

namespace MVCprojectG02.ViewModels;

public class EditMemberViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required")]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be a valid Egyptian number")]
    public string Phone { get; set; } = string.Empty;

    [Range(1, 9999, ErrorMessage = "Building number must be between 1 and 9999")]
    [Display(Name = "Building Number")]
    public int BuildingNumber { get; set; }

    [Required(ErrorMessage = "Street is required")]
    public string Street { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required")]
    public string City { get; set; } = string.Empty;
}