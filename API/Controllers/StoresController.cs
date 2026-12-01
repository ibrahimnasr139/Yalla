using Application.Common;
using Application.Constants;
using Application.Features.Stores.Queries.GetStoreById;
using Application.Features.Stores.Queries.GetStores;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = RoleConstants.PASSENGER)]
    [ApiController]
    public class StoresController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StoresController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetStores([FromQuery] GetStoresQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return result.Match<IActionResult>(
                stores => Ok(stores),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpGet("{storeId}")]
        public async Task<IActionResult> GetStoreById([FromRoute] string storeId, [FromQuery] double lat, [FromQuery] double lng, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetStoreByIdQuery(storeId, lat, lng), cancellationToken);
            return result.Match<IActionResult>(
                store => Ok(store),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }
    }
}