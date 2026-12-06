using System.ComponentModel.DataAnnotations;

namespace Models.DTOs.User;

public class ForgotPasswordRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}