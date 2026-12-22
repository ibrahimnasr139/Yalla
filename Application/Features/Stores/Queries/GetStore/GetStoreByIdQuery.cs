using Application.Features.Stores.Dtos;

namespace Application.Features.Stores.Queries.GetStore
{
    public sealed record GetStoreByIdQuery(string StoreId, double Lat, double Lng) : IRequest<OneOf<StoreDto, Error>>;
}