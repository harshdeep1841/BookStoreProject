using RepositoryLayer.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using Models.Entities;
using RepositoryLayer.Context;

namespace RepositoryLayer.Repositories;

public class CartRepository : ICartRepository
{
    private readonly BookStoreDbContext _context;

    public CartRepository(BookStoreDbContext context)
    {
        _context = context;
    }

    public async Task<Cart?> GetCartByUserIdAsync(Guid userId)
    {
        return await _context.Carts
            .Include(cart => cart.Items)
                .ThenInclude(item => item.Book)
            .FirstOrDefaultAsync(cart => cart.UserId == userId);
    }

    public async Task<Cart> CreateCartAsync(Guid userId)
    {
        var cart = new Cart
        {
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _context.Carts.AddAsync(cart);
        await _context.SaveChangesAsync();

        return cart;
    }

    public async Task<Book?> GetBookByIdAsync(int bookId)
    {
        return await _context.Books
            .FirstOrDefaultAsync(book => book.Id == bookId);
    }

    public async Task<CartItem?> GetCartItemAsync(
        int cartId,
        int bookId)
    {
        return await _context.CartItems
            .FirstOrDefaultAsync(item =>
                item.CartId == cartId &&
                item.BookId == bookId);
    }

    public async Task AddCartItemAsync(CartItem cartItem)
    {
        await _context.CartItems.AddAsync(cartItem);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateCartItemAsync(CartItem cartItem)
    {
        _context.CartItems.Update(cartItem);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveCartItemAsync(CartItem cartItem)
    {
        _context.CartItems.Remove(cartItem);
        await _context.SaveChangesAsync();
    }

    public async Task ClearCartAsync(int cartId)
    {
        var cartItems = await _context.CartItems
            .Where(item => item.CartId == cartId)
            .ToListAsync();

        _context.CartItems.RemoveRange(cartItems);

        await _context.SaveChangesAsync();
    }
    
    public async Task UpdateCartAsync(Cart cart)
    {
        _context.Carts.Update(cart);
        await _context.SaveChangesAsync();
    }
}
