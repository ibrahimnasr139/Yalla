using Application.Common;
using Application.Constants;
using Application.Features.Restaurant.Commands.AddItemToCart;
using Application.Features.Restaurant.Commands.ClearRestaurantCart;
using Application.Features.Restaurant.Queries.GetNearbyRestaurants;
using Application.Features.Restaurant.Queries.GetRestaurantCart;
using Application.Features.Restaurant.Queries.GetRestaurantCartQuote;
using Application.Features.Restaurant.Queries.GetRestaurantMenu;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = RoleConstants.PASSENGER)]
    [ApiController]
    public class RestaurantsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RestaurantsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("nearby")]
        public async Task<IActionResult> GetNearbyRestaurants([FromQuery] GetNearbyRestaurantsQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpGet("{restaurantId}/menu")]
        public async Task<IActionResult> GetRestaurantMenu([FromRoute] GetRestaurantMenuQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpGet("{restaurantId}/cart")]
        public async Task<IActionResult> GetRestaurantCart([FromRoute] GetRestaurantCartQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpPost("{restaurantId}/cart/items")]
        public async Task<IActionResult> AddItemToCart([FromRoute] Guid restaurantId, [FromBody] AddItemToCartCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command with { RestaurantId = restaurantId }, cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpDelete("{restaurantId}/cart")]
        public async Task<IActionResult> ClearRestaurantCart([FromRoute] ClearRestaurantCartCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match<IActionResult>(
                 success => NoContent(),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpGet("{restaurantId}/cart/quote")]
        public async Task<IActionResult> GetRestaurantCartQuote([FromRoute] Guid restaurantId, [FromQuery] GetRestaurantCartQuoteQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query with { RestaurantId = restaurantId }, cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }
    }
}