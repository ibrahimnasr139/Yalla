namespace Application.Contracts.Repositories
{
    public interface ICartItemRepository
    {
        Task CreateCartItemAsync(CartItem cartItem, CancellationToken cancellationToken);
        Task UpdateCartItemAsync(CartItem cartItem, CancellationToken cancellationToken);
        Task<List<CartItem>> GetCartItemsWithOptionsAsync(Guid cartId, Guid menuItemId, CancellationToken cancellationToken);
        Task ClearCartItemsAsync(Guid CartId, CancellationToken cancellationToken);
        Task<CartItem?> GetCartItemByIdAsync(Guid cartItemId, CancellationToken cancellationToken);
        Task DeleteCartItemAsync(CartItem cartItem, CancellationToken cancellationToken);
    }
}