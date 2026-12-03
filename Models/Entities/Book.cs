using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models.Entities;

public class Book
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string ISBN { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Author { get; set; } = string.Empty;

    [Range(0.01, 999999)]
    public decimal Price { get; set; }

    public decimal? OriginalPrice { get; set; }

    [Range(0, 5)]
    public decimal Rating { get; set; } = 0;

    public int ReviewCount { get; set; } = 0;

    [Required]
    [StringLength(100)]
    public string Genre { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int Stock { get; set; } = 10;

    [Required]
    public string CoverImage { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int PublishedYear { get; set; }

    public string? Language { get; set; }

    public int? Pages { get; set; }

    public string? Publisher { get; set; }

    public string? Badge { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [NotMapped]
    public bool IsAvailable => Stock > 0;
}
