using System.Net;

namespace Domain.Errors
{
    public static class CaptainErrors
    {
        public static Error InvalidDistance =>
            new("Captain.InvalidDistance", "المسافة غير صحيحة.", HttpStatusCode.BadRequest);

        public static Error OutOfDeliveryRange =>
            new("Captain.OutOfDeliveryRange", "المكان خارج نطاق التوصيل المسموح به (10 كم).", HttpStatusCode.UnprocessableEntity);
    }
}