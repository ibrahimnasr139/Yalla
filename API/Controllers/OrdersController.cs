using Application.Common;
using Application.Constants;
using Application.Features.Orders.Queries.GetParcelOrder;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = RoleConstants.PASSENGER)]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("parcel/quote")]
        public async Task<IActionResult> GetParcelOrder([FromQuery] GetParcelQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return result.Match<IActionResult>(
                 success => Created(string.Empty, success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }
    }
}