namespace Application.Features.Captains.Commands.UploadCaptainVehiclePhotos
{
    public sealed record UploadCaptainVehiclePhotosCommand(VehiclePhotoType PhotoType, Guid FileId) : IRequest<OneOf<string, Error>>;
}