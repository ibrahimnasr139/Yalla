using Application.Features.Restaurant.Dtos;

namespace Application.Features.CartItems.Commands.UpdateCartItem
{
    public sealed record UpdateCartItemCommand(Guid CartItemId, int? Quantity, string? Notes, List<Guid>? MenuOptionIds) 
        : IRequest<OneOf<RestaurantCartDto, Error>>;
}