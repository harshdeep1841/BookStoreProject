
using BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.Book;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;

namespace BookStore.Controller;

[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
    private readonly IBookService _bookService;

    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }

    // GET: api/books
    [Authorize(Roles = "User,Admin")]
    [HttpGet]
    public async Task<IActionResult> GetBooks(
        [FromQuery] string? search,
        [FromQuery] string? genre,
        [FromQuery] string? sort = "none",
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 200)] int limit = 10)
    {
        var allowedSortOptions = new[]
        {
            "none",
            "price-asc",
            "price-desc",
            "rating-desc",
            "newest"
        };

        if (!allowedSortOptions.Contains(sort?.ToLowerInvariant()))
        {
            return BadRequest(new
            {
                message = "Invalid sort option."
            });
        }

        var result = await _bookService.GetBooksAsync(
            search,
            genre,
            sort,
            page,
            limit
        );

        return Ok(result);
    }

    // GET: api/books/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetBookById(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new
            {
                message = "Invalid book ID."
            });
        }

        var book = await _bookService.GetBookByIdAsync(id);

        if (book == null)
        {
            return NotFound(new
            {
                message = "Book not found."
            });
        }

        return Ok(book);
    }

    // POST: api/Book
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateBook(
        [FromBody] CreateBookRequest request)
    {
        var book = await _bookService.CreateBookAsync(request);

        if (book == null)
        {
            return Conflict(new
            {
                message = "A book with this ISBN already exists."
            });
        }

        return CreatedAtAction(
            nameof(GetBookById),
            new { id = book.Id },
            book
        );
    }

    // PUT: api/Book/5
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBook(
        int id,
        [FromBody] UpdateBookRequest request)
    {
        if (id <= 0)
            return BadRequest(new { message = "Invalid book ID." });

        try
        {
            var book = await _bookService.UpdateBookAsync(id, request);

            if (book == null)
                return NotFound(new { message = "Book not found." });

            return Ok(book);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // DELETE: api/Book/5
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        if (id <= 0)
            return BadRequest(new { message = "Invalid book ID." });

        var deleted = await _bookService.DeleteBookAsync(id);

        if (!deleted)
            return NotFound(new { message = "Book not found." });

        return Ok(new { message = "Book deleted successfully." });
    }
}
