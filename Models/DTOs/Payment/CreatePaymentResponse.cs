namespace Models.DTOs.Payment;

public class CreatePaymentResponse
{
    public Guid PaymentId { get; set; }

    public decimal Amount { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
