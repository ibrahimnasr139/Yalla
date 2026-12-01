using Application.Contracts.ExternalServices.GooglePlaces;
using Application.Contracts.ExternalServices.GooglePlaces.Dtos.TextSearch;
using Application.Features.Places.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.Places.Queries.AutocompletePlace
{
    internal sealed class AutocompletePlaceQueryHandler : IRequestHandler<AutocompletePlaceQuery, OneOf<PlaceAutocompleteDto, Error>>
    {
        private const int SearchRadius = 50_000;
        private const int PageSize = 20;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGooglePlacesService _googlePlacesService;
        private readonly ICurrentUser _currentUser;
        public AutocompletePlaceQueryHandler(UserManager<ApplicationUser> userManager, IGooglePlacesService googlePlacesService,
            ICurrentUser currentUser)
        {
            _userManager = userManager;
            _googlePlacesService = googlePlacesService;
            _currentUser = currentUser;
        }

        public async Task<OneOf<PlaceAutocompleteDto, Error>> Handle(AutocompletePlaceQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId is null)
                return UserErrors.Unauthorized;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            if (!IsValidLocation(request.Lat, request.Lng))
                return StoreErrors.InvalidLocation;

            var searchRequest = new TextSearchRequest
            {
                TextQuery = request.Q.Trim(),
                PageSize = PageSize,
                Latitude = request.Lat,
                Longitude = request.Lng,
                Radius = SearchRadius
            };

            var response = await _googlePlacesService.SearchTextAsync(searchRequest, cancellationToken);

            var items = (response.Places ?? [])
                .Where(place => !string.IsNullOrWhiteSpace(place.Id) && !string.IsNullOrWhiteSpace(place.DisplayName?.Text))
                .Select(place => new PlaceAutocompleteItemDto(place.Id, place.DisplayName!.Text!, place.FormattedAddress))
                .ToList();
            return new PlaceAutocompleteDto(items);

        }
        private static bool IsValidLocation(double lat, double lng)
        {
            return double.IsFinite(lat) && double.IsFinite(lng) && lat is >= -90 and <= 90 && lng is >= -180 and <= 180;
        }
    }
}
