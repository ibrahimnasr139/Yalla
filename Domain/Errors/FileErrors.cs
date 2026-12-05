using System.Net;

namespace Domain.Errors
{
    public static class FileErrors
    {
        public static Error InvalidAttachments =>
            new("File.InvalidAttachments", "معرّفات الملفات المرفقة غير صحيحة أو تحتوي على ملفات مكررة.", HttpStatusCode.BadRequest);
    }
}