namespace Models.DTOs.Book;
using Models.Entities;

public class BookListResponse
{
    public int Count { get; set; }

    public int Total { get; set; }

    public int Page { get; set; }

    public int Limit { get; set; }

    public int TotalPages { get; set; }

    public List<Book> Books { get; set; } = new();
}
