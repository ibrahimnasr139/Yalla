namespace Application.Features.Restaurant.Commands.ClearRestaurantCart
{
    public sealed record ClearRestaurantCartCommand(Guid RestaurantId) : IRequest<OneOf<Unit, Error>>;
}