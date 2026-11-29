using Application.Features.Supermarkets.Dtos;

namespace Application.Features.Supermarkets.Queries.GetNearbySupermarkets
{
    public sealed record GetNearbySupermarketsQuery(double Latitude, double Longitude) 
        : IRequest<OneOf<IEnumerable<NearbySupermarketDto>,Error>>;
}