using Application.Common;
using Application.Constants;
using Application.Features.Captains.Commands.UpdateCaptainAvailability;
using Application.Features.Captains.Commands.UpdateCaptainProfile;
using Application.Features.Captains.Commands.UploadCaptainDocument;
using Application.Features.Captains.Commands.UploadCaptainVehiclePhotos;
using Application.Features.Captains.Queries.GetCaptainProfile;
using Application.Features.Captains.Queries.GetCaptainTodayStats;
using Application.Features.Captains.Queries.GetCaptainVehicleDetails;
using Application.Features.Captains.Queries.GetOpenOffers;
using Application.Features.Captains.Queries.GetOrderDetails;
using Application.Features.Captains.Queries.GetVerificationStatus;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/captain")]
    [Authorize(Roles = RoleConstants.CAPTAIN)]
    [ApiController]
    public class CaptainsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CaptainsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetCaptainProfileQuery(), cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpPatch("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateCaptainProfileCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpGet("verification")]
        public async Task<IActionResult> GetVerificationStatus(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetVerificationStatusQuery(), cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpGet("vehicle")]
        public async Task<IActionResult> GetVehicleDetails(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetCaptainVehicleDetailsQuery(), cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpPost("documents")]
        public async Task<IActionResult> UploadDocuments([FromBody] UploadCaptainDocumentCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(new { Message = success }),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpPost("vehicle/photos")]
        public async Task<IActionResult> UploadVehiclePhotos([FromBody] UploadCaptainVehiclePhotosCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(new { Message = success }),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpGet("today")]
        public async Task<IActionResult> GetCaptainTodayStats(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetCaptainTodayStatsQuery(), cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpPost("availability")]
        public async Task<IActionResult> UpdateCaptainAvailability([FromBody] UpdateCaptainAvailabilityCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpGet("offers/open")]
        public async Task<IActionResult> GetOpenOffers(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetOpenOffersQuery(), cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpGet("orders/{orderId}")]
        public async Task<IActionResult> GetOrderDetails([FromRoute] Guid orderId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetOrderDetailsQuery(orderId), cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }
    }
}