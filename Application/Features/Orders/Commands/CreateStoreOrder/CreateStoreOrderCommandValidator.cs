using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;
using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Commands.CreateStoreOrder
{
    public sealed class CreateStoreOrderCommandValidator : AbstractValidator<CreateStoreOrderCommand>
    {
        public CreateStoreOrderCommandValidator()
        {
            RuleFor(x => x.ServiceType)
                .Equal(ServiceType.STORE)
                .WithMessage("نوع الخدمة غير صحيح.");

            RuleFor(x => x.StoreId)
                .NotEmpty()
                .WithMessage("يجب تحديد المتجر.");

            RuleFor(x => x.Pickup)
                .NotNull()
                .WithMessage("بيانات موقع المتجر مطلوبة.")
                .SetValidator(new GooglePlaceLocationDtoValidator());

            RuleFor(x => x.PickupAddressSnapshot)
                .Must(x => !string.IsNullOrWhiteSpace(x))
                .WithMessage("عنوان المتجر مطلوب.");

            RuleFor(x => x.Destination)
                .NotNull()
                .WithMessage("بيانات الوجهة مطلوبة.")
                .SetValidator(new StoreDestinationDtoValidator());

            RuleFor(x => x.Items)
                .NotNull()
                .NotEmpty()
                .WithMessage("يجب إضافة منتج واحد على الأقل.");

            RuleForEach(x => x.Items)
                .SetValidator(new DeliveryItemDtoValidator());

            RuleFor(x => x.Payments)
                .NotNull()
                .NotEmpty()
                .WithMessage("يجب تحديد وسيلة دفع واحدة على الأقل.");

            RuleForEach(x => x.Payments)
                .SetValidator(new PaymentDtoValidator());

            RuleFor(x => x.IdempotencyKey)
                .Must(x => !string.IsNullOrWhiteSpace(x))
                .WithMessage("مفتاح الطلب مطلوب.");

            RuleFor(x => x.CustomerInstructions)
                .MaximumLength(1000)
                .WithMessage("تعليمات العميل يجب ألا تتجاوز 1000 حرف.");
        }
    }

    internal sealed class StoreDestinationDtoValidator : AbstractValidator<StoreDestinationDto>
    {
        public StoreDestinationDtoValidator()
        {
            RuleFor(x => x.Label)
                .Must(x => !string.IsNullOrWhiteSpace(x))
                .WithMessage("اسم الوجهة مطلوب.");

            RuleFor(x => x.Address)
                .Must(x => !string.IsNullOrWhiteSpace(x))
                .WithMessage("عنوان الوجهة مطلوب.");

            RuleFor(x => x.Location)
                .NotNull()
                .WithMessage("إحداثيات الوجهة مطلوبة.")
                .SetValidator(new GooglePlaceLocationDtoValidator());
        }
    }

    internal sealed class GooglePlaceLocationDtoValidator : AbstractValidator<GooglePlaceLocationDto>
    {
        public GooglePlaceLocationDtoValidator()
        {
            RuleFor(x => x.Latitude)
                .Must(latitude =>
                    double.IsFinite(latitude) &&
                    latitude >= -90 &&
                    latitude <= 90)
                .WithMessage("خط العرض غير صحيح.");

            RuleFor(x => x.Longitude)
                .Must(longitude =>
                    double.IsFinite(longitude) &&
                    longitude >= -180 &&
                    longitude <= 180)
                .WithMessage("خط الطول غير صحيح.");
        }
    }

    internal sealed class DeliveryItemDtoValidator : AbstractValidator<DeliveryItemDto>
    {
        public DeliveryItemDtoValidator()
        {
            RuleFor(x => x.Name)
                .Must(x => !string.IsNullOrWhiteSpace(x))
                .WithMessage("اسم المنتج مطلوب.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("كمية المنتج يجب أن تكون أكبر من صفر.");

            RuleFor(x => x.Details)
                .MaximumLength(500)
                .WithMessage("تفاصيل المنتج يجب ألا تتجاوز 500 حرف.");

            RuleFor(x => x.Unit)
                .MaximumLength(50)
                .WithMessage("وحدة المنتج يجب ألا تتجاوز 50 حرف.");
        }
    }

    internal sealed class PaymentDtoValidator : AbstractValidator<PaymentDto>
    {
        public PaymentDtoValidator()
        {
            RuleFor(x => x.Method)
                .IsInEnum()
                .WithMessage("وسيلة الدفع غير صحيحة.");

            RuleFor(x => x.Purpose)
                .IsInEnum()
                .WithMessage("الغرض من الدفع غير صحيح.");
        }
    }
}