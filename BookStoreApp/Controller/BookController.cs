
using BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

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
}
