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
    }
}