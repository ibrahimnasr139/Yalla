namespace Application.Features.Captains.Commands.UpdateLocation
{
    public sealed record UpdateLocationCommand(double Latitude, double Longitude, double Heading, double? Speed)
        : IRequest<OneOf<Unit, Error>>;
}