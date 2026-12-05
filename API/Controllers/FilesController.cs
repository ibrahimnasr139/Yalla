using Application.Common;
using Application.Constants;
using Application.Features.Files.Commands.CreateUpload;
using Application.Features.Files.Commands.UploadFile;
using Application.Features.Files.Commands.VideoStatus;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = $"{RoleConstants.CAPTAIN},{RoleConstants.PASSENGER},{RoleConstants.ADMIN}")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public FilesController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile([FromForm] UploadFileCommand uploadFileCommand, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(uploadFileCommand, cancellationToken);
            return result.Match<IActionResult>(
                success => Ok(success),
                 error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpPost("create-upload")]
        public async Task<IActionResult> CreateUpload([FromBody] CreateUploadCommand createUploadCommand, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(createUploadCommand, cancellationToken);
            return result.Match<IActionResult>(
                success => Ok(success),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }


        [HttpPut("video-status/{id}")]
        public async Task<IActionResult> UpdateVideoStatus([FromRoute] string id, [FromBody] VideoStatusCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command with { Id = Guid.Parse(id) }, cancellationToken);
            return result.Match<IActionResult>(
                success => NoContent(),
                error => StatusCode((int)error.StatusCode, new ErrorDto { Error = error.Message })
            );
        }
    }
}