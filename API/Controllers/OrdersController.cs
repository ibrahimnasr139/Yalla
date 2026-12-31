using Application.Common;
using Application.Constants;
using Application.Features.Orders.Commands.AcceptOrder;
using Application.Features.Orders.Commands.CreateParcelOrder;
using Application.Features.Orders.Commands.CreateRideOrder;
using Application.Features.Orders.Commands.CreateStoreOrder;
using Application.Features.Orders.Commands.RejectOrder;
using Application.Features.Orders.Queries.GetOrder;
using Application.Features.Orders.Queries.GetOrderRoute;
using Application.Features.Orders.Queries.GetOrders;
using Application.Features.Orders.Queries.GetParcelOrderQuote;
using Application.Features.Orders.Queries.GetRideQuote;
using Application.Features.Orders.Queries.GetStoreQuote;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = RoleConstants.PASSENGER)]
        [HttpGet("parcel/quote")]
        public async Task<IActionResult> GetParcelOrderQuote([FromQuery] GetParcelQuoteQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return result.Match<IActionResult>(
                 success => Created(string.Empty, success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [Authorize(Roles = RoleConstants.PASSENGER)]
        [HttpGet("store/quote")]
        public async Task<IActionResult> GetStoreQuote([FromQuery] GetStoreQuoteQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return result.Match<IActionResult>(
                success => Created(string.Empty, success),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [Authorize(Roles = RoleConstants.PASSENGER)]
        [HttpPost("parcel")]
        public async Task<IActionResult> CreateParcelOrder([FromBody] CreatParcelOrderCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match<IActionResult>(
                success => Ok(new { Message = ResponseConstants.ParcelOrderCreated, OrderId = success }),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [Authorize(Roles = RoleConstants.PASSENGER)]
        [HttpPost("ride")]
        public async Task<IActionResult> CreateRideOrder([FromBody] CreateRideOrderCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match<IActionResult>(
                success => Ok(new { Message = ResponseConstants.RideOrderCreated, OrderId = success }),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [Authorize(Roles = RoleConstants.PASSENGER)]
        [HttpPost("store")]
        public async Task<IActionResult> CreateStoreOrder([FromBody] CreateStoreOrderCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match<IActionResult>(
                success => Ok(new { Message = ResponseConstants.StoreDeliveryOrderCreated, OrderId = success }),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [Authorize(Roles = RoleConstants.PASSENGER)]
        [HttpGet]
        public async Task<IActionResult> GetOrders([FromQuery] GetOrdersQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return result.Match<IActionResult>(
                success => Ok(success),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [Authorize(Roles = RoleConstants.CAPTAIN)]
        [HttpPost("{orderId}/accept")]
        public async Task<IActionResult> AcceptOrder([FromRoute] Guid orderId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new AcceptOrderCommand(orderId), cancellationToken);
            return result.Match<IActionResult>(
                success => Ok(success),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [Authorize(Roles = RoleConstants.CAPTAIN)]
        [HttpPost("{orderId}/reject")]
        public async Task<IActionResult> RejectOrder([FromRoute] Guid orderId, [FromBody] RejectOrderCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command with { OrderId = orderId }, cancellationToken);
            return result.Match<IActionResult>(
                success => Ok(success),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [Authorize(Roles = RoleConstants.PASSENGER)]
        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrder([FromRoute] Guid orderId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetOrderQuery(orderId), cancellationToken);
            return result.Match<IActionResult>(
                success => Ok(success),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [Authorize(Roles = RoleConstants.PASSENGER)]
        [HttpGet("ride/quote")]
        public async Task<IActionResult> GetRideQuote([FromQuery] GetQuoteQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return result.Match<IActionResult>(
                success => Ok(success),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [Authorize(Roles = RoleConstants.CAPTAIN)]
        [HttpGet("{orderId}/route")]
        public async Task<IActionResult> GetOrderRoute([FromRoute] Guid orderId, [FromBody] GetOrderRouteQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query with { OrderId = orderId }, cancellationToken);
            return result.Match<IActionResult>(
                success => Ok(success),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }
    }
}