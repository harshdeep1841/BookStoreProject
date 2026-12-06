namespace Models.DTOs.Payment;

public class PaymentResponse
{
    public Guid PaymentId { get; set; }

    public decimal Amount { get; set; }

    public string Status { get; set; } = string.Empty;

    public string PaymentMethod { get; set; } = string.Empty;

    public string? TransactionReference { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public List<PaymentItemResponse> Items { get; set; } = new();
}

public class PaymentItemResponse
{
    public int BookId { get; set; }

    public string BookTitle { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;
}
