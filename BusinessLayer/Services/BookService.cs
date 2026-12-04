
using BusinessLayer.Interfaces;
using Models.DTOs.Book;
using Models.Entities;
using RepositoryLayer.Interfaces;

namespace BusinessLayer.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    // GET ALL BOOKS WITH SEARCH, FILTER, SORT AND PAGINATION
    public async Task<BookListResponse> GetBooksAsync(
        string? search,
        string? genre,
        string? sort,
        int page,
        int limit)
    {
        var books = await _bookRepository.GetAllAsync();

        // Search by title, author or ISBN
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();

            books = books.Where(b =>
                b.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                b.ISBN.Contains(search, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        // Filter by genre
        if (!string.IsNullOrWhiteSpace(genre))
        {
            books = books.Where(b =>
                b.Genre.Equals(
                    genre.Trim(),
                    StringComparison.OrdinalIgnoreCase
                )
            ).ToList();
        }

        // Sort books
        books = sort?.ToLowerInvariant() switch
        {
            "price-asc" =>
                books.OrderBy(b => b.Price).ToList(),

            "price-desc" =>
                books.OrderByDescending(b => b.Price).ToList(),

            "rating-desc" =>
                books.OrderByDescending(b => b.Rating).ToList(),

            "newest" =>
                books.OrderByDescending(b => b.CreatedAt).ToList(),

            _ =>
                books.OrderBy(b => b.Id).ToList()
        };

        // Calculate total before pagination
        int total = books.Count;

        // Apply pagination
        var paginatedBooks = books
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToList();

        return new BookListResponse
        {
            Count = paginatedBooks.Count,
            Total = total,
            Page = page,
            Limit = limit,
            TotalPages = (int)Math.Ceiling((double)total / limit),
            Books = paginatedBooks
        };
    }

    // GET BOOK BY ID
    public async Task<Book?> GetBookByIdAsync(int id)
    {
        return await _bookRepository.GetByIdAsync(id);
    }

    // CREATE BOOK
    public async Task<Book?> CreateBookAsync(CreateBookRequest request)
    {
        // Check whether ISBN already exists
        var existingBook =
            await _bookRepository.GetByISBNAsync(request.ISBN);

        if (existingBook != null)
        {
            return null;
        }

        var book = new Book
        {
            ISBN = request.ISBN,
            Title = request.Title,
            Author = request.Author,
            Price = request.Price,
            OriginalPrice = request.OriginalPrice,
            Genre = request.Genre,
            Stock = request.Stock,
            CoverImage = request.CoverImage,
            Description = request.Description,
            PublishedYear = request.PublishedYear,
            Language = request.Language,
            Pages = request.Pages,
            Publisher = request.Publisher,
            Badge = request.Badge,
            CreatedAt = DateTime.UtcNow
        };

        await _bookRepository.AddAsync(book);

        return book;
    }

    // UPDATE BOOK
    public async Task<Book?> UpdateBookAsync(
        int id,
        UpdateBookRequest request)
    {
        var book = await _bookRepository.GetByIdAsync(id);

        if (book == null)
        {
            return null;
        }

        // Check duplicate ISBN
        var existingBook =
            await _bookRepository.GetByISBNAsync(request.ISBN);

        if (existingBook != null && existingBook.Id != id)
        {
            throw new InvalidOperationException(
                "Another book already uses this ISBN."
            );
        }

        book.ISBN = request.ISBN;
        book.Title = request.Title;
        book.Author = request.Author;
        book.Price = request.Price;
        book.OriginalPrice = request.OriginalPrice;
        book.Genre = request.Genre;
        book.Stock = request.Stock;
        book.CoverImage = request.CoverImage;
        book.Description = request.Description;
        book.PublishedYear = request.PublishedYear;
        book.Language = request.Language;
        book.Pages = request.Pages;
        book.Publisher = request.Publisher;
        book.Badge = request.Badge;

        await _bookRepository.UpdateAsync(book);

        return book;
    }

    // DELETE BOOK
    public async Task<bool> DeleteBookAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);

        if (book == null)
        {
            return false;
        }

        await _bookRepository.DeleteAsync(book);

        return true;
    }
}
