using Application.Features.Captains.Dtos;

namespace Application.Features.Captains.Queries.GetOpenOffers
{
    public sealed record GetOpenOffersQuery : IRequest<OneOf<List<OpenOfferDto>, Error>>;
}