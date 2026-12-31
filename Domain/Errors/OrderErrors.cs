using System.Net;

namespace Domain.Errors
{
    public static class OrderErrors
    {
        public static Error RouteNotFound =>
            new("Order.RouteNotFound", "لا يوجد طريق متاح بين موقعي الاستلام والتسليم.", HttpStatusCode.NotFound);

        public static Error DistanceExceeded =>
            new("Orders.DistanceExceeded", "المسافة تتجاوز الحد الأقصى للتوصيل.", HttpStatusCode.BadRequest);

        public static Error InvalidRouteDuration =>
            new("Orders.InvalidRouteDuration", "تعذر تحديد الوقت المتوقع للتوصيل.", HttpStatusCode.BadGateway);

        public static Error InvalidServiceType =>
            new("Orders.InvalidServiceType", "نوع الخدمة غير صالح.", HttpStatusCode.BadRequest);

        public static Error InvalidRideOption =>
            new("Orders.InvalidRideOption", "اختيار المركبة غير صالح.", HttpStatusCode.BadRequest);

        public static Error InvalidPackageCount =>
            new("Orders.InvalidPackageCount", "عدد الطرود يجب أن يكون أكبر من صفر.", HttpStatusCode.BadRequest);

        public static Error InvalidPickupLocation =>
            new("Orders.InvalidPickupLocation", "إحداثيات موقع الاستلام غير صالحة.", HttpStatusCode.BadRequest);

        public static Error InvalidDestinationLocation =>
            new("Orders.InvalidDestinationLocation", "إحداثيات موقع التسليم غير صالحة.", HttpStatusCode.BadRequest);

        public static Error InvalidRouteTarget =>
            new("Orders.InvalidRouteTarget", "الوجهة المطلوبة للمسار غير صالحة.", HttpStatusCode.BadRequest);

        public static Error DuplicateOrder =>
            new("Orders.DuplicateOrder", "تم تقديم طلب مماثل مسبقًا.", HttpStatusCode.Conflict);

        public static Error DeliveryOutOfRange =>
            new("Orders.DeliveryOutOfRange", "المسافة تتجاوز الحد الأقصى للتوصيل.", HttpStatusCode.BadRequest);

        public static Error OrderNotFound =>
            new("Orders.OrderNotFound", "الطلب غير موجود.", HttpStatusCode.NotFound);

        public static Error OrderNotSearching =>
            new("Orders.OrderNotSearching", "الطلب ليس في حالة البحث عن سائق.", HttpStatusCode.BadRequest);

        public static Error OrderAlreadyAccepted =>
            new("Orders.OrderAlreadyAssigned", "تمت الموافقه علي الطلب بالفعل لسائق آخر.", HttpStatusCode.Conflict);

        public static Error OfferNotAvailable =>
            new("Orders.OfferNotAvailable", "العرض غير متاح أو انتهت صلاحيته.", HttpStatusCode.BadRequest);

        public static Error OrderAlreadyAssigned =>
            new("Orders.OrderAlreadyAssigned", "تم تعيين الطلب بالفعل لسائق آخر.", HttpStatusCode.Conflict);
    }
}