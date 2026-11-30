using Application.Common;
using Application.Constants;
using Application.Features.Pharmacies.Queries.GetNearbyPharmacies;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = RoleConstants.PASSENGER)]
    [ApiController]
    public class PharmaciesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PharmaciesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("nearby")]
        public async Task<IActionResult> GetNearbyPharmacies([FromQuery] GetNearbyPharmaciesQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return result.Match<IActionResult>(
                pharmacies => Ok(pharmacies),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }
    }
}