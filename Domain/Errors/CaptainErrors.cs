using System.Net;

namespace Domain.Errors
{
    public static class CaptainErrors
    {
        public static Error CaptainNotFound =>
            new("Captain.UserNotFound", "الكابتن غير موجود.", HttpStatusCode.NotFound);

        public static Error CaptainNotVerified =>
            new("Captain.CaptainNotVerified", "الكابتن غير موثق.", HttpStatusCode.BadRequest);

        public static Error CaptainNotOnline =>
            new("Captain.CaptainNotOnline", "الكابتن غير متاح.", HttpStatusCode.BadRequest);

        public static Error CaptainLocationNotFound =>
            new("Captain.CaptainLocationNotFound", "موقع الكابتن غير موجود.", HttpStatusCode.NotFound);

        public static Error CaptainHasOpenOffers =>
            new("Captain.CaptainHasOpenOffers", "الكابتن لديه عروض مفتوحة.", HttpStatusCode.BadRequest);

        public static Error LocationUpdateRejected =>
            new("Captain.LocationUpdateRejected", "تم رفض تحديث موقع الكابتن.", HttpStatusCode.BadRequest);

        public static Error CaptainHasActiveAssignment =>
            new("Captain.CaptainHasActiveAssignment", "الكابتن لديه مهمة نشطة.", HttpStatusCode.BadRequest);
    }
}