
using Models.Entities;
using Models.DTOs.Book;

namespace BusinessLayer.Interfaces;

public interface IBookService
{
    Task<BookListResponse> GetBooksAsync(
    string? search, string? genre, string? sort, int page, int limit);

    Task<Book?> GetBookByIdAsync(int id);

    Task<Book?> CreateBookAsync(CreateBookRequest request);

    Task<Book?> UpdateBookAsync(int id, UpdateBookRequest request);

    Task<bool> DeleteBookAsync(int id);
}
