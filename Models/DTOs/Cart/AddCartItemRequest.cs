using System.ComponentModel.DataAnnotations;

namespace Models.DTOs.Cart;

public class AddCartItemRequest
{
    [Required]
    public int BookId { get; set; }

    [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
    public int Quantity { get; set; } = 1;
}
