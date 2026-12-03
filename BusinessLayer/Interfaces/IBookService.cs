
using Models.Entities;
using Models.DTOs.Book;

namespace BusinessLayer.Interfaces;

public interface IBookService
{
    Task<BookListResponse> GetBooksAsync(
        string? search,
        string? genre,
        string? sort,
        int page,
        int limit);

    Task<Book?> GetBookByIdAsync(int id);
}
