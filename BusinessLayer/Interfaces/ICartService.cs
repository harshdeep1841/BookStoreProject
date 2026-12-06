using Models.DTOs.Cart;

namespace BusinessLayer.Interfaces;

public interface ICartService
{
    Task<CartResponse> GetCartAsync(Guid userId);

    Task<CartResponse> AddItemAsync(
        Guid userId,
        AddCartItemRequest request);

    Task<CartResponse> UpdateItemQuantityAsync(
        Guid userId,
        int bookId,
        UpdateCartItemRequest request);

    Task<CartResponse> RemoveItemAsync(
        Guid userId,
        int bookId);

    Task<CartResponse> ClearCartAsync(Guid userId);
}
