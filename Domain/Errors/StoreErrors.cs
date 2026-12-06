using System.Net;

namespace Domain.Errors
{
    public static class StoreErrors
    {
        public static Error InvalidLocation =>
            new("Stores.InvalidLocation", "إحداثيات الموقع غير صحيحة.", HttpStatusCode.BadRequest);

        public static Error InvalidSort =>
            new("Stores.InvalidSort", "نوع الترتيب غير مدعوم.", HttpStatusCode.BadRequest);

        public static Error InvalidCursor =>
            new("Stores.InvalidCursor", "المؤشر غير صالح.", HttpStatusCode.BadRequest);

        public static Error InvalidLimit =>
            new("Stores.InvalidLimit", "الحد الأقصى للنتائج غير صالح.", HttpStatusCode.BadRequest);

        public static Error PlaceLocationNotFound =>
            new("Stores.PlaceLocationNotFound", "إحداثيات الموقع للمتجر غير موجودة.", HttpStatusCode.NotFound);

        public static Error RouteNotFound =>
            new("Stores.RouteNotFound", "لا يمكن العثور على طريق من موقعك إلى المتجر.", HttpStatusCode.NotFound);

        public static Error StoreNotFound =>
            new("Stores.StoreNotFound", "المتجر غير موجود.", HttpStatusCode.NotFound);

        public static Error InvalidStoreCategory =>
            new("Stores.InvalidStoreCategory", "فئة المتجر غير صالحة.", HttpStatusCode.BadRequest);

        public static Error RestaurantMenuNotFound =>
            new("Stores.RestaurantMenuNotFound", "قائمة الطعام للمتجر غير موجودة.", HttpStatusCode.NotFound);
    }
}