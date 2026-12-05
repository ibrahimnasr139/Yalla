using System.Net;

namespace Domain.Errors
{
    public static class FileErrors
    {
        public static Error InvalidAttachments =>
            new("File.InvalidAttachments", "معرّفات الملفات المرفقة غير صحيحة أو تحتوي على ملفات مكررة.", HttpStatusCode.BadRequest);
        
        public static Error UploadFailed =>
            new("File.UploadFailed", "فشل تحميل الملف. يرجى المحاولة مرة أخرى.", HttpStatusCode.InternalServerError);

        public static Error FileNotFound =>
            new("File.FileNotFound", "الملف المطلوب غير موجود.", HttpStatusCode.NotFound);
    }
}