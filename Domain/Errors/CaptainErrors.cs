using System.Net;

namespace Domain.Errors
{
    public static class CaptainErrors
    {
        public static Error CaptainNotFound =>
            new("Captain.UserNotFound", "الكابتن غير موجود.", HttpStatusCode.NotFound);

        public static Error VehicleNotFound =>
            new("Captain.VehicleNotFound", "المركبة غير موجودة.", HttpStatusCode.NotFound);
    }
}