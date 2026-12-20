using System.ComponentModel.DataAnnotations;

namespace Aurelle.Model.DTOs.Users;

public class UpdateUserRequest
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    public string? CurrentPassword { get; set; }

    [StringLength(100, MinimumLength = 6)]
    public string? Password { get; set; }
}