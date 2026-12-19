using System.Net;

namespace Domain.Errors
{
    public static class DeviceErrors
    {
        public static Error DeviceNotFond =>
            new("Device.NotFound", "هذا الجهاز غير موجود لاستقبال الإشعارات.", HttpStatusCode.NotFound);
    }
}