using Application.Features.Restaurant.Dtos;

namespace Application.Features.Restaurant.Queries.GetRestaurantCart
{
    public sealed record GetRestaurantCartQuery(Guid RestaurantId) : IRequest<OneOf<RestaurantCartDto, Error>>;
}
