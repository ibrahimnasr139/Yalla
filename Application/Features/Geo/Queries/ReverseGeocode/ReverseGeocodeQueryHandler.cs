using Application.Contracts.ExternalServices.Google.Geocoding;
using Application.Features.Geo.Dtos;
using Application.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using static Application.Contracts.ExternalServices.Google.Geocoding.Dtos.ReverseGeocode;

namespace Application.Features.Geo.Queries.ReverseGeocode
{
    internal sealed class ReverseGeocodeQueryHandler : IRequestHandler<ReverseGeocodeQuery, OneOf<ReverseGeocodeDto, Error>>
    {
        private readonly IGoogleGeocodingService _googleGeocodingService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUser _currentUser;
        private readonly ILogger<ReverseGeocodeQueryHandler> _logger;
        public ReverseGeocodeQueryHandler(UserManager<ApplicationUser> userManager, ICurrentUser currentUser,
            IGoogleGeocodingService googleGeocodingService, ILogger<ReverseGeocodeQueryHandler> logger)
        {
            _googleGeocodingService = googleGeocodingService;
            _userManager = userManager;
            _currentUser = currentUser;
            _logger = logger;
        }
        public async Task<OneOf<ReverseGeocodeDto, Error>> Handle(ReverseGeocodeQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Reverse geocode request started.");

            var userId = _currentUser.UserId;
            if (userId is null)
            {
                _logger.LogWarning(
                   "Reverse geocode failed: Current user ID is missing.");
                return UserErrors.Unauthorized;
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
                _logger.LogWarning(
                    "Reverse geocode failed: Authenticated user was not found.");
               
                return UserErrors.UserNotFound;
            }

            if (!user.IsActive)
                return UserErrors.AccountDisabled;

            if (!ValidLocationHelper.IsValidLocation(request.Lat, request.Lng))
                return StoreErrors.InvalidLocation;

            var response = await _googleGeocodingService.ReverseGeocodeAsync(request.Lat, request.Lng, cancellationToken);

            if (response.Status != "OK" || response.Results.Count == 0)
                return StoreErrors.InvalidLocation;

            var result = response.Results[0];
            var street = result.AddressComponents.FirstOrDefault(x => x.Types.Contains("route"))?.LongName;
            var city = GetCity(result.AddressComponents);

            return new ReverseGeocodeDto
            {
                Label = !string.IsNullOrWhiteSpace(street)
                    ? street
                    : result.FormattedAddress,
                Formatted = result.FormattedAddress,
                Street = street,
                City = city
            };
        }
        private static string? GetCity(List<AddressComponentDto> components)
        {
            string[] cityTypes =
            [
                "locality",
                "postal_town",
                "administrative_area_level_3",
                "administrative_area_level_2"
            ];

            foreach (var type in cityTypes)
            {
                var component = components.FirstOrDefault(x => x.Types.Contains(type));
                if (!string.IsNullOrWhiteSpace(component?.LongName))
                    return component.LongName;
            }
            return null;
        }
    }
}