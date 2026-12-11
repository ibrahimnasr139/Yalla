using Application.Features.Auth.Dtos;

namespace Application.Features.Auth.Commands.CompleteProfile
{
    public sealed record CompleteProfileCommand(string FirstName, string LastName, string Email, DateOnly DateOfBirth,
        Gender Gender, string? AvatarUrl, VehicleDto? Vehicle, List<VehiclePhotoDto>? VehiclePhotos,
        List<VehicleDocumentDto>? VehicleDocuments) : IRequest<OneOf<UserDto, Error>>;
}