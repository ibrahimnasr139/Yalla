namespace Application.Features.Files.Commands.VideoStatus
{
    public sealed record VideoStatusCommand(Guid Id, FileStatus Status) : IRequest<OneOf<Unit, Error>>;
}