using Application.Features.Restaurant.Dtos;

namespace Application.Features.Restaurant.Queries.GetRestaurantMenu
{
    public sealed record GetRestaurantMenuQuery(Guid RestaurantId) : IRequest<OneOf<RestaurantMenuDto, Error>>;
}