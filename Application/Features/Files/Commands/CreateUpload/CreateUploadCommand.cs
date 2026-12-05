using Application.Contracts.ExternalServices.Files.Dtos;

namespace Application.Features.Files.Commands.CreateUpload
{
    public sealed record CreateUploadCommand(string Title, long Size) : IRequest<OneOf<CreateUploadDto, Error>>;
}