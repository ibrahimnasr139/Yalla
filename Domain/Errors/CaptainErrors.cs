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
    }
}