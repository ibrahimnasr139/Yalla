using Application.Common;
using Application.Constants;
using Application.Features.Places.Queries.AutocompletePlace;
using Application.Features.Places.Queries.GetPlaceDetails;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = RoleConstants.PASSENGER)]
    [ApiController]
    public class PlacesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PlacesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("autocomplete")]
        public async Task<IActionResult> Autocomplete([FromQuery] AutocompletePlaceQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return result.Match<IActionResult>(
                success => Created(string.Empty, success),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpGet("{placeId}")]
        public async Task<IActionResult> GetPlaceDetails(string placeId, [FromQuery] string sessionToken, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetPlaceDetailsQuery(placeId, sessionToken), cancellationToken);
            return result.Match<IActionResult>(
                success => Ok(success),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }
    }
}
