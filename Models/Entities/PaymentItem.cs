namespace Models.Entities;

public class PaymentItem
{
    public int Id { get; set; }

    public Guid PaymentId { get; set; }

    public int BookId { get; set; }

    public string BookTitle { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;

    public Payment Payment { get; set; } = null!;
}
