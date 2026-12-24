namespace Application.Features.Captains.Commands.UpdateLocation
{
    internal class UpdateLocationCommandValidator : AbstractValidator<UpdateLocationCommand>
    {
        public UpdateLocationCommandValidator()
        {
            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90);

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180);

            RuleFor(x => x.Heading)
                .GreaterThanOrEqualTo(0)
                .LessThan(360);

            RuleFor(x => x.Speed)
                .GreaterThanOrEqualTo(0)
                .When(x => x.Speed.HasValue);
        }
    }
}