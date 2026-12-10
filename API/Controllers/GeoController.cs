using Application.Common;
using Application.Constants;
using Application.Features.Geo.Queries.ReverseGeocode;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = RoleConstants.PASSENGER)]
    [ApiController]
    public class GeoController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GeoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("reverse")]
        public async Task<IActionResult> ReverseGeocode([FromQuery] ReverseGeocodeQuery query, CancellationToken cancellationToken)
        {

            Console.WriteLine("========== REVERSE GEOCODE ENDPOINT STARTED ==========");

            Console.WriteLine($"IsAuthenticated: {User.Identity?.IsAuthenticated}");
            Console.WriteLine($"UserId: {User.FindFirst(ClaimTypes.NameIdentifier)?.Value}");
            Console.WriteLine($"Role Claims: {string.Join(", ", User.FindAll(ClaimTypes.Role).Select(x => x.Value))}");
            Console.WriteLine($"Latitude: {query.Lat}");
            Console.WriteLine($"Longitude: {query.Lng}");

            var result = await _mediator.Send(query, cancellationToken);
            Console.WriteLine("========== MEDIATR REQUEST COMPLETED ==========");

            Console.WriteLine($"Result: {result}");

            return result.Match<IActionResult>(
                success => Created(string.Empty, success),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }
    }
}