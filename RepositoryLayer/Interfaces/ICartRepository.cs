using Models.Entities;

namespace RepositoryLayer.Interfaces.Repositories;

public interface ICartRepository
{
    // Cart operations
    Task<Cart?> GetCartByUserIdAsync(Guid userId);

    Task<Cart> CreateCartAsync(Guid userId);

    Task UpdateCartAsync(Cart cart);

    // Book operations
    Task<Book?> GetBookByIdAsync(int bookId);

    // Cart item operations
    Task<CartItem?> GetCartItemAsync(int cartId, int bookId);

    Task AddCartItemAsync(CartItem cartItem);

    Task UpdateCartItemAsync(CartItem cartItem);

    Task RemoveCartItemAsync(CartItem cartItem);

    Task ClearCartAsync(int cartId);
}