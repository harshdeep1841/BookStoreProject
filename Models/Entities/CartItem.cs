namespace Models.Entities;

public class CartItem
{
    public int Id { get; set; }

    public int CartId { get; set; }

    public int BookId { get; set; }

    public int Quantity { get; set; }

    // Price captured when the book is added to the cart.
    public decimal UnitPrice { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    public Cart Cart { get; set; } = null!;

    public Book Book { get; set; } = null!;
}