using System.Net;

namespace Domain.Errors
{
    public static class NotificationErrors
    {
        public static Error NotificationNotFound =>
            new("Notification.NotFound", "هذا الاشعار غير موجود.", HttpStatusCode.NotFound);
    }
}