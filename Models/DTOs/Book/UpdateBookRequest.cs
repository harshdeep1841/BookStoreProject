using System.ComponentModel.DataAnnotations;

namespace Models.DTOs.Book;

public class UpdateBookRequest
{
    [Required, StringLength(20)]
    public string ISBN { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Author { get; set; } = string.Empty;

    [Range(0.01, 999999)]
    public decimal Price { get; set; }

    public decimal? OriginalPrice { get; set; }

    [Required]
    public string Genre { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    public string CoverImage { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int PublishedYear { get; set; }

    public string? Language { get; set; }

    public int? Pages { get; set; }

    public string? Publisher { get; set; }

    public string? Badge { get; set; }
}