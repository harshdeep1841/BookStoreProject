using System.ComponentModel.DataAnnotations;

namespace Models.DTOs.Payment;

public class ProcessPaymentRequest
{
    [Required]
    [RegularExpression(
        "^(Success|Failed)$",
        ErrorMessage = "Status must be Success or Failed.")]
    public string Status { get; set; } = string.Empty;
}
