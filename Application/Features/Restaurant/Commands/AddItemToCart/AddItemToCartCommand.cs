using Application.Features.Restaurant.Dtos;

namespace Application.Features.Restaurant.Commands.AddItemToCart
{
    public sealed record AddItemToCartCommand(Guid RestaurantId, Guid MenuItemId, List<Guid>? MenuOptionIds, int Quantity,
        string? Notes) : IRequest<OneOf<RestaurantCartDto, Error>>;
}