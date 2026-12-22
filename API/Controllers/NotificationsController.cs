using Application.Common;
using Application.Constants;
using Application.Features.Notifications.Commands.CreateDeviceToken;
using Application.Features.Notifications.Commands.DeleteDeviceToken;
using Application.Features.Notifications.Commands.ReadAllNotification;
using Application.Features.Notifications.Commands.ReadNotification;
using Application.Features.Notifications.Commands.UpdateNotificationSettings;
using Application.Features.Notifications.Queries.GetNotifications;
using Application.Features.Notifications.Queries.GetNotificationSettings;
using Application.Features.Notifications.Queries.GetUnReadCountNotification;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Dapper.SqlMapper;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = $"{RoleConstants.CAPTAIN}, {RoleConstants.PASSENGER}")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public NotificationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("devices/push-tokens")]
        public async Task<IActionResult> CreateDeviceToken([FromBody] CreateDeviceTokenCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpDelete("devices/push-tokens")]
        public async Task<IActionResult> DeleteDeviceToken([FromBody] DeleteDeviceTokenCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpGet]
        public async Task<IActionResult> GetNotifications([FromQuery] GetNotificationsQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnReadCountNotification(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetUnReadCountNotificationQuery(), cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpPost("{notificationId}/read")]
        public async Task<IActionResult> ReadNotification([FromRoute] ReadNotificationCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(new { Message = success }),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpPost("read-all")]
        public async Task<IActionResult> ReadAllNotification(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new ReadAllNotificationCommand(), cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(new { Message = success }),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpGet("notification-settings")]
        public async Task<IActionResult> GetNotificationSettings(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetNotificationSettingsQuery(), cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpPut("notification-settings")]
        public async Task<IActionResult> UpdateNotificationSettings([FromBody] UpdateNotificationSettingsCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match<IActionResult>(
                 success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }
    }
}