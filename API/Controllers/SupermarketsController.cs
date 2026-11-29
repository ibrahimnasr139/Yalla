using Application.Constants;
using Application.Features.Supermarkets.Queries.GetNearbySupermarkets;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = RoleConstants.PASSENGER)]
    [ApiController]
    public class SupermarketsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SupermarketsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("nearby")]
        public async Task<IActionResult> GetNearbySupermarkets([FromQuery] GetNearbySupermarketsQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return result.Match<IActionResult>(
                supermarkets => Ok(supermarkets),
                error => BadRequest(new { message = error.Message })
            );
        }
    }
}