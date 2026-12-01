using Application.Contracts.ExternalServices.Google.Places;
using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;
using Application.Features.Places.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Places.Queries.GetPlaceDetails
{
    internal sealed class GetPlaceDetailsQueryHandler : IRequestHandler<GetPlaceDetailsQuery, OneOf<PlaceDetailsDto, Error>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGooglePlacesService _googlePlacesService;
        private readonly ICurrentUser _currentUser;
        public GetPlaceDetailsQueryHandler(UserManager<ApplicationUser> userManager, IGooglePlacesService googlePlacesService,
            ICurrentUser currentUser)
        {
            _userManager = userManager;
            _googlePlacesService = googlePlacesService;
            _currentUser = currentUser;
        }
        public async Task<OneOf<PlaceDetailsDto, Error>> Handle(GetPlaceDetailsQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            if (string.IsNullOrWhiteSpace(request.PlaceId))
                return StoreErrors.InvalidLocation;

            var response = await _googlePlacesService.GetPlaceDetailsAsync(request.PlaceId, request.SessionToken, cancellationToken);
            if (response.Location is null || string.IsNullOrWhiteSpace(response.DisplayName?.Text))
                return StoreErrors.InvalidLocation;

            var result = new PlaceDetailsDto
            {
                Label = response.DisplayName.Text,
                Location = new GooglePlaceLocationDto
                {
                    Latitude = response.Location.Latitude,
                    Longitude = response.Location.Longitude
                }
            };
            return result;
        }
    }
}