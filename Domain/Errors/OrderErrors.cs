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

        public static Error InvalidPackageCount =>
            new("Orders.InvalidPackageCount", "عدد الطرود يجب أن يكون أكبر من صفر.", HttpStatusCode.BadRequest);
    }
}