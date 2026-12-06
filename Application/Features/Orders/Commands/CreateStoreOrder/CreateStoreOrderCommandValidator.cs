
using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;
using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Commands.CreateStoreOrder
{
    public sealed class CreateStoreOrderCommandValidator : AbstractValidator<CreateStoreOrderCommand>
    {
        public CreateStoreOrderCommandValidator()
        {
            RuleFor(x => x.IdempotencyKey)
                .NotEmpty()
                .WithMessage("مفتاح الطلب مطلوب.")
                .MaximumLength(100)
                .WithMessage("مفتاح الطلب لا يجب أن يتجاوز 100 حرف.");

            RuleFor(x => x.StoreCategory)
                .IsInEnum()
                .WithMessage("تصنيف المتجر غير صحيح.");

            RuleFor(x => x.Pickup)
                .NotNull()
                .WithMessage("بيانات موقع المتجر مطلوبة.")
                .SetValidator(new PickupDtoValidator());

            RuleFor(x => x.Destination)
                .NotNull()
                .WithMessage("بيانات الوجهة مطلوبة.")
                .SetValidator(new StoreDestinationDtoValidator());

            RuleFor(x => x.Items)
                .Must(items => items is null || items.Count > 0)
                .WithMessage("يجب إضافة منتج واحد على الأقل.");

            RuleForEach(x => x.Items)
                .SetValidator(new DeliveryItemDtoValidator());

            RuleFor(x => x.Payments)
                .NotNull()
                .NotEmpty()
                .WithMessage("يجب تحديد وسيلة دفع واحدة على الأقل.");

            RuleForEach(x => x.Payments)
                .SetValidator(new PaymentDtoValidator());

            RuleForEach(x => x.AttachmentFileIds)
                .Must(id => id != Guid.Empty)
                .WithMessage("معرف الملف غير صحيح.");

            RuleFor(x => x.CustomerInstructions)
                .MaximumLength(1000)
                .WithMessage("تعليمات العميل يجب ألا تتجاوز 1000 حرف.");

            // A menu checkout requires a registered store.
            RuleFor(x => x.StoreId)
                .NotEmpty()
                .When(x => x.Items is null || x.Items.Count == 0)
                .WithMessage("يجب اختيار متجر مسجل عند الطلب من المنيو.");
        }
    }
    internal sealed class StoreDestinationDtoValidator : AbstractValidator<PickupDto>
    {
        public StoreDestinationDtoValidator()
        {
            RuleFor(x => x.Label)
                .NotEmpty()
                .WithMessage("اسم الوجهة مطلوب.");

            RuleFor(x => x.Location)
                .NotNull()
                .WithMessage("إحداثيات الوجهة مطلوبة.")
                .SetValidator(new PickupLocationDtoValidator());
        }
    }
    internal sealed class PickupDtoValidator : AbstractValidator<PickupDto>
    {
        public PickupDtoValidator()
        {
            RuleFor(x => x.Label)
                .NotEmpty()
                .WithMessage("اسم موقع المتجر مطلوب.");

            RuleFor(x => x.Location)
                .NotNull()
                .WithMessage("إحداثيات موقع المتجر مطلوبة.")
                .SetValidator(new PickupLocationDtoValidator());
        }
    }

    internal sealed class PickupLocationDtoValidator : AbstractValidator<GooglePlaceLocationDto>
    {
        public PickupLocationDtoValidator()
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
                .NotEmpty()
                .WithMessage("اسم المنتج مطلوب.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("كمية المنتج يجب أن تكون أكبر من صفر.");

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
