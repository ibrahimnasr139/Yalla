using Application.Contracts.ExternalServices.Google.Places.Dtos.Common;
using Application.Features.Orders.Dtos;

namespace Application.Features.Orders.Commands.CreateParcelOrder
{
    public sealed class CreatParcelOrderCommandValidator : AbstractValidator<CreatParcelOrderCommand>
    {
        public CreatParcelOrderCommandValidator()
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

            RuleFor(x => x.Sender)
                .NotNull()
                .WithMessage("بيانات المرسل مطلوبة.")
                .SetValidator(new SenderDtoValidator());

            RuleFor(x => x.Receiver)
                .NotNull()
                .WithMessage("بيانات المستلم مطلوبة.")
                .SetValidator(new SenderDtoValidator());

            RuleFor(x => x.Package)
                .NotNull()
                .WithMessage("بيانات الطرد مطلوبة.")
                .SetValidator(new PackageDtoValidator());

            RuleFor(x => x.Payments)
                .NotNull()
                .WithMessage("بيانات الدفع مطلوبة.")
                .NotEmpty()
                .WithMessage("يجب إضافة طريقة دفع واحدة على الأقل.");

            RuleForEach(x => x.Payments)
                .SetValidator(new PaymentDtoValidator());

            RuleFor(x => x.PaidBy)
                .IsInEnum()
                .WithMessage("جهة الدفع غير صالحة.");

            RuleFor(x => x.DeliveryNotes)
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
    internal sealed class SenderDtoValidator : AbstractValidator<SenderDto>
    {
        public SenderDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("الاسم مطلوب.")
                .MaximumLength(100)
                .WithMessage("الاسم يجب ألا يتجاوز 100 حرف.");

            RuleFor(x => x.Phone)
                .NotEmpty()
                .WithMessage("رقم الهاتف مطلوب.")
                .MaximumLength(20)
                .WithMessage("رقم الهاتف غير صالح.");
        }
    }
    internal sealed class PackageDtoValidator : AbstractValidator<PackageDto>
    {
        public PackageDtoValidator()
        {
            RuleFor(x => x.Type)
                .IsInEnum()
                .WithMessage("نوع الطرد غير صالح.");

            RuleFor(x => x.Size)
                .IsInEnum()
                .WithMessage("حجم الطرد غير صالح.");

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .WithMessage("وصف الطرد يجب ألا يتجاوز 500 حرف.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("كمية الطرود يجب أن تكون أكبر من صفر.");

            RuleFor(x => x.DeclaredValuePiastres)
                .GreaterThanOrEqualTo(0)
                .WithMessage("القيمة المعلنة لا يمكن أن تكون سالبة.");
        }
    }
    internal sealed class PaymentDtoValidator : AbstractValidator<PaymentDto>
    {
        public PaymentDtoValidator()
        {
            RuleFor(x => x.Method)
                .IsInEnum()
                .WithMessage("طريقة الدفع غير صالحة.");

            RuleFor(x => x.Purpose)
                .IsInEnum()
                .WithMessage("الغرض من الدفع غير صالح.");
        }
    }
}