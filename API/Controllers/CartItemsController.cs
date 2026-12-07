using Application.Common;
using Application.Constants;
using Application.Features.CartItems.Commands.DeleteCartItem;
using Application.Features.CartItems.Commands.UpdateCartItem;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/cart-items")]
    [Authorize(Roles = RoleConstants.PASSENGER)]
    [ApiController]
    public class CartItemsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CartItemsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPatch("{cartItemId}")]
        public async Task<IActionResult> UpdateCartItem([FromRoute] Guid cartItemId, [FromBody] UpdateCartItemCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command with { CartItemId = cartItemId }, cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }



        [HttpDelete("{cartItemId}")]
        public async Task<IActionResult> DeleteCartItem([FromRoute] DeleteCartItemCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }
    }
}