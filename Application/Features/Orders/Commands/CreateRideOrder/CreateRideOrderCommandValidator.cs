using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;
using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Commands.CreateRideOrder
{
    internal class CreateRideOrderCommandValidator : AbstractValidator<CreateRideOrderCommand>
    {
        public CreateRideOrderCommandValidator()
        {
            RuleFor(x => x.ServiceType)
                .IsInEnum()
                .WithMessage("نوع الخدمة غير صالح.");

            RuleFor(x => x.Pickup)
                .NotNull()
                .WithMessage("بيانات مكان الاستلام مطلوبة.")
                .SetValidator(new PickupDtoValidator());

            RuleFor(x => x.Destination)
                .NotNull()
                .WithMessage("بيانات مكان التسليم مطلوبة.")
                .SetValidator(new PickupDtoValidator());

            RuleFor(x => x.PassengerNote)
                .MaximumLength(500)
                .WithMessage("ملاحظات التوصيل يجب ألا تتجاوز 500 حرف.");

            RuleFor(x => x.IdempotencyKey)
                .NotEmpty()
                .WithMessage("مفتاح منع تكرار الطلب مطلوب.")
                .MaximumLength(100)
                .WithMessage("مفتاح منع تكرار الطلب يجب ألا يتجاوز 100 حرف.");
        }
    }

    internal sealed class PickupDtoValidator : AbstractValidator<PickupDto>
    {
        public PickupDtoValidator()
        {
            RuleFor(x => x.Label)
                .NotEmpty()
                .WithMessage("وصف المكان مطلوب.")
                .MaximumLength(250)
                .WithMessage("وصف المكان يجب ألا يتجاوز 250 حرف.");

            RuleFor(x => x.Location)
                .NotNull()
                .WithMessage("إحداثيات المكان مطلوبة.")
                .SetValidator(new GooglePlaceLocationDtoValidator());
        }
    }

    internal sealed class GooglePlaceLocationDtoValidator : AbstractValidator<GooglePlaceLocationDto>
    {
        public GooglePlaceLocationDtoValidator()
        {
            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90)
                .WithMessage("خط العرض غير صالح.");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180)
                .WithMessage("خط الطول غير صالح.");
        }
    }
}