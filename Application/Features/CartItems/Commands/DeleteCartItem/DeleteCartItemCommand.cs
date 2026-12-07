using Application.Features.Restaurant.Dtos;

namespace Application.Features.CartItems.Commands.DeleteCartItem
{
    public sealed record DeleteCartItemCommand(Guid CartItemId) : IRequest<OneOf<RestaurantCartDto, Error>>;

}