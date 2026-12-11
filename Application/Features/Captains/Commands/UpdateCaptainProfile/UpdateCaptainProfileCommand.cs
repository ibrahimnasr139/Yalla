using Application.Features.Captains.Dtos;

namespace Application.Features.Captains.Commands.UpdateCaptainProfile
{
    public sealed record UpdateCaptainProfileCommand(string? FirstName, string? LastName, string? Email, string? AvatarUrl,
        DateOnly? DateOfBirth, Gender? Gender) : IRequest<OneOf<CaptainProfileDto, Error>>;
}