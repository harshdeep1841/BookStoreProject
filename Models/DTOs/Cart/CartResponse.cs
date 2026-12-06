namespace Models.DTOs.Cart;

public class CartResponse
{
    public int CartId { get; set; }

    public List<CartItemResponse> Items { get; set; } = new();

    public int TotalItems => Items.Sum(item => item.Quantity);

    public decimal Subtotal => Items.Sum(item => item.LineTotal);

    public DateTime UpdatedAt { get; set; }
}
