
using BusinessLayer.Interfaces;
using Models.DTOs.Cart;
using Models.Entities;
using RepositoryLayer.Interfaces.Repositories;

namespace BusinessLayer.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;

    public CartService(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task<CartResponse> GetCartAsync(Guid userId)
    {
        var cart = await GetOrCreateCartAsync(userId);
        return MapToResponse(cart);
    }

    public async Task<CartResponse> AddItemAsync(
        Guid userId,
        AddCartItemRequest request)
    {
        var book = await _cartRepository.GetBookByIdAsync(request.BookId);

        if (book == null)
            throw new KeyNotFoundException("Book not found.");

        if (book.Stock <= 0)
            throw new InvalidOperationException("This book is out of stock.");

        var cart = await GetOrCreateCartAsync(userId);

        var existingItem = await _cartRepository.GetCartItemAsync(
            cart.Id,
            request.BookId);

        var newQuantity = (existingItem?.Quantity ?? 0) + request.Quantity;

        if (newQuantity > book.Stock)
        {
            throw new InvalidOperationException(
                $"Only {book.Stock} copies are available.");
        }

        if (existingItem != null)
        {
            existingItem.Quantity = newQuantity;
            await _cartRepository.UpdateCartItemAsync(existingItem);
        }
        else
        {
            var cartItem = new CartItem
            {
                CartId = cart.Id,
                BookId = book.Id,
                Quantity = request.Quantity,
                UnitPrice = book.Price,
                AddedAt = DateTime.UtcNow
            };

            await _cartRepository.AddCartItemAsync(cartItem);
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await _cartRepository.UpdateCartAsync(cart);

        return await GetCartResponseAsync(userId);
    }

    public async Task<CartResponse> UpdateItemQuantityAsync(
        Guid userId,
        int bookId,
        UpdateCartItemRequest request)
    {
        var cart = await GetCartOrThrowAsync(userId);

        var cartItem = await _cartRepository.GetCartItemAsync(
            cart.Id,
            bookId);

        if (cartItem == null)
            throw new KeyNotFoundException("Cart item not found.");

        var book = await _cartRepository.GetBookByIdAsync(bookId);

        if (book == null)
            throw new KeyNotFoundException("Book not found.");

        if (book.Stock <= 0 || request.Quantity > book.Stock)
        {
            throw new InvalidOperationException(
                $"Only {book.Stock} copies are available.");
        }

        cartItem.Quantity = request.Quantity;
        await _cartRepository.UpdateCartItemAsync(cartItem);

        cart.UpdatedAt = DateTime.UtcNow;
        await _cartRepository.UpdateCartAsync(cart);

        return await GetCartResponseAsync(userId);
    }

    public async Task<CartResponse> RemoveItemAsync(
        Guid userId,
        int bookId)
    {
        var cart = await GetCartOrThrowAsync(userId);

        var cartItem = await _cartRepository.GetCartItemAsync(
            cart.Id,
            bookId);

        if (cartItem == null)
            throw new KeyNotFoundException("Cart item not found.");

        await _cartRepository.RemoveCartItemAsync(cartItem);

        cart.UpdatedAt = DateTime.UtcNow;
        await _cartRepository.UpdateCartAsync(cart);

        return await GetCartResponseAsync(userId);
    }

    public async Task<CartResponse> ClearCartAsync(Guid userId)
    {
        var cart = await GetCartOrThrowAsync(userId);

        await _cartRepository.ClearCartAsync(cart.Id);

        cart.UpdatedAt = DateTime.UtcNow;
        await _cartRepository.UpdateCartAsync(cart);

        return await GetCartResponseAsync(userId);
    }

    private async Task<Cart> GetOrCreateCartAsync(Guid userId)
    {
        var cart = await _cartRepository.GetCartByUserIdAsync(userId);

        if (cart != null)
            return cart;

        return await _cartRepository.CreateCartAsync(userId);
    }

    private async Task<Cart> GetCartOrThrowAsync(Guid userId)
    {
        var cart = await _cartRepository.GetCartByUserIdAsync(userId);

        if (cart == null)
            throw new KeyNotFoundException("Cart not found.");

        return cart;
    }

    private async Task<CartResponse> GetCartResponseAsync(Guid userId)
    {
        var cart = await _cartRepository.GetCartByUserIdAsync(userId);

        if (cart == null)
            throw new KeyNotFoundException("Cart not found.");

        return MapToResponse(cart);
    }

    private static CartResponse MapToResponse(Cart cart)
    {
        return new CartResponse
        {
            CartId = cart.Id,
            UpdatedAt = cart.UpdatedAt,

            Items = cart.Items.Select(item => new CartItemResponse
            {
                BookId = item.BookId,
                Title = item.Book.Title,
                Author = item.Book.Author,
                CoverImage = item.Book.CoverImage,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity
            }).ToList()
        };
    }
}
